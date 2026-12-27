namespace AgredoApplication.Maui.Tutorial;

internal static class ScreenReader
{
    /// <summary>Says nothing on hosts without a screen reader interface, such as plain net11.0.</summary>
    public static void Announce(string text)
    {
        try
        {
            SemanticScreenReader.Announce(text);
        }
        catch (Exception exception) when (exception is NotImplementedException or NotSupportedException)
        {
        }
    }
}
