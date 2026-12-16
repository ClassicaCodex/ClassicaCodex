using System.Runtime.Versioning;
using Avalonia.iOS;
using UIKit;

namespace ClassicaCodex.iOS;

/// <summary>
/// Tells the pages where the system's red, yellow and green buttons are. Since
/// iPadOS 26 an app in a window of its own has them drawn over its top left
/// corner, inside the safe area and on top of whatever the app has there.
/// Earlier systems have no such buttons and need none of this.
/// </summary>
internal static class WindowButtons
{
    public static void Follow(PageHost host)
    {
        if (!OperatingSystem.IsIOSVersionAtLeast(26)) return;

        var handle = Avalonia.Controls.TopLevel.GetTopLevel(host)?.TryGetPlatformHandle();
        if (handle is UIViewControlHandle { View: { } page }) _ = new CornerWatch(page, host);
    }

    /// <summary>
    /// An empty view with its top left corner where the buttons end. UIKit moves
    /// it as they come, go or change size, and that is the news that they have:
    /// the safe area does not change with them.
    /// </summary>
    [SupportedOSPlatform("ios26.0")]
    private sealed class CornerWatch : UIView
    {
        private readonly PageHost _host;
        private readonly UIViewLayoutRegion _beside = UIViewLayoutRegion.CreateSafeAreaLayoutRegion(UIViewLayoutRegionAdaptivityAxis.Horizontal);
        private readonly UIViewLayoutRegion _below = UIViewLayoutRegion.CreateSafeAreaLayoutRegion(UIViewLayoutRegionAdaptivityAxis.Vertical);

        public CornerWatch(UIView page, PageHost host)
        {
            _host = host;
            UserInteractionEnabled = false;
            TranslatesAutoresizingMaskIntoConstraints = false;

            page.AddSubview(this);
            NSLayoutConstraint.ActivateConstraints(new[]
            {
                LeftAnchor.ConstraintEqualTo(page.GetLayoutGuide(_beside).LeftAnchor),
                TopAnchor.ConstraintEqualTo(page.GetLayoutGuide(_below).TopAnchor),
                RightAnchor.ConstraintEqualTo(page.RightAnchor),
                BottomAnchor.ConstraintEqualTo(page.BottomAnchor)
            });
        }

        public override void LayoutSubviews()
        {
            base.LayoutSubviews();

            if (Superview is not { Window: { } window } page) return;

            var safe = page.SafeAreaInsets;
            var across = page.GetEdgeInsets(_beside).Left - safe.Left;
            var down = page.GetEdgeInsets(_below).Top - safe.Top;

            // Down rather than across says whether they are there: in full
            // screen UIKit still asks for 9 points at the sides, for the
            // screen's round corners, but for nothing at the top.
            var asked = down > 0;

            // A window made full screen by its green button keeps the insets it
            // had (iPadOS 26.5). They ask for the buttons' room after the
            // buttons have gone to the menu bar, and leave out the status bar
            // if the window was clear of it.
            var outOfDate = asked && FillsScreen(window);

            _host.WindowButtons = asked && !outOfDate ? new Avalonia.Size(across, down) : default;
            _host.StatusBar = outOfDate ? window.WindowScene?.StatusBarManager?.StatusBarFrame.Height ?? 0 : 0;
        }

        private static bool FillsScreen(UIWindow window)
        {
            var screen = window.Screen.Bounds;
            return window.Bounds.Width >= screen.Width && window.Bounds.Height >= screen.Height;
        }
    }
}
