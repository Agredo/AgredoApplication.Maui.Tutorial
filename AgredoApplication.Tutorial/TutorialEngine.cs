namespace AgredoApplication.Tutorial;

/// <summary>What is on the screen right now.</summary>
/// <param name="Position">Starts at 1; 0 for a tip.</param>
public sealed record ActiveHint(Hint Hint, Tour? Tour, int Position, int Count, bool CanGoBack)
{
    public TourStep? Step => Hint as TourStep;

    public bool IsLast => Position == Count;
}

public sealed record ChecklistEntry(ChecklistItem Item, bool IsDone);

public sealed record ChecklistStatus(Checklist Checklist, IReadOnlyList<ChecklistEntry> Entries)
{
    public int Done => Entries.Count(entry => entry.IsDone);

    public bool IsComplete => Done == Entries.Count;

    public double Progress => Entries.Count == 0 ? 1 : (double)Done / Entries.Count;
}

/// <summary>
/// The part an app talks to: it reports what happens, and the engine decides which tour, tip or
/// checklist fits. View models can use it, it knows no user interface.
/// </summary>
public interface ITutorialEngine
{
    /// <summary>Raised when <see cref="Active"/> or a checklist may have changed.</summary>
    event EventHandler? Changed;

    ActiveHint? Active { get; }

    /// <summary>Reports that something happened, such as "workout.finished".</summary>
    void Report(string name);

    /// <summary>Looks for something to show.</summary>
    /// <param name="targets">Names of the elements that are on the screen.</param>
    void Look(IReadOnlySet<string> targets);

    /// <summary>Starts a tour, no matter whether it was seen before.</summary>
    void StartTour(string tourId);

    void Next();

    void Back();

    /// <summary>The user used the highlighted element.</summary>
    void TargetUsed();

    /// <summary>The target of the step does not exist on this device or in this state. Goes on without it.</summary>
    void TargetMissing();

    /// <summary>Ends the tour or closes the tip for good.</summary>
    void Close();

    ChecklistStatus? GetChecklist(string checklistId);

    void HideChecklist(string checklistId);

    /// <summary>Forgets everything that was seen. Events are kept unless <paramref name="withEvents"/> is set.</summary>
    void Reset(bool withEvents = false);
}

public sealed class TutorialEngine(TutorialPlan plan, ITutorialStore store, TimeProvider time) : ITutorialEngine
{
    private readonly TutorialState state = store.Load();
    private Tour? tour;
    private TourStep? step;
    private Tip? tip;

    public event EventHandler? Changed;

    public ActiveHint? Active
    {
        get
        {
            if (tour is not null && step is not null)
            {
                var steps = StepsOf(tour);
                var index = steps.IndexOf(step);
                return new ActiveHint(step, tour, index + 1, steps.Count, index > 0 && steps[index - 1].Advance == Advance.Button);
            }

            return tip is null ? null : new ActiveHint(tip, null, 0, 0, false);
        }
    }

    public void Report(string name)
    {
        state.Events[name] = state.CountOf(name) + 1;
        store.Save(state);
        if (step is { Advance: Advance.Event } waiting && waiting.Event == name)
        {
            Move(1);
        }
        else
        {
            Notify();
        }
    }

    public void Look(IReadOnlySet<string> targets)
    {
        if (Active is not null)
        {
            return;
        }

        if (plan.Tours.FirstOrDefault(candidate => IsDue(candidate, targets)) is { } due)
        {
            Begin(due);
            return;
        }

        var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime).DayNumber;
        if (plan.OneTipPerDay && state.LastTipDay == today)
        {
            return;
        }

