using AgredoApplication.Tutorial;
using Microsoft.Maui.Controls.Shapes;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>The built-in views. The parts are public, so views of your own can reuse them.</summary>
public static class TutorialViews
{
    private const double SmallestTarget = 44;

    public static View Bubble(BubbleContext context)
    {
        var (theme, labels, active, engine) = (context.Theme, context.Labels, context.Active, context.Engine);
        var body = new VerticalStackLayout { Spacing = 8 };
        if (active.Hint.Visual is { } name && context.Options.CreateVisual(name) is { } visual)
        {
            visual.HeightRequest = theme.VisualHeight;
            body.Add(visual);
        }

        if (!active.Hint.Title.IsEmpty)
        {
            body.Add(Title(active.Hint.Title.Value, theme));
        }

        if (!active.Hint.Text.IsEmpty)
        {
            body.Add(Text(active.Hint.Text.Value, theme));
        }

        var isTour = active.Tour is not null;
        var buttons = new Grid
        {
            ColumnDefinitions = [new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto)],
            ColumnSpacing = 4,
        };
        if (isTour)
        {
            if (!active.IsLast)
            {
                var end = QuietButton(labels.EndTour(), theme);
                end.Clicked += (_, _) => engine.Close();
                buttons.Add(end);
            }

            var position = Text(labels.Position(active.Position, active.Count), theme, isSmall: true);
            position.VerticalOptions = LayoutOptions.Center;
            position.HorizontalOptions = LayoutOptions.Center;
            buttons.Add(position, 1);
        }

        if (active.CanGoBack)
        {
            var back = QuietButton(labels.Back(), theme);
            back.Clicked += (_, _) => engine.Back();
            buttons.Add(back, 2);
        }

        if (context.HasNextButton)
        {
            var next = PrimaryButton(!isTour ? labels.Understood() : active.IsLast ? labels.Finish() : labels.Next(), theme);
            next.Clicked += (_, _) => engine.Next();
            buttons.Add(next, 3);
        }

        body.Add(buttons);
        return Card(body, theme);
    }

    public static Border Card(View content, TutorialTheme theme) => new()
    {
        Content = content,
        BackgroundColor = theme.Surface,
        Stroke = theme.Stroke,
        StrokeThickness = 1,
        StrokeShape = new RoundRectangle { CornerRadius = theme.CornerRadius },
        Padding = new Thickness(16, 14, 16, 10),
    };

    public static Label Title(string text, TutorialTheme theme)
    {
        var label = new Label
        {
            Text = text,
            TextColor = theme.Text,
            FontSize = theme.TitleSize,
            FontFamily = theme.TitleFontFamily ?? theme.FontFamily,
            FontAttributes = theme.TitleFontFamily is null ? FontAttributes.Bold : FontAttributes.None,
        };
        SemanticProperties.SetHeadingLevel(label, SemanticHeadingLevel.Level2);
        return label;
    }

    public static Label Text(string text, TutorialTheme theme, bool isSmall = false) => new()
    {
        Text = text,
        TextColor = isSmall ? theme.SecondaryText : theme.Text,
        FontSize = isSmall ? theme.SmallTextSize : theme.TextSize,
        FontFamily = theme.FontFamily,
    };

    public static Button PrimaryButton(string text, TutorialTheme theme) => Button(text, theme, theme.Accent, theme.OnAccent, theme.TextSize);

    public static Button QuietButton(string text, TutorialTheme theme) => Button(text, theme, Colors.Transparent, theme.SecondaryText, theme.SmallTextSize);

    private static Button Button(string text, TutorialTheme theme, Color background, Color color, double size) => new()
    {
        Text = text,
        TextColor = color,
        BackgroundColor = background,
        BorderWidth = 0,
        CornerRadius = theme.CornerRadius,
        MinimumHeightRequest = SmallestTarget,
        Padding = new Thickness(background == Colors.Transparent ? 6 : 16, 6),
        FontSize = size,
        FontFamily = theme.TitleFontFamily ?? theme.FontFamily,
        FontAttributes = theme.TitleFontFamily is null ? FontAttributes.Bold : FontAttributes.None,
    };
}
