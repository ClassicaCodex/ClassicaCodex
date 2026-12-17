using System.Diagnostics;
using System.Text.RegularExpressions;
using ClassicaCodex.UI;

namespace ClassicaCodex.Mac.Platform;

/// <summary>
/// Read Aloud, through the voices macOS already has.
///
/// Windows hands a passage to SAPI; the Mac equivalent is the system speech
/// engine behind the <c>say</c> command, which every Mac has and which uses
/// whatever voices are installed in System Settings → Accessibility → Spoken
/// Content. The same caveat applies as on Windows, and the window says so:
/// there is no ancient Greek or Latin voice, so Greek is transliterated into
/// Latin letters first (with the same transliterator Windows uses) and Latin
/// is read as it stands, in a modern accent.
///
/// The text goes to <c>say</c> on standard input rather than as an argument,
/// so a long passage is not limited by the command line and nothing in it
/// can be read as an option.
///
/// Linux has no engine every desktop can be relied on for, and espeak-ng is
/// the one every distribution packages, so it stands in for <c>say</c> where
/// it is installed, with the same caveats. Without it Read Aloud is not offered.
///
/// Windows goes to SAPI instead, in-process: see <see cref="WindowsVoices"/>.
/// </summary>
public static class SpeechService
{
    private static Process? _current;
    private static IReadOnlyList<InstalledVoiceToken>? _voices;

    private const string Say = "/usr/bin/say";

    /// <summary>
    /// What to use in place of a process, which iOS does not allow. The iPad
    /// app sets it as it starts, because this file is also compiled for the
    /// Mac and cannot name the iOS SDK.
    /// </summary>
    internal static ISpeechEngine? EngineInstead { get; set; }

    private static readonly Lazy<string?> Espeak = new(() => OperatingSystem.IsLinux() ? SystemTools.Find("espeak-ng", "espeak") : null);

    public static bool IsAvailable =>
        EngineInstead != null ? true
        : OperatingSystem.IsWindows() ? WindowsVoices.IsAvailable
        : OperatingSystem.IsMacOS() ? File.Exists(Say)
        : Espeak.Value != null;

    public static bool IsSpeaking => EngineInstead is { } engine ? engine.IsSpeaking
        : OperatingSystem.IsWindows() ? WindowsVoices.IsSpeaking : _current is { HasExited: false };

