using AgredoApplication.Tutorial;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>
/// Lies over the page and shows one hint. Four dimmed pieces surround the element, so the element
/// itself can be used without any tricks.
/// </summary>
internal sealed class TutorialOverlay : AbsoluteLayout
{
    private readonly VisualElement? target;
    private readonly TutorialTheme theme;
    private readonly Placement placement;
    private readonly List<BoxView> shades = [];
    private readonly View bubble;
    private readonly Border ring;
    private readonly BoxView? cover;
    private readonly List<ScrollView> scrolls = [];

    public TutorialOverlay(BubbleContext context, VisualElement? target)
    {
        this.target = target;
        theme = context.Theme;
        placement = context.Active.Hint.Placement;

        // The surface itself lets everything through, only its children do not.
        InputTransparent = true;
        CascadeInputTransparent = false;

        // A tip and a step that waits for an event must not keep the user from using the page.
        var step = context.Active.Step;
        if (step is not null && step.Advance != Advance.Event)
        {
            for (var index = 0; index < 4; index++)
            {
                shades.Add(Blocker(theme.Shade));
                Children.Add(shades[index]);
            }

            if (step.Advance == Advance.Button)
            {
                cover = Blocker(Colors.Transparent);
                Children.Add(cover);
            }
        }

        ring = new Border
        {
            Stroke = theme.Accent,
            StrokeThickness = 2,
            StrokeShape = new RoundRectangle { CornerRadius = theme.CornerRadius },
            BackgroundColor = Colors.Transparent,
            InputTransparent = true,
        };
        AutomationProperties.SetIsInAccessibleTree(ring, false);
        Children.Add(ring);

        bubble = context.Options.CreateBubble(context);
        Children.Add(bubble);

        SizeChanged += (_, _) => Arrange();
        bubble.SizeChanged += (_, _) => Arrange();
    }

    /// <summary>Follows the element while the page scrolls or changes.</summary>
    public async Task FollowAsync()
    {
        if (target is null)
        {
            return;
        }

        target.SizeChanged += OnMoved;
        for (var parent = target.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is ScrollView scroll)
            {
                scrolls.Add(scroll);
                scroll.Scrolled += OnScrolled;
            }
        }

        if (scrolls is [var nearest, ..])
        {
            await nearest.ScrollToAsync(target, ScrollToPosition.Center, true);
            Arrange();
        }
    }

    public void Release()
    {
        if (target is not null)
        {
            target.SizeChanged -= OnMoved;
        }

        foreach (var scroll in scrolls)
        {
            scroll.Scrolled -= OnScrolled;
        }

        scrolls.Clear();
    }

    private void OnMoved(object? sender, EventArgs e) => Arrange();

    private void OnScrolled(object? sender, ScrolledEventArgs e) => Arrange();

    private void Arrange()
    {
        if (Width <= 0 || Height <= 0 || Parent is not VisualElement root)
        {
            return;
        }

        var spotlight = Spotlight.Compute(
            Width,
            Height,
            target is null ? null : TutorialTarget.BoundsIn(target, root),
            Math.Max(bubble.Height, 0),
            placement,
            theme.MaximumBubbleWidth,
            theme.RingPadding);

        for (var index = 0; index < shades.Count; index++)
        {
            Place(shades[index], index < spotlight.Shades.Count ? spotlight.Shades[index] : default);
        }

        Place(ring, spotlight.Hole ?? default);
        if (cover is not null)
        {
            Place(cover, spotlight.Hole ?? default);
        }

        SetLayoutBounds((BindableObject)bubble, new Rect(spotlight.Bubble.X, spotlight.Bubble.Y, spotlight.Bubble.Width, AutoSize));
    }

    private static void Place(View view, Area area)
    {
        view.IsVisible = !area.IsEmpty;
        SetLayoutFlags(view, AbsoluteLayoutFlags.None);
        SetLayoutBounds(view, new Rect(area.X, area.Y, Math.Max(area.Width, 0), Math.Max(area.Height, 0)));
    }

    private static BoxView Blocker(Color color)
    {
        var box = new BoxView { Color = color, BackgroundColor = color };

        // Without a gesture Android would pass the touch on to the page.
        box.GestureRecognizers.Add(new TapGestureRecognizer());
        AutomationProperties.SetIsInAccessibleTree(box, false);
        return box;
    }
}
