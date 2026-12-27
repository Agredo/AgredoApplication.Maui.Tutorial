namespace AgredoApplication.Tutorial;

/// <summary>All tours, tips and checklists of an app. The order decides what comes first.</summary>
public sealed class TutorialPlan
{
    public IReadOnlyList<Tour> Tours { get; init; } = [];

    public IReadOnlyList<Tip> Tips { get; init; } = [];

    public IReadOnlyList<Checklist> Checklists { get; init; } = [];

    /// <summary>Shows at most one new tip per day. Turn it off to show tips whenever they fit.</summary>
    public bool OneTipPerDay { get; init; } = true;
}
