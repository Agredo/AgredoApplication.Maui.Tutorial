namespace AgredoApplication.Tutorial;

/// <summary>Everything that is remembered. All rules read from here.</summary>
public sealed class TutorialState
{
    /// <summary>How often the app reported each event.</summary>
    public Dictionary<string, int> Events { get; set; } = [];

    /// <summary>The version of every tour that was finished or ended.</summary>
    public Dictionary<string, int> SeenTours { get; set; } = [];

    /// <summary>How often each tip was shown.</summary>
    public Dictionary<string, int> ShownTips { get; set; } = [];

    /// <summary>Tips the user has understood.</summary>
    public HashSet<string> ClosedTips { get; set; } = [];

    public HashSet<string> HiddenChecklists { get; set; } = [];

    /// <summary>Day number of the last tip, so tips do not come one after the other.</summary>
    public int LastTipDay { get; set; }

    public int CountOf(string name) => Events.GetValueOrDefault(name);
}

/// <summary>Keeps the state. Replace it to store the state in a database or an account.</summary>
public interface ITutorialStore
{
    TutorialState Load();

    void Save(TutorialState state);
}

public sealed class MemoryTutorialStore : ITutorialStore
{
    private TutorialState state = new();

    public TutorialState Load() => state;

    public void Save(TutorialState state) => this.state = state;
}
