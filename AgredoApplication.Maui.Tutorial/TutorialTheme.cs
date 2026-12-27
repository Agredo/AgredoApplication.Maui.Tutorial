namespace AgredoApplication.Maui.Tutorial;

/// <summary>Colours, fonts and shapes. Copy one of the presets with <c>with { … }</c> and change what you need.</summary>
public sealed record TutorialTheme
{
    public static TutorialTheme Light { get; } = new();

    public static TutorialTheme Dark { get; } = new()
    {
        Surface = Color.FromArgb("#262626"),
        Stroke = Color.FromArgb("#4A4A4A"),
        Text = Color.FromArgb("#F5F5F5"),
        SecondaryText = Color.FromArgb("#B5B5B5"),
        Accent = Color.FromArgb("#8AB4FF"),
        OnAccent = Color.FromArgb("#0B1730"),
    };

    /// <summary>Lies over the page during a tour.</summary>
    public Color Shade { get; init; } = Color.FromArgb("#B0000000");

    public Color Surface { get; init; } = Colors.White;
    public Color Stroke { get; init; } = Color.FromArgb("#D5D9E0");
    public Color Text { get; init; } = Color.FromArgb("#15181E");
    public Color SecondaryText { get; init; } = Color.FromArgb("#5A6270");

    /// <summary>The ring around the element, the button and finished entries.</summary>
    public Color Accent { get; init; } = Color.FromArgb("#2457D6");

    public Color OnAccent { get; init; } = Colors.White;

    /// <summary>Null uses the font of the system.</summary>
    public string? FontFamily { get; init; }

    /// <summary>For titles and buttons. Null makes them bold instead.</summary>
    public string? TitleFontFamily { get; init; }

    public double TitleSize { get; init; } = 18;
    public double TextSize { get; init; } = 15;
    public double SmallTextSize { get; init; } = 13;
    public int CornerRadius { get; init; } = 14;
    public double MaximumBubbleWidth { get; init; } = 420;
    public double RingPadding { get; init; } = 6;
    public double VisualHeight { get; init; } = 140;
    public uint FadeMilliseconds { get; init; } = 180;
}
