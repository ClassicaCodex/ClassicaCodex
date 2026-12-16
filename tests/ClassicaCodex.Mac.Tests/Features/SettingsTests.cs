using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.VisualTree;
using ClassicaCodex.Data;
using ClassicaCodex.Mac.Features.Settings;
using ClassicaCodex.Mac.Features.Setup;
using ClassicaCodex.Mac.Platform;
using ClassicaCodex.Mac.Shell;
using ClassicaCodex.UI;
using Xunit;
using TranslationSettings = ClassicaCodex.Mac.Platform.TranslationSettings;

namespace ClassicaCodex.Mac.Tests.Features;

public class SettingsTests
{
    /// <summary>
    /// The real Settings window, pressing Save, with the reader's own keys out
    /// of reach. It checks which store answers before it asks for a key, and
    /// never hands a key it did not make up to an assertion that would print it:
    /// on a machine where this fails, the key it found could be a real one.
    /// </summary>
    [AvaloniaFact]
    public async Task A_test_run_starts_with_no_API_key_and_one_it_saves_stays_in_it()
    {
        // Windows keeps the keys in a file, in the folder TestApp moved.
        if (OperatingSystem.IsWindows())
            Assert.StartsWith(Path.Combine(Path.GetTempPath(), "classicacodex-mac-tests"), PreferencesFolder.Root, StringComparison.Ordinal);
        else
            Assert.True(ReferenceEquals(TestApp.Secrets, Keychain.StoreInstead), "The tests are using the system's own keychain.");

        Assert.True(TranslationSettings.AnthropicApiKey is null, "There was an Anthropic key before one was saved.");
        Assert.True(TranslationSettings.GeminiApiKey is null, "There was a Gemini key before one was saved.");

        Screens.ForgetLibrary();
        var main = new MainWindow { Width = 1200, Height = 800 };
        main.Show();
        var settings = new SettingsWindow(main, SettingsWindow.Ai);
        settings.Show(main);
        await Screens.Settle(3);

        try
        {
            var boxes = settings.GetVisualDescendants().OfType<TextBox>().Where(box => box.PasswordChar != default).ToList();
            Assert.Equal(2, boxes.Count);
            boxes[0].Text = "made-up Anthropic key";
            boxes[1].Text = "made-up Gemini key";

            settings.GetVisualDescendants().OfType<Button>().Single(button => button.Content as string == "Save")
                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Screens.Settle(1);

            // Read again from where they were kept, and not from memory of the save.
            typeof(TranslationSettings)
                .GetField("_cached", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                .SetValue(null, null);

            Assert.Equal("made-up Anthropic key", TranslationSettings.AnthropicApiKey);
            Assert.Equal("made-up Gemini key", TranslationSettings.GeminiApiKey);
        }
        finally
        {
            TranslationSettings.Save(null, null, alwaysConfirm: true);
            settings.Close();
            main.Close();
        }

        Assert.True(TranslationSettings.GeminiApiKey is null, "The made-up key was left behind.");
    }

    /// <summary>
    /// The table only matches a sentence word for word, so this reads what the
    /// pane really shows. Here that is the Mac text, which is what an iPad rewords.
    /// </summary>
    [AvaloniaFact]
    public async Task The_AI_pane_on_an_iPad_gives_Googles_terms_and_no_other_company()
    {
        var main = new MainWindow { Width = 1200, Height = 800 };
        main.Show();
        await Screens.Settle();

        MacDataFolder.OnDevice = true;
        var settings = new SettingsWindow(main, SettingsWindow.Ai);
        settings.Show(main);
        await Screens.Settle(3);

        var shown = settings.GetVisualDescendants().OfType<TextBlock>().Select(text => text.Text)
            .Concat(settings.GetVisualDescendants().OfType<Button>().Select(button => button.Content as string))
            .OfType<string>()
            .Select(SystemWords.ForDevice)
            .ToList();

        settings.Close();
        MacDataFolder.OnDevice = false;
        main.Close();

        Assert.DoesNotContain(shown, line => line.Contains("genuinely free", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(shown, line => line.Contains("no card required", StringComparison.Ordinal));
        Assert.Contains("Get an API key →", shown);
        Assert.Contains(shown, line => line.Contains("18 or older", StringComparison.Ordinal));
        Assert.DoesNotContain(shown, line => line.Contains("Anthropic", StringComparison.Ordinal));
        Assert.DoesNotContain(shown, line => line.Contains("either", StringComparison.Ordinal));
    }

    [AvaloniaFact]
    public async Task Every_pane_opens_and_a_reading_choice_reaches_the_shared_preference()
    {
        if (Screens.SampleLibrary is { } library)
        {
            DbConnectionFactory.Configure(library, remember: false);
            await SchemaInitializer.EnsureSchemaAsync();
        }

        var main = new MainWindow { Width = 1200, Height = 800 };
        main.Show();
        await Screens.Settle();

        var settings = new SettingsWindow(main);
        settings.Show(main);

        foreach (var pane in new[] { SettingsWindow.General, SettingsWindow.Reading, SettingsWindow.Ai, SettingsWindow.Voice, SettingsWindow.Library })
        {
            settings.ShowPane(pane);
            await Screens.Settle(3);
            Screens.Save(settings, $"settings-{pane}");
        }

        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        settings.ShowPane(SettingsWindow.Ai);
        await Screens.Settle(3);
        Screens.Save(settings, "settings-ai-dark");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;

        // The window writes the same file the Windows app reads.
        var before = PaneSyncSettings.Enabled;
        main.SetPanesLinkedFromSettings(!before);
        Assert.Equal(!before, PaneSyncSettings.Enabled);
        main.SetPanesLinkedFromSettings(before);

        settings.Close();
        main.Close();
    }
}
