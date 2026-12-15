using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace ClassicaCodex.Mac.Common;

/// <summary>
/// Squares off a tooltip, menu or drop-down list where the desktop cannot show
/// one window through another, as a Linux desktop without a compositor cannot.
/// A popup is a window of its own, and there the four corners outside its
/// curves are part of it, with nothing to draw in them. Set on PopupRoot by a
/// style.
/// </summary>
public static class PopupCorners
{
    /// <summary>The one radius Fluent gives to everything that opens in a popup.</summary>
    private const string Radius = "OverlayCornerRadius";

    public static readonly AttachedProperty<bool> SquareWhenSolidProperty =
        AvaloniaProperty.RegisterAttached<PopupRoot, bool>("SquareWhenSolid", typeof(PopupCorners));

    static PopupCorners() => SquareWhenSolidProperty.Changed.AddClassHandler<PopupRoot>((root, _) =>
    {
        root.TemplateApplied -= OnTemplateApplied;
        if (GetSquareWhenSolid(root)) root.TemplateApplied += OnTemplateApplied;
    });

    public static bool GetSquareWhenSolid(PopupRoot root) => root.GetValue(SquareWhenSolidProperty);

    public static void SetSquareWhenSolid(PopupRoot root, bool value) => root.SetValue(SquareWhenSolidProperty, value);

    /// <summary>
    /// By now the system has said what it can do, and Avalonia has decided
    /// whether to paint behind the popup. Each opening asks again, because a
    /// compositor can be started or stopped while the app runs.
    /// </summary>
    private static void OnTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        // What is in a popup looks its resources up through the Popup, not
        // through the window the popup is shown in.
        var root = (PopupRoot)sender!;
        if (root.Parent is not Popup popup) return;

        if (root.ActualTransparencyLevel == WindowTransparencyLevel.None) popup.Resources[Radius] = new CornerRadius();
        else popup.Resources.Remove(Radius);
    }
}
