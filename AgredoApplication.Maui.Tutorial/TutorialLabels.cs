using System.Globalization;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>
/// The texts of the buttons. German and English are built in and follow the language of the app. Set
/// the functions to use your own resources.
/// </summary>
public sealed class TutorialLabels
{
    public Func<string> Next { get; set; } = () => Pick("Weiter", "Next");
    public Func<string> Back { get; set; } = () => Pick("Zurück", "Back");
    public Func<string> Finish { get; set; } = () => Pick("Fertig", "Done");
    public Func<string> Understood { get; set; } = () => Pick("Verstanden", "Got it");
    public Func<string> EndTour { get; set; } = () => Pick("Tour beenden", "End tour");
    public Func<string> HideChecklist { get; set; } = () => Pick("Ausblenden", "Hide");
    public Func<string> Completed { get; set; } = () => Pick("erledigt", "done");
    public Func<int, int, string> Position { get; set; } = (step, count) => Pick($"{step} von {count}", $"{step} of {count}");

    private static string Pick(string german, string english) =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "de" ? german : english;
}
