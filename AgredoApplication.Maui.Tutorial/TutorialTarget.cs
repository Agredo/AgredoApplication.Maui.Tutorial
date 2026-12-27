using AgredoApplication.Tutorial;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>
/// Gives an element the name that steps and tips refer to:
/// <c>&lt;Button tutorial:TutorialTarget.Name="list.add" /&gt;</c>.
/// </summary>
public static class TutorialTarget
{
    public static readonly BindableProperty NameProperty =
        BindableProperty.CreateAttached("Name", typeof(string), typeof(TutorialTarget), null, propertyChanged: OnNameChanged);

    // Weak, because pages come and go.
    private static readonly List<WeakReference<VisualElement>> Elements = [];

    public static string? GetName(BindableObject element) => (string?)element.GetValue(NameProperty);

    public static void SetName(BindableObject element, string? name) => element.SetValue(NameProperty, name);

    /// <summary>The names of everything that can be seen on the page.</summary>
    internal static IReadOnlySet<string> NamesOn(Page page) =>
        On(page).Select(element => GetName(element)!).ToHashSet();

    internal static VisualElement? Find(string name, Page page) => On(page).FirstOrDefault(element => GetName(element) == name);

    /// <summary>Position on the page, relative to <paramref name="root"/>.</summary>
    internal static Area BoundsIn(VisualElement element, VisualElement root)
    {
        double x = 0, y = 0;
        for (var current = element; current is not null && current != root; current = current.Parent as VisualElement)
        {
            x += current.X + current.TranslationX;
            y += current.Y + current.TranslationY;
            if (current.Parent is ScrollView scroll)
            {
                x -= scroll.ScrollX;
                y -= scroll.ScrollY;
            }
        }

        return new Area(x, y, element.Width, element.Height);
    }

    private static IEnumerable<VisualElement> On(Page page)
    {
        Elements.RemoveAll(reference => !reference.TryGetTarget(out _));
        return Elements
            .Select(reference => reference.TryGetTarget(out var element) ? element : null)
            .OfType<VisualElement>()
            .Where(element => GetName(element) is not null && element.IsLoaded && element.Width > 0 && element.Height > 0 && IsShownOn(element, page))
            .ToList();
    }

    private static bool IsShownOn(VisualElement element, Page page)
    {
        for (Element? current = element; current is not null; current = current.Parent)
        {
            if (current == page)
            {
                return true;
            }

            if (current is VisualElement { IsVisible: false })
            {
                return false;
            }
        }

        return false;
    }

    private static void OnNameChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if (oldValue is null && bindable is VisualElement element)
        {
            Elements.Add(new WeakReference<VisualElement>(element));
        }
    }
}
