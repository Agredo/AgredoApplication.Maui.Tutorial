using AgredoApplication.Tutorial;
using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>Shows a checklist as a card. Invisible while there is nothing to show.</summary>
public partial class ChecklistView : ContentView
{
    private ITutorialEngine? engine;
    private TutorialOptions? options;

    public ChecklistView()
    {
        IsVisible = false;
        Loaded += (_, _) =>
        {
            if (engine is not null)
            {
                engine.Changed -= OnEngineChanged;
                engine.Changed += OnEngineChanged;
                Refresh();
            }
        };
        Unloaded += (_, _) =>
        {
            if (engine is not null)
            {
                engine.Changed -= OnEngineChanged;
            }
        };
    }

    [BindableProperty(PropertyChangedMethodName = nameof(OnChecklistChanged))]
    public partial string? ChecklistId { get; set; }

    /// <summary>Builds the card again, for example after the language changed.</summary>
    public void Refresh()
    {
        if (engine is null || options is null || ChecklistId is not { } id || engine.GetChecklist(id) is not { } status)
        {
            IsVisible = false;
            Content = null;
            return;
        }

        var theme = options.CurrentTheme;
        var labels = options.Labels;
        var hide = TutorialViews.QuietButton(labels.HideChecklist(), theme);
        hide.Clicked += (_, _) => engine.HideChecklist(id);
        var title = TutorialViews.Title(status.Checklist.Title.Value, theme);
        title.VerticalOptions = LayoutOptions.Center;
        var top = new Grid { ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)] };
        top.Add(title);
        top.Add(hide, 1);

        var list = new VerticalStackLayout { Spacing = 2 };
        list.Add(top);
        list.Add(new ProgressBar { Progress = status.Progress, ProgressColor = theme.Accent });
        list.Add(TutorialViews.Text(labels.Position(status.Done, status.Entries.Count), theme, isSmall: true));
        foreach (var entry in status.Entries)
        {
            list.Add(Row(entry, theme, labels));
        }

        if (status.IsComplete && !status.Checklist.DoneText.IsEmpty)
        {
            list.Add(TutorialViews.Text(status.Checklist.DoneText.Value, theme));
        }

        Content = TutorialViews.Card(list, theme);
        IsVisible = true;
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (engine is null && Handler?.MauiContext?.Services is { } services)
        {
            engine = services.GetRequiredService<ITutorialEngine>();
            options = services.GetRequiredService<TutorialOptions>();
            engine.Changed += OnEngineChanged;
            Refresh();
        }
    }

    private static void OnChecklistChanged(BindableObject bindable, object oldValue, object newValue) => ((ChecklistView)bindable).Refresh();

    private void OnEngineChanged(object? sender, EventArgs e) => Dispatcher.Dispatch(Refresh);

    private Grid Row(ChecklistEntry entry, TutorialTheme theme, TutorialLabels labels)
    {
        var title = entry.Item.Title.Value;
        var row = new Grid
        {
            ColumnDefinitions = [new ColumnDefinition(28), new ColumnDefinition(GridLength.Star)],
            MinimumHeightRequest = 44,
        };
        var mark = TutorialViews.Title(entry.IsDone ? "✓" : "○", theme);
        mark.TextColor = entry.IsDone ? theme.Accent : theme.SecondaryText;
        mark.VerticalOptions = LayoutOptions.Center;
        AutomationProperties.SetIsInAccessibleTree(mark, false);
        var text = TutorialViews.Text(title, theme);
        text.VerticalOptions = LayoutOptions.Center;
        text.TextColor = entry.IsDone ? theme.SecondaryText : theme.Text;
        row.Add(mark);
        row.Add(text, 1);
        if (entry.IsDone)
        {
            SemanticProperties.SetDescription(text, $"{title}, {labels.Completed()}");
        }
        else if (entry.Item.Route is { } route)
        {
            // The whole row is a button, for the keyboard and the screen reader too.
            var open = new Button { BackgroundColor = Colors.Transparent, BorderWidth = 0 };
            SemanticProperties.SetDescription(open, title);
            open.Clicked += async (_, _) => await options!.Navigate(route);
            row.Add(open);
            Grid.SetColumnSpan(open, 2);
        }

        return row;
    }
}
