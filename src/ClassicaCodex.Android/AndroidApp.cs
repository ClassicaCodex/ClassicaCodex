using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using ClassicaCodex.Mac;
using ClassicaCodex.Mac.Platform;

[assembly: UsesPermission(Android.Manifest.Permission.Internet)]

namespace ClassicaCodex.Droid;

/// <summary>
/// The process. Android starts it before any screen, and it outlives the one
/// the reader sees.
///
/// Left out of Android's backups: those hold 25 MB for an app, and a library
/// is gigabytes, nearly all of it texts Setup can download again.
/// </summary>
[Application(Label = "Classica Codex", Icon = "@mipmap/icon", AllowBackup = false)]
public sealed class AndroidApp : AvaloniaAndroidApplication<MobileApp>
{
    public AndroidApp(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
    {
    }

    public override void OnCreate()
    {
        Directory.CreateDirectory(DeviceFolders.Documents(this));
        CrashLog.WatchBackgroundWork();
        BundledFiles.PutBesideTheApp(this);
        base.OnCreate();
    }

    // Junicode for the medieval texts, as on the Mac. See BundledFonts.
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) =>
        base.CustomizeAppBuilder(builder).With(BundledFonts.Options());
}
