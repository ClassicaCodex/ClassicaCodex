using Avalonia;
using Avalonia.Controls.Primitives;

namespace ClassicaCodex.Droid;

/// <summary>
/// The menus and drop-down lists that are open, so that Back can close the
/// newest before it does anything else. Android's own menus do that for
/// themselves. Avalonia draws its menus inside the app's one view, where
/// Android cannot see them, and Back used to leave the app with a menu open.
///
/// Only what a tap elsewhere would close is counted, which leaves out tooltips.
/// </summary>
internal static class OpenMenus
{
    private static readonly List<Popup> Open = new();

    public static void Install() =>
        Popup.IsOpenProperty.Changed.AddClassHandler<Popup>((popup, _) =>
        {
            Open.Remove(popup);
            if (popup.IsOpen && popup.IsLightDismissEnabled) Open.Add(popup);
        });

    /// <summary>Closes the newest. False when nothing is open.</summary>
    public static bool CloseNewest()
    {
        if (Open.Count == 0) return false;

        Open[^1].Close();
        return true;
    }
}
