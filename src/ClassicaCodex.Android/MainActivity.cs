using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Avalonia.Android;

namespace ClassicaCodex.Droid;

/// <summary>
/// The one screen. It says it handles a change of size, rotation or theme
/// itself, because Avalonia does: otherwise Android would rebuild it each time
/// the tablet is turned.
/// </summary>
[Activity(
    MainLauncher = true,
    Exported = true,
    LaunchMode = LaunchMode.SingleTask,
    Theme = "@style/ClassicaCodex",
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
        | ConfigChanges.ScreenLayout | ConfigChanges.UiMode | ConfigChanges.Density | ConfigChanges.FontScale
        | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
public sealed class MainActivity : AvaloniaMainActivity
{
    /// <summary>The activity on screen, for what only an activity can do.</summary>
    public static MainActivity? Current { get; private set; }

    /// <summary>False while the reader is in another app.</summary>
    public static bool OnScreen { get; private set; }

    /// <summary>
    /// Keeps the Back button from Avalonia, which takes it for Escape as well as
    /// for Back. Escape closed the page and then Back left the app, all in one
    /// press. A swipe from the edge sends no key and never had the trouble.
    /// </summary>
    public override bool DispatchKeyEvent(KeyEvent? e) =>
        e is { KeyCode: Keycode.Back }
            ? e.Dispatch(this, Window?.DecorView.KeyDispatcherState, this)
            : base.DispatchKeyEvent(e);

    /// <summary>
    /// Lets the page show through the two strips. Avalonia asks for it by
    /// calling them translucent, and Android lays a grey of its own over a strip
    /// that is.
    /// </summary>
    public void ClearBars()
    {
        if (Window is not { } window || OperatingSystem.IsAndroidVersionAtLeast(35)) return;

        window.ClearFlags(WindowManagerFlags.TranslucentStatus | WindowManagerFlags.TranslucentNavigation);
        window.AddFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);
        window.SetStatusBarColor(Android.Graphics.Color.Transparent);
        window.SetNavigationBarColor(Android.Graphics.Color.Transparent);
        if (OperatingSystem.IsAndroidVersionAtLeast(29)) window.NavigationBarContrastEnforced = false;
    }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        // The first page goes up in here, before OnStart.
        Current = this;
        base.OnCreate(savedInstanceState);
    }

    protected override void OnStart()
    {
        Current = this;
        base.OnStart();
        OnScreen = true;
        DeviceScreen.Apply();
        WorkService.ForgetEnded();
    }

    /// <summary>One shown before the reader said yes was not shown at all, so it is put up again.</summary>
    public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
    {
        base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        DeviceScreen.Apply();
    }

    protected override void OnStop()
    {
        OnScreen = false;
        MobileApp.LeavingScreen();
        base.OnStop();
    }

    protected override void OnDestroy()
    {
        if (ReferenceEquals(Current, this)) Current = null;
        base.OnDestroy();
    }
}
