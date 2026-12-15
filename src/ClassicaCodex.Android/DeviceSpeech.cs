using Android.Content;
using Android.Speech.Tts;
using ClassicaCodex.Mac.Platform;

namespace ClassicaCodex.Droid;

/// <summary>
/// Read Aloud through the voices on the device. The engine takes a moment to
/// start, so it is started with the app, well before anyone can ask for it.
/// Voices that need a connection are left out, because the window says this
/// works offline.
/// </summary>
internal sealed class DeviceSpeech : Java.Lang.Object, TextToSpeech.IOnInitListener, ISpeechEngine
{
    private readonly TextToSpeech _engine;
    private bool _ready;

    public DeviceSpeech(Context context) => _engine = new TextToSpeech(context, this);

    public void OnInit(OperationResult status) => _ready = status == OperationResult.Success;

    public bool IsSpeaking => _ready && _engine.IsSpeaking;

    private IEnumerable<Voice> Offline =>
        _ready ? (_engine.Voices ?? Array.Empty<Voice>()).Where(voice => !voice.IsNetworkConnectionRequired) : Array.Empty<Voice>();

    public IReadOnlyList<InstalledVoiceToken> Voices() =>
        Offline.Select(voice => new InstalledVoiceToken(voice.Name!, voice.Locale?.DisplayName ?? string.Empty, string.Empty))
            .OrderBy(voice => voice.CultureDisplayName, StringComparer.CurrentCulture)
            .ToList();

    public void Speak(string text, string? voiceName)
    {
        if (!_ready) return;

        if (Offline.FirstOrDefault(voice => voice.Name == voiceName) is { } chosen) _engine.SetVoice(chosen);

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
