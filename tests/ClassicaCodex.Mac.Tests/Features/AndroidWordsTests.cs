using ClassicaCodex.Mac.Features.Help;
using ClassicaCodex.Mac.Platform;
using Xunit;

namespace ClassicaCodex.Mac.Tests.Features;

/// <summary>
/// What the shared text says on an Android tablet or phone. It goes through
/// the iPad's wording first, so these look for an iPad's name and an iPad's
/// ways left behind.
/// </summary>
public class AndroidWordsTests
{
    private static string OnTablet(string mac) => SystemWords.ForAndroid(SystemWords.ForDevice(mac), phone: false);

    private static string OnPhone(string mac) => SystemWords.ForAndroid(SystemWords.ForDevice(mac), phone: true);

    private static string Help(string title) =>
        OnTablet(HelpOutline.Expand(HelpTopics.All.Single(topic => topic.Title == title).Body));

    [Theory]
    [InlineData("Transcriptions are on this computer; photographs are not.",
        "Transcriptions are on this tablet; photographs are not.", "Transcriptions are on this phone; photographs are not.")]
    [InlineData("Saved. The keys are in your login keychain, under “Classica Codex” in Keychain Access.",
        "Saved, and encrypted with a key that Android's Keystore holds.", "Saved, and encrypted with a key that Android's Keystore holds.")]
    [InlineData("Show in Finder", "Show in Files", "Show in Files")]
    [InlineData("More voices: System Settings → Accessibility → Spoken Content → System Voice → Manage Voices.",
        "More voices can be added in the tablet's Settings app, under Text-to-speech.",
        "More voices can be added in the phone's Settings app, under Text-to-speech.")]
    public void Android_is_told_what_is_true_of_it(string mac, string tablet, string phone)
    {
        Assert.Equal(tablet, OnTablet(mac));
        Assert.Equal(phone, OnPhone(mac));
    }

    /// <summary>These are written for a device where they stand, and skip the Mac's table.</summary>
    [Theory]
    [InlineData("there isn't one on this iPad yet.", "there isn't one on this phone yet.")]
    [InlineData("Not on iPad yet", "Not on Android yet")]
    [InlineData("it stays in the Files app, under On My iPad > Classica Codex.", "it stays in the Files app, under Classica Codex.")]
    [InlineData("Keep Classica Codex on screen until this finishes. iPadOS pauses an app that is switched away from.",
        "This carries on if you open another app or turn the screen off, and a notification shows while it does. Closing Classica Codex from the list of recent apps can stop it.")]
    public void Text_written_for_an_iPad_is_reworded(string device, string phone) =>
        Assert.Equal(phone, SystemWords.ForAndroid(device, phone: true));

    [Fact]
    public void The_Help_on_Android_leaves_nothing_of_Apples()
    {
        string[] apples = { "iPad", "iPhone", "iOS", "iCloud", "keychain", "Keychain", "Apple", "Finder", "macOS", "your Mac" };

        var left = HelpTopics.All
            .Where(topic => topic.Title != "Ptolemy's Harmony")
            .SelectMany(topic => OnTablet(HelpOutline.Expand(topic.Body)).Split('\n')
                .Where(line => apples.Any(word => line.Contains(word, StringComparison.Ordinal)))
                .Select(line => $"{topic.Title}: {line.Trim()}"))
            .ToList();

        Assert.Empty(left);
    }

    [Theory]
    [InlineData("Where your data lives", "It is left out of Android's backups")]
    [InlineData("Where your data lives", "copy this file to Google Drive or another place in the Files app")]
    [InlineData("Where your data lives", "Android's backups leave them out")]
    [InlineData("Where your data lives", "Encrypted with a key that Android's Keystore holds")]
    [InlineData("Where your data lives", "Uninstalling Classica Codex removes all of this")]
    [InlineData("Getting started", "A step carries on if you open another app")]
    public void The_Help_on_Android_says_how_Android_does_it(string topic, string said) =>
        Assert.Contains(said, Help(topic));

    [Fact]
    public void Nothing_is_reworded_on_a_Mac() =>
        Assert.Equal("on this iPad", SystemWords.ForThisDevice("on this iPad"));
}
