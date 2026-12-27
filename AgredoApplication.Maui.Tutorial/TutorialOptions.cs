using AgredoApplication.Tutorial;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>Everything a bubble needs.</summary>
public sealed record BubbleContext(ActiveHint Active, ITutorialEngine Engine, TutorialTheme Theme, TutorialLabels Labels, TutorialOptions Options)
{
    /// <summary>False when the user moves on by doing something.</summary>
    public bool HasNextButton => Active.Step?.Advance is null or Advance.Button;
}

/// <summary>How tutorials look and where they appear. Set in <c>UseAgredoTutorial</c>.</summary>
public sealed class TutorialOptions
{
    public TutorialTheme Theme { get; set; } = TutorialTheme.Light;

    /// <summary>Used while the app is dark. Set it to null to always use <see cref="Theme"/>.</summary>
    public TutorialTheme? DarkTheme { get; set; } = TutorialTheme.Dark;

    public TutorialLabels Labels { get; } = new();

    /// <summary>Replaces the whole bubble.</summary>
    public Func<BubbleContext, View> CreateBubble { get; set; } = TutorialViews.Bubble;

    /// <summary>Turns the name in <see cref="Hint.Visual"/> into a view. By default it is the name of an image.</summary>
    public Func<string, View?> CreateVisual { get; set; } = name => new Image { Source = name, Aspect = Aspect.AspectFit };

    /// <summary>Opens the page of a step or a checklist entry. By default with Shell.</summary>
    public Func<string, Task> Navigate { get; set; } = route => Shell.Current.GoToAsync(route);

    /// <summary>Pages that never show anything. By default these are modal pages.</summary>
    public Func<ContentPage, bool> IsExcluded { get; set; } = page => page.Navigation.ModalStack.Count > 0;

    /// <summary>Lets a new page load and settle first.</summary>
    public TimeSpan StartDelay { get; set; } = TimeSpan.FromMilliseconds(700);

    /// <summary>How long to wait for an element before the tour goes on without it.</summary>
    public TimeSpan TargetTimeout { get; set; } = TimeSpan.FromSeconds(3);

    internal TutorialTheme CurrentTheme =>
        DarkTheme is { } dark && Application.Current?.RequestedTheme == AppTheme.Dark ? dark : Theme;
}
