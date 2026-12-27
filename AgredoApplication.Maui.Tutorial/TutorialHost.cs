using AgredoApplication.Tutorial;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>Connects the engine with the pages. Call <see cref="Attach"/> once in the constructor of the app.</summary>
public sealed class TutorialHost(ITutorialEngine engine, TutorialOptions options)
{
    private static readonly TimeSpan TargetInterval = TimeSpan.FromMilliseconds(250);

    private ContentPage? page;
    private TutorialOverlay? overlay;
    private Action? forgetTarget;
    private Hint? shown;
    private Hint? navigatedFor;
    private int round;
    private long readyAt;

    public void Attach(Application app)
    {
        app.PageAppearing += (_, appearing) => OnAppearing(appearing);
        app.PageDisappearing += (_, disappearing) => OnDisappearing(disappearing);
        engine.Changed += (_, _) => app.Dispatcher.Dispatch(() => _ = RefreshAsync());
    }

    private void OnAppearing(Page appearing)
    {
        // Shells and tabs report themselves too.
        if (appearing is ContentPage content && !options.IsExcluded(content))
        {
            page = content;
            LetSettle();
            _ = RefreshAsync();
        }
    }

    private void OnDisappearing(Page disappearing)
    {
        if (disappearing == page)
        {
            Remove();
            page = null;
        }
    }

    private void LetSettle() => readyAt = Environment.TickCount64 + (long)options.StartDelay.TotalMilliseconds;

    private async Task RefreshAsync()
    {
        // Only the latest call goes on after a wait.
        var current = ++round;
        await Task.Delay((int)Math.Max(0, readyAt - Environment.TickCount64));
        if (current != round || page is not { } present)
        {
            return;
        }

        if (engine.Active is not { } active)
        {
            Remove();
            engine.Look(TutorialTarget.NamesOn(present)); // Comes back here through Changed when it finds something.
            return;
        }

        if (active.Hint == shown)
        {
            return;
        }

        Remove();
        var target = active.Hint.Target is { } name ? TutorialTarget.Find(name, present) : null;
        if (target is null && active.Step?.Route is { } route && navigatedFor != active.Hint)
        {
            navigatedFor = active.Hint;
            await options.Navigate(route); // The page that appears continues.
            if (current == round)
            {
                LetSettle();
                await RefreshAsync();
            }

            return;
        }

        for (var waited = TimeSpan.Zero; target is null && active.Hint.Target is { } missing; waited += TargetInterval)
        {
            if (waited >= options.TargetTimeout)
            {
                engine.TargetMissing();
                return;
            }

            await Task.Delay(TargetInterval);
            if (current != round || page != present)
            {
                return;
            }

            target = TutorialTarget.Find(missing, present);
        }

        await ShowAsync(active, target, present);
    }

    private async Task ShowAsync(ActiveHint active, VisualElement? target, ContentPage present)
    {
        shown = active.Hint;
        var context = new BubbleContext(active, engine, options.CurrentTheme, options.Labels, options);
        var layer = overlay = new TutorialOverlay(context, target) { Opacity = 0 };
        LayerOf(present).Add(layer);
        if (target is not null)
        {
            forgetTarget = Watch(target);
        }

        await layer.FollowAsync();
        await layer.FadeToAsync(1, context.Theme.FadeMilliseconds);
        SemanticScreenReader.Announce($"{active.Hint.Title.Value}. {active.Hint.Text.Value}");
    }

    private void Remove()
    {
        forgetTarget?.Invoke();
        forgetTarget = null;
        shown = null;
        if (overlay is { } old)
        {
            overlay = null;
            old.Release();
            (old.Parent as Layout)?.Remove(old);
        }
    }

    /// <summary>Tells the engine when the user uses the element. Its own function stays as it is.</summary>
    private Action Watch(VisualElement target)
    {
        void OnUsed(object? sender, EventArgs e) => engine.TargetUsed();

        switch (target)
        {
            case Button button:
                button.Clicked += OnUsed;
                return () => button.Clicked -= OnUsed;
            case ImageButton button:
                button.Clicked += OnUsed;
                return () => button.Clicked -= OnUsed;
            case View view:
                var tap = new TapGestureRecognizer();
                tap.Tapped += (_, _) => engine.TargetUsed();
                view.GestureRecognizers.Add(tap);
                return () => view.GestureRecognizers.Remove(tap);
            default:
                return () => { };
        }
    }

    /// <summary>
    /// The first hint puts the content of the page into a grid, so the overlay can lie on top. The grid
    /// stays, a second change would only cause flicker.
    /// </summary>
    private static TutorialLayer LayerOf(ContentPage page)
    {
        if (page.Content is TutorialLayer existing)
        {
            return existing;
        }

        var content = page.Content;
        page.Content = null;
        var layer = new TutorialLayer();
        if (content is not null)
        {
            layer.Add(content);
        }

        page.Content = layer;
        return layer;
    }
}

/// <summary>Holds the content of a page and the overlay. Use it as the root of a page to avoid the exchange at runtime.</summary>
public sealed class TutorialLayer : Grid;
