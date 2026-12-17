using Android.Content;
using Android.Speech.Tts;
using ClassicaCodex.Mac.Platform;

namespace ClassicaCodex.Droid;

/// <summary>
/// Read Aloud through the voices on the device. The engine takes a moment to
/// start, so it is started with the app, well before anyone can ask for it.
/// Voices that need a connection are left out, because the window says this
/// works offline, and so are the ones it would have to download first.
/// </summary>
internal sealed class DeviceSpeech : Java.Lang.Object, TextToSpeech.IOnInitListener, ISpeechEngine
{
    private readonly TextToSpeech _engine;
    private bool _ready;

    public DeviceSpeech(Context context) => _engine = new TextToSpeech(context, this);

    public void OnInit(OperationResult status) => _ready = status == OperationResult.Success;

    public bool IsSpeaking => _ready && _engine.IsSpeaking;

    private IEnumerable<Voice> Offline =>
        _ready
            ? (_engine.Voices ?? Array.Empty<Voice>()).Where(voice =>
                !voice.IsNetworkConnectionRequired
                && voice.Features?.Contains(TextToSpeech.Engine.KeyFeatureNotInstalled) != true)
            : Array.Empty<Voice>();

    /// <summary>The one chosen in Android's settings, or any for English, which most translations are in.</summary>
    public string? DefaultVoice
    {
        get
        {
            var offline = Offline.ToList();
            var chosen = _ready ? _engine.DefaultVoice?.Name : null;
            return offline.Any(voice => voice.Name == chosen)
                ? chosen
                : offline.Where(voice => voice.Locale?.Language == "en").Select(voice => voice.Name).Order(StringComparer.Ordinal).FirstOrDefault();
        }
    }

    /// <summary>Its names are codes, so the voices are called by their language, and numbered where it has several.</summary>
    public IReadOnlyList<InstalledVoiceToken> Voices() =>
        Offline.GroupBy(voice => voice.Locale?.DisplayName ?? string.Empty)
            .OrderBy(language => language.Key, StringComparer.CurrentCulture)
            .SelectMany(language => language.OrderBy(voice => voice.Name, StringComparer.Ordinal).Select((voice, index) =>
                new InstalledVoiceToken(voice.Name!, language.Key, string.Empty)
                {
                    Label = language.Count() > 1 ? $"{language.Key}, voice {index + 1}" : language.Key
                }))
            .ToList();

    public void Speak(string text, string? voiceName)
    {
        if (!_ready) return;

        var offline = Offline.ToList();
        var chosen = offline.FirstOrDefault(voice => voice.Name == voiceName) ?? offline.FirstOrDefault(voice => voice.Name == DefaultVoice);
        if (chosen != null) _engine.SetVoice(chosen);

        _engine.Stop();
        foreach (var part in Parts(text)) _engine.Speak(part, QueueMode.Add, null, "read-aloud");
    }

    public void Stop()
    {
        if (_ready) _engine.Stop();
    }

    /// <summary>The engine refuses more than a few thousand characters at once, so a long passage goes a piece at a time.</summary>
    private static IEnumerable<string> Parts(string text)
    {
        var most = TextToSpeech.MaxSpeechInputLength - 1;
        while (text.Length > most)
        {
            var cut = text.LastIndexOfAny(new[] { '.', ';', '\n', ' ' }, most);
            if (cut <= 0) cut = most;
            yield return text[..cut];
            text = text[cut..];
        }

        yield return text;
    }
}
