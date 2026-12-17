namespace ClassicaCodex.Mac.Platform;

/// <summary>
/// The iPad's wording on an Android tablet or phone. The app is laid out the
/// same on both and keeps its files in the same folders, which the Files app
/// shows on both, so most of what is said of an iPad needs only another name.
/// What is here is the rest: backups, where keys are kept, where voices come
/// from, and what happens to an app the reader leaves.
/// </summary>
internal static partial class SystemWords
{
    /// <summary>Settable so that the tests can ask what Android would be told.</summary>
    internal static bool OnAndroid { get; set; } = OperatingSystem.IsAndroid();

    internal static string ForAndroid(string text, bool phone)
    {
        foreach (var (device, android) in AndroidPhrases) text = text.Replace(device, android, StringComparison.Ordinal);

        var name = phone ? "phone" : "tablet";
        return text
            .Replace("iPadOS", "Android", StringComparison.Ordinal)
            .Replace("an iPad", "a " + name, StringComparison.Ordinal)
            .Replace("iPad", name, StringComparison.Ordinal);
    }

    /// <summary>Said of an iPad, and not true of an Android device with only the name changed.</summary>
    private static readonly (string Device, string Android)[] AndroidPhrases =
    {
        // Backups. The whole app is left out of Android's, which hold 25 MB for an app.
        ("It is left out of iCloud and computer backups, because nearly all of it is texts that Setup can download again. So a backup restored to a new iPad won't bring your tags, bookmarks and projects. To keep them, copy this file to iCloud Drive or another place in the Files app. On the new iPad, copy it back here before you open Setup, then close Classica Codex and open it again.",
            "It is left out of Android's backups, because nearly all of it is texts that Setup can download again. So setting up a new device from a backup won't bring your tags, bookmarks and projects. To keep them, copy this file to Google Drive or another place in the Files app. On the new device, copy it back here before you open Setup, then close Classica Codex and open it again."),
        ("They are included when you back up this iPad.",
            "Android's backups leave them out, so copy anything you want to keep to another place."),

        // Keys.
        ("Kept in this iPad's keychain rather than in a file. They stay on this iPad: a backup restored to another one does not bring them.",
            "Encrypted with a key that Android's Keystore holds and never gives out, so they can't be read on another device. A backup does not bring them."),
        ("Deleting Classica Codex removes the files above from the iPad. iPadOS can keep a keychain item after its app is deleted, so to remove the key as well, press Remove Key in the AI tab of Settings first.",
            "Uninstalling Classica Codex removes all of this, your keys included, so copy out anything you want to keep first."),
        ("Keys are kept in this iPad's keychain, where iPadOS keeps passwords, rather than in a file. They stay on this iPad: a backup restored to another one does not bring them.",
            "Keys are encrypted with one that Android's Keystore holds and never gives out, so they can't be read on another device. A backup does not bring them."),
        ("Saved. The keys are in this iPad's keychain.", "Saved, and encrypted with a key that Android's Keystore holds."),
        ("The keychain refused to store a key. Try again.", "Android's Keystore refused to encrypt a key. Try again."),

        // Voices.
        ("The voices are the iPad's own. More can be added in its Settings app, under Accessibility, and they will appear here.",
            "The voices are the iPad's own, and only those that work offline. More can be added in its Settings app, under Text-to-speech, and they will appear here."),
        ("More voices can be added in the iPad's Settings app, under Accessibility.",
            "More voices can be added in the iPad's Settings app, under Text-to-speech."),

        // Leaving the app. iPadOS suspends it at once. On Android a step goes on, through WorkService.
        ("Keep Classica Codex on screen until this finishes. iPadOS pauses an app that is switched away from.",
            "This carries on if you open another app or turn the screen off, and a notification shows while it does. Closing Classica Codex from the list of recent apps can stop it."),
        ("Keep Classica Codex on screen while a step runs: iPadOS pauses an app that is switched away from, and the step would then have to start again.",
            "A step carries on if you open another app or turn the screen off, and a notification shows while it does. Closing Classica Codex from the list of recent apps can stop it, and the step would then have to start again."),

        ("under On My iPad > Classica Codex", "under Classica Codex"),
        ("ot on iPad yet", "ot on Android yet"),
    };
}
