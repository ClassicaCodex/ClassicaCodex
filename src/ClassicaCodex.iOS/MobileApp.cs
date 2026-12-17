using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using ClassicaCodex.Data;
using ClassicaCodex.Mac;
using ClassicaCodex.Mac.Features.Setup;
using ClassicaCodex.Mac.Platform;
using ClassicaCodex.Mac.Shell;
using ClassicaCodex.UI;
using Foundation;
using UIKit;

namespace ClassicaCodex.iOS;

/// <summary>
/// The Mac's App, started the way iOS needs. The library is a copy of a
/// desktop library placed in the app's Documents folder, which the Files app
/// can see. The main window's no-library page shows if it is not there.
/// </summary>
public sealed class MobileApp : App
{
    /// <summary>Held so the observer lives as long as the app.</summary>
    private static NSObject? _backgroundObserver;

    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime single)
        {
            CrashLog.Install();
            SystemWords.OnPhone = UIDevice.CurrentDevice.UserInterfaceIdiom == UIUserInterfaceIdiom.Phone;

            // Here rather than at the first export: the Files app shows a folder
            // made a moment before the jump to it as empty.
            Directory.CreateDirectory(ClassicaCodex.Mac.Common.DeviceFiles.Exports);

            MacShell.OpenInstead = DeviceShell.Open;
            Keychain.StoreInstead = new DeviceKeychain();
            SetupRunner.StayAwake = DeviceScreen.StayAwake;
            SpeechService.EngineInstead = new DeviceSpeech();
            PrepareDownloadFolder();

            TouchGestures.Install();
            TouchTargets.Install(Styles);
            TouchWords.Install();
            TouchNames.Install();
            SettleMediumWeight();

            var host = new PageHost();
            host.AttachedToVisualTree += (_, _) => WindowButtons.Follow(host);
            single.MainView = host;

            // A library that won't open is reported once the page is up, with
            // a way past it. See MainWindow.RecoverDeviceLibraryAsync.
            await LaunchLibrary.OpenDeviceAsync(MacDataFolder.DeviceLibrary);
            KeepLibraryOutOfBackups();

            var main = new MainWindow();
            main.Show();

            // The page never closes, so its settings are written here, as the
            // app leaves the screen: iOS may end it without another word.
            _backgroundObserver = UIApplication.Notifications.ObserveDidEnterBackground((_, _) =>
            {
                main.SavePreferences();
                DbConnectionFactory.CloseFile();
                KeepLibraryOutOfBackups();
            });
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// The face the app's medium-weight labels are drawn in - the library's
    /// author names, Library and Tools, the tool list - decided before any
    /// text is drawn. The device's default face has no medium weight, and the
    /// text engine keeps whatever stood in for it the first time it was
    /// asked: the bold face if a medium label was the first text on screen,
    /// as on an iPad with the sidebar showing; the regular face if ordinary
    /// text came first, as on an iPhone, whose library starts hidden. Asked
    /// here, first, it is the bold face everywhere, as the iPad has always
    /// shown it.
    /// </summary>
    private static void SettleMediumWeight() =>
        FontManager.Current.TryGetGlyphTypeface(new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Medium), out _);

    /// <summary>
    /// Settles the folder before anything reads it, and keeps it out of iCloud
    /// backups, which would otherwise take everything in Documents. What is in
    /// it can be fetched again.
    ///
    /// The flag goes on the folder because that covers what is put in it
    /// later, and on every launch because it goes if the folder does.
    /// </summary>
    private static void PrepareDownloadFolder()
    {
        try
        {
            MacDataFolder.AdoptProposalIfUnchosen();
            Directory.CreateDirectory(DataFolderSettings.Root);

            using var folder = NSUrl.FromFilename(DataFolderSettings.Root);
            if (!folder.SetResource(NSUrl.IsExcludedFromBackupKey, NSNumber.FromBoolean(true), out var error))
                CrashLog.Write(new IOException(error?.LocalizedDescription), "keeping the downloads out of backups");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CrashLog.Write(ex, "preparing the download folder");
        }
    }

    /// <summary>
    /// Keeps the library, and the two files SQLite keeps beside it, out of
    /// iCloud and computer backups. A full library is gigabytes, nearly all of
    /// it texts Setup can download again, and Apple's storage rules keep such
    /// files out of backups. The reader's bookmarks, tags and projects are in
    /// it too, so a restored backup won't bring them: Help says so, and how to
    /// keep a copy.
    ///
    /// The flag belongs to the file, not to Documents, so it is set at launch
    /// and again as the app leaves the screen. A library made since then has
    /// no flag yet, and SQLite makes its -wal file anew each time it opens one.
    /// A library set aside keeps its flag, since that is only a rename.
    /// </summary>
    private static void KeepLibraryOutOfBackups()
    {
        var library = MacDataFolder.DeviceLibrary;
        foreach (var path in new[] { library, library + "-wal", library + "-shm" })
        {
            if (!File.Exists(path)) continue;

            using var url = NSUrl.FromFilename(path);
            if (!url.SetResource(NSUrl.IsExcludedFromBackupKey, NSNumber.FromBoolean(true), out var error))
                CrashLog.Write(new IOException(error?.LocalizedDescription), "keeping the library out of backups");
        }
    }
}
