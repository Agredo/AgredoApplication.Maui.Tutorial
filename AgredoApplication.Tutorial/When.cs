namespace AgredoApplication.Tutorial;

/// <summary>A condition on what the user has done so far. Combine conditions with <c>&amp;</c>, <c>|</c> and <c>!</c>.</summary>
public sealed class When(Func<TutorialState, bool> isMet)
{
    public static When Always { get; } = new(_ => true);

    /// <summary>The app reported the event at least this often.</summary>
    public static When Happened(string name, int times = 1) => new(state => state.CountOf(name) >= times);

    public static When Never(string name) => !Happened(name);

    /// <summary>The tour was finished or ended by the user.</summary>
    public static When TourSeen(string tourId) => new(state => state.SeenTours.ContainsKey(tourId));

    public bool IsMet(TutorialState state) => isMet(state);

    public static When operator &(When left, When right) => new(state => left.IsMet(state) && right.IsMet(state));

    public static When operator |(When left, When right) => new(state => left.IsMet(state) || right.IsMet(state));

    public static When operator !(When condition) => new(state => !condition.IsMet(state));
}
