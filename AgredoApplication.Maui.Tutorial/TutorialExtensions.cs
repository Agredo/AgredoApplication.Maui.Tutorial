using AgredoApplication.Tutorial;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AgredoApplication.Maui.Tutorial;

public static class TutorialExtensions
{
    /// <summary>
    /// Registers tutorials. Services that are registered before this call win, for example an
    /// <see cref="ITutorialStore"/> of your own.
    /// </summary>
    /// <param name="plan">Creates the tours, tips and checklists of the app.</param>
    public static MauiAppBuilder UseAgredoTutorial(this MauiAppBuilder builder, Func<IServiceProvider, TutorialPlan> plan, Action<TutorialOptions>? configure = null)
    {
        var options = new TutorialOptions();
        configure?.Invoke(options);
        builder.Services.AddSingleton(options);
        builder.Services.TryAddSingleton(plan);
        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.TryAddSingleton<ITutorialStore>(_ => new PreferencesTutorialStore(Preferences.Default));
        builder.Services.TryAddSingleton<ITutorialEngine, TutorialEngine>();
        builder.Services.TryAddSingleton<TutorialHost>();
        return builder;
    }
}
