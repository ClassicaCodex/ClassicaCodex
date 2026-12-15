using Android.Views;
using Avalonia.Threading;

namespace ClassicaCodex.Droid;

/// <summary>
/// Keeps the screen on while something long is running, as on an iPad. Asked
/// again when the screen comes back, because the request belongs to the window
/// and not to the app.
/// </summary>
internal static class DeviceScreen
{
    private static int _holds;

    public static IDisposable StayAwake()
    {
        Change(+1);
        return new Hold();
    }

    /// <summary>On the UI thread only.</summary>
    public static void Apply()
    {
        if (MainActivity.Current?.Window is not { } window) return;

        if (_holds > 0) window.AddFlags(WindowManagerFlags.KeepScreenOn);
        else window.ClearFlags(WindowManagerFlags.KeepScreenOn);
    }

    private static void Change(int by) => Dispatcher.UIThread.Post(() =>
    {
        _holds += by;
        Apply();
    });

    private sealed class Hold : IDisposable
    {
        public void Dispose() => Change(-1);
    }
}
