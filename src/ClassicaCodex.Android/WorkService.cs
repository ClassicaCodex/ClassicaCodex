using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using ClassicaCodex.Mac;
using ClassicaCodex.Mac.Platform;

[assembly: UsesPermission(Android.Manifest.Permission.ForegroundService)]
[assembly: UsesPermission(Android.Manifest.Permission.ForegroundServiceDataSync)]
[assembly: UsesPermission(Android.Manifest.Permission.PostNotifications)]
[assembly: UsesPermission(Android.Manifest.Permission.WakeLock)]

namespace ClassicaCodex.Droid;

/// <summary>
/// Tells Android that a setup step is running, so that it goes on when the
/// reader opens another app or turns the screen off. Without it Android is free
/// to end an app nobody is looking at, and the step had to start again.
///
/// It does none of the work. Android leaves an app alone while one of these is
/// up, and asks in return for a notification that says what it is doing. It
/// also keeps the processor from sleeping with the screen.
///
/// Android 15 allows six hours of it from when the app was last on screen. The
/// step is not stopped then, but Android may stop the app.
/// </summary>
[Service(Exported = false, ForegroundServiceType = ForegroundService.TypeDataSync)]
public sealed class WorkService : Service
{
    private const string Channel = "work";
    private const int Working = 1;
    private const int Ended = 2;

    private static WorkService? _running;
    private static string? _what;

    private PowerManager.WakeLock? _processor;

    /// <summary>On the UI thread only, as is everything here. Null when nothing is being done any more.</summary>
    public static void Show(string? what)
    {
        _what = what;

        if (_running != null)
        {
            if (what == null) _running.End();
            else Notices.Notify(Working, Notice(what, "This carries on while you use other apps.", working: true));
        }
        else if (what != null)
        {
            try
            {
                var context = Application.Context;
                context.StartService(new Intent(context, typeof(WorkService)));
            }
            // Android 12 refuses one asked for while the app is off the screen.
            catch (Java.Lang.IllegalStateException ex)
            {
                CrashLog.Write(ex, "keeping setup running in the background");
            }
        }
    }

    /// <summary>
    /// Left for a reader who is in another app when the work stops. It cannot
    /// say how it went: a step that failed lets go in the same way.
    /// </summary>
    public static void SayEnded(string what) =>
        Notices.Notify(Ended, Notice(what, "This is no longer running. Tap to see how it went.", working: false));

    public static void ForgetEnded() => Notices.Cancel(Ended);

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, [GeneratedEnum] StartCommandFlags flags, int startId)
    {
        // A short step can be over before Android gets round to this.
        if (_what is not { } what)
        {
            StopSelf();
            return StartCommandResult.NotSticky;
        }

        try
        {
            var notice = Notice(what, "This carries on while you use other apps.", working: true);
            if (OperatingSystem.IsAndroidVersionAtLeast(29)) StartForeground(Working, notice, ForegroundService.TypeDataSync);
            else StartForeground(Working, notice);
        }
        catch (Java.Lang.IllegalStateException ex)
        {
            CrashLog.Write(ex, "keeping setup running in the background");
            StopSelf();
            return StartCommandResult.NotSticky;
        }

        _running = this;
        if (_processor == null)
        {
            _processor = ((PowerManager)GetSystemService(PowerService)!).NewWakeLock(WakeLockFlags.Partial, "ClassicaCodex:work");
            _processor!.Acquire();
        }

        // Nothing to pick up again if the app does end: the step went with it.
        return StartCommandResult.NotSticky;
    }

    /// <summary>Android ends the app with an error if this does not stop.</summary>
    public override void OnTimeout(int startId, [GeneratedEnum] ForegroundService fgsType) => End();

    public override void OnDestroy()
    {
        LetGo();
        base.OnDestroy();
    }

    private void End()
    {
        LetGo();
        StopForeground(StopForegroundFlags.Remove);
        StopSelf();
    }

    private void LetGo()
    {
        if (ReferenceEquals(_running, this)) _running = null;
        if (_processor is { IsHeld: true }) _processor.Release();
        _processor = null;
    }

    private static NotificationManager Notices =>
        (NotificationManager)Application.Context.GetSystemService(NotificationService)!;

    private static Notification Notice(string what, string more, bool working)
    {
        var context = Application.Context;

        // Low is without a sound. Making one that is there already changes nothing.
        Notices.CreateNotificationChannel(new NotificationChannel(Channel, "Setup", NotificationImportance.Low)
        {
            Description = "Shown while collections are being installed, and when that ends."
        });

        // What the icon on the Home screen sends, so it returns to the page that was open.
        var open = PendingIntent.GetActivity(
            context, 0, context.PackageManager!.GetLaunchIntentForPackage(context.PackageName!), PendingIntentFlags.Immutable);

        var notice = new Notification.Builder(context, Channel)
            .SetSmallIcon(Resource.Drawable.ic_working)!
            .SetContentTitle(what)!
            .SetContentText(more)!
            .SetContentIntent(open)!
            .SetOngoing(working)!
            .SetAutoCancel(!working)!
            .SetOnlyAlertOnce(true)!;
        if (working) notice.SetProgress(0, 0, true);
        return notice.Build()!;
    }
}