        if (plan.Tips.FirstOrDefault(candidate => IsDue(candidate, targets)) is { } fitting)
        {
            tip = fitting;
            state.LastTipDay = today;
            state.ShownTips[fitting.Id] = state.ShownTips.GetValueOrDefault(fitting.Id) + 1;
            store.Save(state);
            Notify();
        }
    }

    public void StartTour(string tourId) =>
        Begin(plan.Tours.FirstOrDefault(candidate => candidate.Id == tourId) ?? throw new ArgumentException($"There is no tour '{tourId}'.", nameof(tourId)));

    public void Next()
    {
        if (tip is not null)
        {
            Close();
        }
        else if (step is not null)
        {
            Move(1);
        }
    }

    public void Back()
    {
        if (Active is { CanGoBack: true })
        {
            Move(-1);
        }
    }

    public void TargetUsed()
    {
        if (tip is not null)
        {
            Close(); // Whoever uses it has understood the tip.
        }
        else if (step is { Advance: Advance.UseTarget })
        {
            Move(1);
        }
    }

    public void TargetMissing()
    {
        if (tip is not null)
        {
            // Not closed for good: it may fit another time.
            tip = null;
            Notify();
        }
        else if (step is not null)
        {
            Move(1);
        }
    }

    public void Close()
    {
        if (tip is not null)
        {
            state.ClosedTips.Add(tip.Id);
            tip = null;
        }
        else if (tour is not null)
        {
            state.SeenTours[tour.Id] = tour.Version;
            tour = null;
            step = null;
        }
        else
        {
            return;
        }

        store.Save(state);
        Notify();
    }

    public ChecklistStatus? GetChecklist(string checklistId)
    {
        var checklist = plan.Checklists.FirstOrDefault(candidate => candidate.Id == checklistId);
        if (checklist is null || state.HiddenChecklists.Contains(checklistId) || !checklist.ShowWhen.IsMet(state))
        {
            return null;
        }

        return new ChecklistStatus(checklist, checklist.Items
            .Where(item => item.ShowWhen.IsMet(state))
            .Select(item => new ChecklistEntry(item, item.DoneWhen.IsMet(state)))
            .ToList());
    }

    public void HideChecklist(string checklistId)
    {
        state.HiddenChecklists.Add(checklistId);
        store.Save(state);
        Notify();
    }

    public void Reset(bool withEvents = false)
    {
        tour = null;
        step = null;
        tip = null;
        state.SeenTours.Clear();
        state.ShownTips.Clear();
        state.ClosedTips.Clear();
        state.HiddenChecklists.Clear();
        state.LastTipDay = 0;
        if (withEvents)
        {
            state.Events.Clear();
        }

        store.Save(state);
        Notify();
    }

    // Only starts by itself when the first element is there. A route would pull the user away from the page.
    private bool IsDue(Tour candidate, IReadOnlySet<string> targets) =>
        candidate.StartWhen?.IsMet(state) == true
        && state.SeenTours.GetValueOrDefault(candidate.Id) < candidate.Version
        && StepsOf(candidate) is [var first, ..]
        && (first.Target is null || targets.Contains(first.Target));

    private bool IsDue(Tip candidate, IReadOnlySet<string> targets) =>
        !state.ClosedTips.Contains(candidate.Id)
        && state.ShownTips.GetValueOrDefault(candidate.Id) < candidate.MaximumShown
        && (candidate.Target is null || targets.Contains(candidate.Target))
        && candidate.ShowWhen.IsMet(state);

    private void Begin(Tour next)
    {
        var steps = StepsOf(next);
        if (steps.Count == 0)
        {
            return;
        }

        tip = null;
        tour = next;
        step = steps[0];
        Notify();
    }

    private void Move(int direction)
    {
        // The present step stays in the list even if its condition changed in the meantime.
        var steps = StepsOf(tour!);
        var index = steps.IndexOf(step!) + direction;
        if (index >= steps.Count)
        {
            Close();
            return;
        }

        step = steps[Math.Max(index, 0)];
        Notify();
    }

    private List<TourStep> StepsOf(Tour candidate) =>
        candidate.Steps.Where(item => item == step || item.ShowWhen?.IsMet(state) != false).ToList();

    private void Notify() => Changed?.Invoke(this, EventArgs.Empty);
}
