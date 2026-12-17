using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Media;
using ClassicaCodex.Data;
using ClassicaCodex.iOS;
using ClassicaCodex.Mac;
using ClassicaCodex.Mac.Features.Setup;
using ClassicaCodex.Mac.Platform;
using ClassicaCodex.Mac.Shell;
using ClassicaCodex.UI;

namespace ClassicaCodex.Droid;

/// <summary>
/// The Mac's App, started the way Android needs. It does what the iPad's
/// MobileApp does, through Android's own services, and gives the system's Back
/// the job the page bar's Back has.
/// </summary>
public sealed class MobileApp : App
{
    /// <summary>The width Android itself goes by to tell a tablet from a phone, whichever way up.</summary>
    private const int TabletWidth = 600;

    private static MainWindow? _main;

    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime single)
        {
            CrashLog.Install();

            var context = Android.App.Application.Context;
            SystemWords.OnPhone = context.Resources!.Configuration!.SmallestScreenWidthDp < TabletWidth;

            Directory.CreateDirectory(ClassicaCodex.Mac.Common.DeviceFiles.Exports);

            MacShell.OpenInstead = DeviceShell.Open;
            Keychain.StoreInstead = new DeviceKeystore(context);
            SetupRunner.StayAwake = DeviceScreen.StayAwake;
            SpeechService.EngineInstead = new DeviceSpeech(context);
            PrepareDownloadFolder();

            TouchGestures.Install();
            TouchTargets.Install(Styles);
            TouchWords.Install();
            TouchNames.Install();
            OpenMenus.Install();
            AiReports.Install(DeviceMail.Write);
            SettleMediumWeight();

            UseAndroidFonts();

            var host = new PageHost();
            host.AttachedToVisualTree += (_, _) =>
            {
                DrawBehindBars(host);
                ListenForBack(host);
            };
            single.MainView = host;

            await LaunchLibrary.OpenDeviceAsync(MacDataFolder.DeviceLibrary);

            _main = new MainWindow();
            _main.Show();
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Android may end the app without another word once it is off the screen.</summary>
    public static void LeavingScreen()
    {
        _main?.SavePreferences();
        DbConnectionFactory.CloseFile();
    }

    /// <summary>
    /// Asks for the whole screen, the strips behind the clock and the Home bar
    /// with it. Android 15 gives every app that and an earlier one only an app
    /// that asks, and colours the strips itself otherwise. It also starts the
    /// page below the top one, which Avalonia does not allow for when it tells
    /// a screen reader where things are. PageHost keeps the pages clear of both.
    /// </summary>
    private static void DrawBehindBars(PageHost host)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(35)) return;
        if (Avalonia.Controls.TopLevel.GetTopLevel(host)?.InsetsManager is not { } bars) return;

        bars.DisplayEdgeToEdgePreference = true;
        MainActivity.Current?.ClearBars();
    }

    /// <summary>
    /// The system's Back, by button or swipe, closes an open menu, or goes back
    /// a page. With neither it puts the app away as Home does. Left to itself,
    /// Android would end the screen and build it again on return, and the
    /// reader lost its place.
    /// </summary>
    private static void ListenForBack(PageHost host)
    {
        if (Avalonia.Controls.TopLevel.GetTopLevel(host) is not { } top) return;

        top.BackRequested -= OnBack;
        top.BackRequested += OnBack;
    }

    private static void OnBack(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (OpenMenus.CloseNewest() || PageHost.Current.GoBack() || _main?.LeaveLibraryPage() == true) return;

        MainActivity.Current?.MoveTaskToBack(true);
    }

    /// <summary>
    /// The reading faces by the names Android has for them. The theme lists
    /// several for each, best first, and a system without one is meant to pass
    /// on to the next. Android never does: it answers any name it does not know
    /// with its sans serif, so the first name a device lacked ended the search.
    /// </summary>
    private void UseAndroidFonts()
    {
        var serif = new FontFamily("serif");
        Resources["Cc.SourceFont"] = serif;
        Resources["Cc.TranslationFont"] = serif;
        Resources["Cc.DisplayFont"] = serif;
        Resources["Cc.MonoFont"] = new FontFamily("monospace");
    }

    /// <summary>See the iPad's MobileApp: the face is decided before any text is drawn.</summary>
    private static void SettleMediumWeight() =>
        FontManager.Current.TryGetGlyphTypeface(new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Medium), out _);

    private static void PrepareDownloadFolder()
    {
        try
        {
            MacDataFolder.AdoptProposalIfUnchosen();
            Directory.CreateDirectory(DataFolderSettings.Root);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CrashLog.Write(ex, "preparing the download folder");
        }
    }
}
