using System.Text.Json;
using System.Text.Json.Serialization;
using AgredoApplication.Tutorial;

namespace AgredoApplication.Maui.Tutorial;

/// <summary>Keeps the state in the preferences of the app.</summary>
public sealed class PreferencesTutorialStore(IPreferences preferences) : ITutorialStore
{
    private const string Key = "AgredoApplication.Tutorial";

    public TutorialState Load()
    {
        var json = preferences.Get(Key, string.Empty);
        try
        {
            return json.Length == 0 ? new TutorialState() : JsonSerializer.Deserialize(json, StateJson.Default.TutorialState) ?? new TutorialState();
        }
        catch (JsonException)
        {
            // Better to show a tip again than to keep the app from starting.
            return new TutorialState();
        }
    }

    public void Save(TutorialState state) => preferences.Set(Key, JsonSerializer.Serialize(state, StateJson.Default.TutorialState));
}

[JsonSerializable(typeof(TutorialState))]
internal sealed partial class StateJson : JsonSerializerContext;
