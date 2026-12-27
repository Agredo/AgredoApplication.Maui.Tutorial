namespace AgredoApplication.Tutorial;

/// <summary>What moves a tour on.</summary>
public enum Advance
{
    /// <summary>The button in the bubble.</summary>
    Button,

    /// <summary>The user uses the highlighted element. The bubble has no button to continue.</summary>
    UseTarget,

    /// <summary>The app reports <see cref="TourStep.Event"/>. The user is free to get there on any way.</summary>
    Event,
}

public enum Placement
{
    /// <summary>Where there is more room.</summary>
    Auto,
    Above,
    Below,
}

/// <summary>What a bubble shows: a step of a tour or a tip.</summary>
public abstract class Hint(string id)
{
    public string Id { get; } = id;

    public TutorialText Title { get; init; }

    public TutorialText Text { get; init; }

    /// <summary>Name of the highlighted element. Without it the bubble stands in the middle.</summary>
    public string? Target { get; init; }

    public Placement Placement { get; init; }

    /// <summary>Name of a picture or animation. The app decides what it stands for.</summary>
    public string? Visual { get; init; }
}

public sealed class TourStep(string id) : Hint(id)
{
    /// <summary>The page to open for this step, in the form the navigation of the app understands.</summary>
    public string? Route { get; init; }

    public Advance Advance { get; init; }

    /// <summary>The event that completes the step, for <see cref="Advance.Event"/>.</summary>
    public string? Event { get; init; }

    /// <summary>Leaves the step out when this is not met.</summary>
    public When? ShowWhen { get; init; }
}

/// <summary>Several steps in a row.</summary>
public sealed class Tour
{
    public Tour(string id, params IReadOnlyList<TourStep> steps)
    {
        if (steps.Count == 0 || steps.Any(step => step.Advance == Advance.Event && step.Event is null) || steps.Any(step => step.Advance == Advance.UseTarget && step.Target is null))
        {
            throw new ArgumentException("A tour needs steps. Steps that wait for an event or a target have to name it.", nameof(steps));
        }

        Id = id;
        Steps = steps;
    }

    public string Id { get; }

    public IReadOnlyList<TourStep> Steps { get; }

    /// <summary>Raise it to show a changed tour again.</summary>
    public int Version { get; init; } = 1;

    /// <summary>Starts the tour by itself. Without it the tour only starts when the app asks for it.</summary>
    public When? StartWhen { get; init; }
}

/// <summary>A single hint that appears by itself at the right moment, and only until it was understood.</summary>
public sealed class Tip(string id) : Hint(id)
{
    public When ShowWhen { get; init; } = When.Always;

    /// <summary>Gives up after this many times, even if the user never closed it on purpose.</summary>
    public int MaximumShown { get; init; } = 3;
}

/// <summary>A list of first steps that ticks itself off.</summary>
public sealed class Checklist(string id, params IReadOnlyList<ChecklistItem> items)
{
    public string Id { get; } = id;

    public TutorialText Title { get; init; }

    /// <summary>Shown once everything is done.</summary>
    public TutorialText DoneText { get; init; }

    public When ShowWhen { get; init; } = When.Always;

    public IReadOnlyList<ChecklistItem> Items { get; } = items;
}

public sealed class ChecklistItem(string id, When doneWhen)
{
    public string Id { get; } = id;

    public When DoneWhen { get; } = doneWhen;

    public TutorialText Title { get; init; }

    /// <summary>The page that opens when the user taps the entry.</summary>
    public string? Route { get; init; }

    public When ShowWhen { get; init; } = When.Always;
}
