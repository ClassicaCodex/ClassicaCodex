using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace ClassicaCodex.Mac.Common;

/// <summary>
/// Keeps what fills a rounded, outlined Border inside the outline. A Border
/// clips its child to its own outer edge, so a square child - a page's header,
/// a map - was painted over the outline where it curves, and the page had a
/// line down each side and none at the corners. Set on a Border, usually by a
/// style; it expects the same radius at all four corners.
/// </summary>
public static class InsideOutline
{
    public static readonly AttachedProperty<bool> ClipProperty =
        AvaloniaProperty.RegisterAttached<Border, bool>("Clip", typeof(InsideOutline));

    static InsideOutline() => ClipProperty.Changed.AddClassHandler<Border>((border, _) =>
    {
        border.PropertyChanged -= OnBorderChanged;
        Leave(border.Child);
        if (!GetClip(border)) return;

        border.PropertyChanged += OnBorderChanged;
        Follow(border);
    });

    public static bool GetClip(Border border) => border.GetValue(ClipProperty);

    public static void SetClip(Border border, bool value) => border.SetValue(ClipProperty, value);

    private static void OnBorderChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        var border = (Border)sender!;
        if (e.Property == Decorator.ChildProperty)
        {
            Leave(e.OldValue as Control);
            Follow(border);
        }
        else if (e.Property == Visual.BoundsProperty
                 || e.Property == Border.CornerRadiusProperty
                 || e.Property == Border.BorderThicknessProperty)
        {
            Fit(border);
        }
    }

    private static void Follow(Border border)
    {
        if (border.Child == null) return;
        border.Child.PropertyChanged += OnChildChanged;
        Fit(border);
    }

    private static void Leave(Control? child)
    {
        if (child == null) return;
        child.PropertyChanged -= OnChildChanged;
        child.Clip = null;
    }

    private static void OnChildChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Visual.BoundsProperty && ((Control)sender!).Parent is Border border) Fit(border);
    }

    private static void Fit(Border border)
    {
        if (border.Child is not { } child) return;

        // The outline is drawn a whole number of the screen's pixels wide, so
        // at a scale of 1.25 or 2.6 it is not quite as thick as it was asked
        // to be, and what is inside it starts that much sooner or later.
        var outline = border.UseLayoutRounding
            ? LayoutHelper.RoundLayoutThickness(border.BorderThickness, LayoutHelper.GetLayoutScale(border))
            : border.BorderThickness;

        // A corner's radius is measured to the middle of the outline, so its
        // inner edge turns half an outline tighter.
        var inside = new Rect(border.Bounds.Size).Deflate(outline).Translate(-child.Bounds.Position);
        var radius = Math.Max(0, border.CornerRadius.TopLeft - outline.Left / 2);
        child.Clip = new RectangleGeometry(inside, radius, radius);
    }
}
