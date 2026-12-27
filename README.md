# AgredoApplication.Maui.Tutorial

**English** · [Deutsch](https://github.com/Agredo/AgredoApplication.Maui.Tutorial/blob/main/README.de.md)

Tutorials for .NET MAUI that react to what people do. The app reports events such as `workout.finished`, and four building blocks use them:

| Block | What it does | Good for |
|---|---|---|
| **Tour** | highlights one element after the other and explains it | the first look at a page |
| **Steps to join in** | the tour waits until the user has done something | things you learn by doing |
| **Tip** | one hint at the right moment, until it was understood | features people overlook |
| **Checklist** | first steps that tick themselves off | the first days with the app |

Users can leave a tour at any time. Tips come at most once a day by default.

## Setup

Requires .NET 11. `AgredoApplication.Maui.Tutorial` targets `net11.0` as well as `net11.0-android`, `net11.0-ios` (15.0 and newer), `net11.0-maccatalyst` (15.0 and newer) and `net11.0-windows10.0.19041.0`. Apps on a newer Windows build, such as `net11.0-windows10.0.26100.0`, can use it too.

```
dotnet add package AgredoApplication.Maui.Tutorial
```

View models and services in projects of their own only need `AgredoApplication.Tutorial`, which does not know MAUI.

```csharp
builder.UseAgredoTutorial(_ => new TutorialPlan
{
    Tours =
    [
        new Tour("list",
            new TourStep("welcome") { Title = "Your list", Text = "Everything you save ends up here." },
            new TourStep("add") { Target = "list.add", Title = "Add something", Text = "Tap the button.", Advance = Advance.UseTarget },
            new TourStep("save") { Text = "Fill in the form and save it.", Advance = Advance.Event, Event = "entry.saved" },
            new TourStep("done") { Title = "Well done!" })
        {
            StartWhen = When.Always,
        },
    ],
    Tips =
    [
        new Tip("search")
        {
            Target = "list.search",
            Text = "Looking for something? Search is faster than scrolling.",
            ShowWhen = When.Happened("list.opened", 5) & When.Never("search.used"),
        },
    ],
    Checklists =
    [
        new Checklist("start",
            new ChecklistItem("first", When.Happened("entry.saved")) { Title = "Save your first entry", Route = "//list" },
            new ChecklistItem("search", When.Happened("search.used")) { Title = "Try the search" })
        {
            Title = "First steps",
        },
    ],
});
```

Connect it once in the app:

```csharp
public App(TutorialHost tutorials)
{
    InitializeComponent();
    tutorials.Attach(this);
}
```

Name the elements in XAML, and place the checklist where you like:

```xml
xmlns:tutorial="clr-namespace:AgredoApplication.Maui.Tutorial;assembly=AgredoApplication.Maui.Tutorial"

<tutorial:ChecklistView ChecklistId="start" />
<Button tutorial:TutorialTarget.Name="list.add" Text="Add" />
```

Report what happens, for example in a view model:

```csharp
public class EditViewModel(ITutorialEngine tutorial)
{
    private void Saved() => tutorial.Report("entry.saved");
}
```

## Customizing

- **Look:** `options.Theme = TutorialTheme.Light with { Accent = …, FontFamily = … }`, and `DarkTheme` for dark mode.
- **Button texts:** `options.Labels`. German and English are built in.
- **Texts from resources:** `Title = new TutorialText(() => Strings.Title)`. The text follows a change of the language.
- **Pictures and animations:** set `Visual` and turn the name into a view with `options.CreateVisual`.
- **Your own bubble:** `options.CreateBubble`. `TutorialViews` has the parts of the built-in one.
- **Another place for the state:** register your own `ITutorialStore` before `UseAgredoTutorial`.
- **Navigation without Shell:** `options.Navigate`.
- **Show a changed tour again:** raise `Version`.

## Good to know

- The highlighted element is really free, not a picture of it. That is why it can be used during the tour, also with a screen reader.
- Elements have to be part of the page. Tabs, the navigation bar and the flyout menu belong to the system and cannot be highlighted.
- Rows inside a `CollectionView` are not positioned reliably. Highlight the list itself or a button next to it.
- If an element is missing, the tour goes on without it after three seconds.
- The first hint on a page puts its content into a `TutorialLayer`. Use a `TutorialLayer` as the root of the page to avoid that.
- A tour or tip is looked for when a page appears and when an event is reported.

## Structure

```
AgredoApplication.Tutorial        → rules, state and geometry, no user interface
AgredoApplication.Maui.Tutorial   → overlay, bubble, checklist, themes
AgredoApplication.Tutorial.Tests  → xUnit v3
```

[UniFit](https://github.com/Agredo/UniFit) uses this framework.

## Publishing

Every merged pull request publishes both packages on nuget.org and creates a GitHub release. By default 0.1.0 is followed by 0.1.1. The labels `minor` and `major` raise that part instead, `no-release` publishes nothing, and changes to documentation alone publish nothing either. The workflow can also be started by hand.

## License

[MIT](https://github.com/Agredo/AgredoApplication.Maui.Tutorial/blob/main/LICENSE)