    /// <summary>
    /// The installed voices, as <c>say -v ?</c> lists them: a name, a locale,
    /// and a sample sentence after a '#'. espeak-ng's list is laid out
    /// differently; see <see cref="ParseEspeakVoices"/>.
    /// </summary>
    public static IReadOnlyList<InstalledVoiceToken> GetInstalledVoices()
    {
        if (_voices != null) return _voices;
        if (!IsAvailable) return _voices = Array.Empty<InstalledVoiceToken>();
        if (EngineInstead is { } engine)
        {
            // None means it is still starting, and not that there are none.
            var found = engine.Voices();
            if (found.Count > 0) _voices = found;
            return found;
        }

        if (OperatingSystem.IsWindows()) return _voices = WindowsVoices.Installed();

        try
        {
            var linux = Espeak.Value;
            var start = new ProcessStartInfo(linux ?? Say, linux != null ? "--voices" : "-v ?")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false
            };

            using var process = Process.Start(start);
            if (process == null) return _voices = Array.Empty<InstalledVoiceToken>();

            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(5000);
            return _voices = linux != null ? ParseEspeakVoices(output) : ParseVoices(output);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return _voices = Array.Empty<InstalledVoiceToken>();
        }
    }

    /// <summary>For tests: the list is kept for the run, and one test's is not the next one's.</summary>
    internal static void ForgetVoices() => _voices = null;

    /// <summary>
    /// The voice to offer before the reader has chosen: the system's own where
    /// it has one to name. The first in the list is no guide on a device, where
    /// they are in order of language and the first is Albanian or Arabic.
    /// </summary>
    public static InstalledVoiceToken? DefaultVoice(IReadOnlyList<InstalledVoiceToken> voices) =>
        voices.FirstOrDefault(voice => voice.Name == EngineInstead?.DefaultVoice) ?? voices.FirstOrDefault();

    private static readonly Regex VoiceLine = new(@"^(?<name>.+?)\s+(?<locale>[a-z]{2,3}[_-][A-Za-z0-9]+)\s+#", RegexOptions.Compiled);

    internal static IReadOnlyList<InstalledVoiceToken> ParseVoices(string output)
    {
        var voices = new List<InstalledVoiceToken>();

        foreach (var line in output.Split('\n'))
        {
            var match = VoiceLine.Match(line);
            if (!match.Success) continue;

            var locale = match.Groups["locale"].Value.Replace('_', '-');
            string display;
            try { display = System.Globalization.CultureInfo.GetCultureInfo(locale).DisplayName; }
            catch (System.Globalization.CultureNotFoundException) { display = locale; }

            voices.Add(new InstalledVoiceToken(match.Groups["name"].Value.Trim(), display, string.Empty));
        }

        return voices;
    }

    private static readonly Regex EspeakLine = new(@"^\s*\d+\s+(?<language>\S+)\s+\S+\s+(?<name>\S+)\s+\S+", RegexOptions.Compiled);

    /// <summary>
    /// espeak-ng --voices: a heading, then a priority, a language, age and
    /// gender, a name and a file on each line. The language is what -v takes.
    /// </summary>
    internal static IReadOnlyList<InstalledVoiceToken> ParseEspeakVoices(string output)
    {
        var voices = new List<InstalledVoiceToken>();

        foreach (var line in output.Split('\n'))
        {
            var match = EspeakLine.Match(line);
            if (!match.Success) continue;

            var display = match.Groups["name"].Value.Replace('_', ' ');
            voices.Add(new InstalledVoiceToken(match.Groups["language"].Value, display, string.Empty));
        }

        return voices;
    }

    public static void SetVoice(string voiceName)
    {
        SpeechSettings.SetPreferredVoice(voiceName);
        if (OperatingSystem.IsWindows()) WindowsVoices.Use(voiceName);
    }

    public static void Speak(string text, string? language)
    {
        if (!IsAvailable || string.IsNullOrWhiteSpace(text)) return;

        Stop();

        var toSpeak = string.Equals(language, "grc", StringComparison.OrdinalIgnoreCase)
            ? GreekPhoneticTransliterator.ToPhoneticLatin(text)
            : text;

        if (EngineInstead is { } engine)
        {
            engine.Speak(toSpeak, SpeechSettings.PreferredVoiceName);
            return;
        }

        if (OperatingSystem.IsWindows())
        {
            WindowsVoices.Speak(toSpeak);
            return;
        }

        var linux = Espeak.Value;
        var start = new ProcessStartInfo(linux ?? Say)
        {
            RedirectStandardInput = true,
            UseShellExecute = false
        };

        if (linux != null)
        {
            start.ArgumentList.Add("--stdin");
            start.ArgumentList.Add("-b");
            start.ArgumentList.Add("1");
        }

        var voice = SpeechSettings.PreferredVoiceName;
        if (!string.IsNullOrWhiteSpace(voice) && GetInstalledVoices().Any(v => v.Name == voice))
        {
            start.ArgumentList.Add("-v");
            start.ArgumentList.Add(voice);
        }

        try
        {
            _current = Process.Start(start);
            if (_current == null) return;

            _current.StandardInput.Write(toSpeak);
            _current.StandardInput.Close();
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            _current = null;
        }
    }

    public static void Stop()
    {
        if (EngineInstead is { } engine)
        {
            engine.Stop();
            return;
        }

        if (OperatingSystem.IsWindows())
        {
            WindowsVoices.Stop();
            return;
        }

        try
        {
            if (_current is { HasExited: false }) _current.Kill();
        }
        catch (InvalidOperationException)
        {
            // Finished on its own between the check and the kill.
        }

        _current = null;
    }
}

public record InstalledVoiceToken(string Name, string CultureDisplayName, string Gender)
{
    /// <summary>
    /// What to call it in a list. The name is first, unless the system has
    /// given a better one: Android's are codes, such as en-us-x-iol-local.
    /// </summary>
    public string Label { get; init; } =
        string.IsNullOrEmpty(Gender) ? $"{Name} ({CultureDisplayName})" : $"{Name} ({CultureDisplayName}, {Gender})";

    /// <summary>For a screen reader, which is told this of the one chosen.</summary>
    public override string ToString() => Label;
}

/// <summary>A system's own speech, for one that has no command to start.</summary>
internal interface ISpeechEngine
{
    bool IsSpeaking { get; }

    /// <summary>The name of the voice the system would use itself, if it says.</summary>
    string? DefaultVoice { get; }

    IReadOnlyList<InstalledVoiceToken> Voices();

    void Speak(string text, string? voiceName);

    void Stop();
}
