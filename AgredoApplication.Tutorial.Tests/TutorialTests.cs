using AgredoApplication.Tutorial;
using Xunit;

namespace AgredoApplication.Tutorial.Tests;

public class TutorialTests
{
    private static readonly HashSet<string> Nothing = [];

    private readonly MemoryTutorialStore store = new();
    private readonly Clock clock = new();
    private readonly TutorialPlan plan = new()
    {
        Tours =
        [
            new Tour(
                "first",
                new TourStep("list") { Target = "list" },
                new TourStep("add") { Target = "add", Advance = Advance.UseTarget },
                new TourStep("save") { Advance = Advance.Event, Event = "saved" },
                new TourStep("pro") { ShowWhen = When.Happened("pro") },
                new TourStep("end"))
            {
                StartWhen = When.Happened("welcome"),
            },
            new Tour("manual", new TourStep("only")),
        ],
        Tips =
        [
            new Tip("search") { Target = "search", ShowWhen = When.Happened("opened", 2) & When.Never("searched") },
            new Tip("share") { Target = "share" },
        ],
        Checklists =
        [
            new Checklist(
                "start",
                new ChecklistItem("save", When.Happened("saved")),
                new ChecklistItem("search", When.Happened("searched")),
                new ChecklistItem("pro", When.Happened("exported")) { ShowWhen = When.Happened("pro") }),
        ],
    };

    private TutorialEngine engine;

    public TutorialTests() => engine = Restart();

    [Fact]
    public void A_tour_starts_when_its_condition_and_its_first_element_are_there()
    {
        engine.Look(new HashSet<string> { "list" });
        Assert.Null(engine.Active);
        engine.Report("welcome");
        engine.Look(Nothing);
        Assert.Null(engine.Active);
        engine.Look(new HashSet<string> { "list" });
        Assert.Equal(("list", 1, 4), (engine.Active!.Hint.Id, engine.Active.Position, engine.Active.Count));
    }

    [Fact]
    public void Every_step_waits_for_its_own_signal()
    {
        engine.StartTour("first");
        engine.TargetUsed(); // Not what the first step waits for.
        Assert.Equal("list", engine.Active!.Hint.Id);
        engine.Next();
        Assert.True(engine.Active!.CanGoBack);
        engine.TargetUsed();
        Assert.False(engine.Active!.CanGoBack); // What the user did cannot be taken back.
        engine.Report("something");
        Assert.Equal("save", engine.Active!.Hint.Id);
        engine.Report("saved");
        Assert.True(engine.Active!.IsLast);
        engine.Next();
        Assert.Null(engine.Active);
    }

    [Fact]
    public void A_seen_tour_only_comes_back_with_a_new_version()
    {
        engine.Report("welcome");
        engine.StartTour("first");
        engine.Close();
        engine = Restart();
        engine.Look(new HashSet<string> { "list" });
        Assert.Null(engine.Active);

        var update = new TutorialPlan { Tours = [new Tour("first", new TourStep("new")) { Version = 2, StartWhen = When.Always }] };
        var later = new TutorialEngine(update, store, clock);
        later.Look(Nothing);
        Assert.Equal("new", later.Active!.Hint.Id);
    }

    [Fact]
    public void A_missing_element_does_not_stop_a_tour()
    {
        engine.StartTour("first");
        engine.TargetMissing();
        Assert.Equal("add", engine.Active!.Hint.Id);
    }

    [Fact]
    public void Tips_come_at_the_right_moment_and_one_per_day()
    {
        var both = new HashSet<string> { "search", "share" };
        engine.Report("opened");
        engine.Report("opened");
        engine.Look(both);
        Assert.Equal("search", engine.Active!.Hint.Id);
        engine.TargetUsed();
        engine.Look(both);
        Assert.Null(engine.Active);

        clock.Now = clock.Now.AddDays(1);
        engine.Look(both);
        Assert.Equal("share", engine.Active!.Hint.Id);
    }

    [Fact]
    public void A_tip_that_is_ignored_gives_up()
    {
        var shown = 0;
        for (var day = 0; day < 6; day++)
        {
            engine.Look(new HashSet<string> { "share" });
            shown += engine.Active is null ? 0 : 1;
            engine.TargetMissing();
            clock.Now = clock.Now.AddDays(1);
        }

        Assert.Equal(3, shown);
    }

    [Fact]
    public void A_checklist_ticks_itself_off()
    {
        Assert.Equal((0, 2), (engine.GetChecklist("start")!.Done, engine.GetChecklist("start")!.Entries.Count));
        engine.Report("saved");
        engine = Restart();
        Assert.Equal(.5, engine.GetChecklist("start")!.Progress);
        engine.Report("searched");
        Assert.True(engine.GetChecklist("start")!.IsComplete);
        engine.HideChecklist("start");
        Assert.Null(engine.GetChecklist("start"));
        engine.Reset();
        Assert.True(engine.GetChecklist("start")!.IsComplete);
    }

    [Fact]
    public void Conditions_can_be_combined()
    {
        var state = new TutorialState { Events = { ["a"] = 2 } };
        Assert.True((When.Happened("a", 2) & When.Never("b")).IsMet(state));
        Assert.True((When.Happened("b") | When.Happened("a")).IsMet(state));
        Assert.False((!When.Happened("a")).IsMet(state));
        Assert.Throws<ArgumentException>(() => new Tour("broken", new TourStep("a") { Advance = Advance.Event }));
    }

    [Fact]
    public void The_element_stays_free_and_the_rest_is_covered()
    {
        var target = new Area(100, 200, 80, 40);
        var spotlight = Spotlight.Compute(400, 800, target, 150, Placement.Auto);
        Assert.True(spotlight.IsBelow);
        Assert.Equal(new Area(94, 194, 92, 52), spotlight.Hole);
        Assert.Equal(400 * 800, spotlight.Shades.Sum(shade => shade.Width * shade.Height) + (92 * 52));
        Assert.True(spotlight.Bubble.Y >= spotlight.Hole!.Value.Bottom);
    }

    [Theory]
    [InlineData(700, Placement.Auto, false)] // At the bottom: only room above.
    [InlineData(700, Placement.Below, false)]
    [InlineData(20, Placement.Above, true)]
    [InlineData(400, Placement.Above, false)]
    [InlineData(400, Placement.Below, true)]
    public void The_bubble_goes_where_it_fits(double y, Placement placement, bool isBelow)
    {
        var spotlight = Spotlight.Compute(400, 800, new Area(0, y, 400, 60), 200, placement);
        Assert.Equal(isBelow, spotlight.IsBelow);
        Assert.InRange(spotlight.Bubble.Y, 0, 600);
    }

    [Fact]
    public void Without_a_visible_element_the_bubble_is_in_the_middle()
    {
        Assert.Null(Spotlight.Compute(400, 800, null, 200, Placement.Auto).Hole);
        var outside = Spotlight.Compute(400, 800, new Area(0, 900, 100, 50), 200, Placement.Auto);
        Assert.Null(outside.Hole);
        Assert.Equal(300, outside.Bubble.Y);
    }

    private TutorialEngine Restart() => new(plan, store, clock);

    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 5, 12, 0, 0, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
