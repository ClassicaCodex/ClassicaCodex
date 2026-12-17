using Android.Content.PM;
using Android.Views;
using Avalonia.Threading;

namespace ClassicaCodex.Droid;

/// <summary>
/// What is running that must not be cut short. While anything is, the screen
/// stays on, as on an iPad, and <see cref="WorkService"/> keeps the app going
/// when the reader leaves it. The screen is asked again when it comes back,
/// because that request belongs to the window and not to the app.
/// </summary>
internal static class DeviceScreen
{
    // One step can be part of another, and the last begun is the one to name.
    private static readonly List<Hold> Holds = new();
    private static bool _askedForNotices;

    public static IDisposable StayAwake(string what)
    {
        var hold = new Hold(what);
        Dispatcher.UIThread.Post(() =>
        {
            Holds.Add(hold);
            AskForNotices();
            Apply();
        });
        return hold;
    }

    /// <summary>On the UI thread only.</summary>
    public static void Apply()
    {
        WorkService.Show(Holds.Count > 0 ? Holds[^1].What : null);

        if (MainActivity.Current?.Window is not { } window) return;

        if (Holds.Count > 0) window.AddFlags(WindowManagerFlags.KeepScreenOn);
        else window.ClearFlags(WindowManagerFlags.KeepScreenOn);
    }

    /// <summary>
    /// Android 13 asks the reader before an app may show a notification. The
    /// work goes on in the same way if the answer is no, only unannounced.
    /// </summary>
    private static void AskForNotices()
    {
        if (_askedForNotices || !OperatingSystem.IsAndroidVersionAtLeast(33)) return;
        if (MainActivity.Current is not { } screen) return;

        _askedForNotices = true;
        if (screen.CheckSelfPermission(Android.Manifest.Permission.PostNotifications) != Permission.Granted)
            screen.RequestPermissions(new[] { Android.Manifest.Permission.PostNotifications }, 1);
    }

    private static void Release(Hold hold) => Dispatcher.UIThread.Post(() =>
    {
        if (!Holds.Remove(hold)) return;

        Apply();
        if (Holds.Count == 0 && !MainActivity.OnScreen) WorkService.SayEnded(hold.What);
    });

    private sealed class Hold : IDisposable
    {
        public Hold(string what) => What = what;

        public string What { get; }

        public void Dispose() => Release(this);
    }
}
