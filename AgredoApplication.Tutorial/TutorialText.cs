namespace AgredoApplication.Tutorial;

/// <summary>
/// A text that is read when it is shown. Pass a plain string, or a function when the text comes from
/// resources, so a change of the language is picked up.
/// </summary>
public readonly struct TutorialText(Func<string> read)
{
    private readonly Func<string>? read = read;

    public string Value => read?.Invoke() ?? string.Empty;

    public bool IsEmpty => string.IsNullOrEmpty(Value);

    public static implicit operator TutorialText(string text) => new(() => text);

    public override string ToString() => Value;
}
