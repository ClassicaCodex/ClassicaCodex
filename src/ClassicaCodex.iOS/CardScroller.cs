using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ClassicaCodex.iOS;

/// <summary>
/// Holds a dialog in its card, and scrolls it when it is taller than the card
/// can be. A phone held sideways has about 400 points of height for a dialog,
/// and half that with the keyboard up. What did not fit was cut off, and what
/// is at the bottom of a dialog is its buttons, so one with no other way out
/// could not be left.
/// </summary>
/// <remarks>
/// Most dialogs need no help: they are laid out in the height there is, and a
/// list or a long text in one gives up its own height and scrolls by itself.
/// So whether this one scrolls is decided by looking at where its parts ended
/// up, as <see cref="PageHost"/> does for a tool too wide for the screen, and
/// it is then made just tall enough for the lowest of them. Letting it be as
/// tall as it liked would have a picker draw its whole list to find out.
/// </remarks>
public sealed class CardScroller : ScrollViewer
{
    private readonly Control _dialog;

    /// <summary>Theme lookup goes by exact type.</summary>
    protected override Type StyleKeyOverride => typeof(ScrollViewer);

    public CardScroller(Control dialog)
    {
        _dialog = dialog;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
        Content = dialog;

        // Not once, when it opens: a dialog can grow while it is up.
        dialog.LayoutUpdated += (_, _) => MakeRoom();
    }

    /// <summary>Starts again, for when the room there is has changed.</summary>
    public void Refit()
    {
        _dialog.Height = double.NaN;
        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
    }

    private void MakeRoom()
    {
        if (Bounds.Height <= 0) return;

        var needed = LowestPart();
        var has = double.IsNaN(_dialog.Height) ? Bounds.Height : _dialog.Height;
        if (needed <= has + 1) return;

        _dialog.Height = Math.Ceiling(needed);
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

        // The keyboard coming up is the usual reason, and the field it is for
        // must not be what went out of sight.
        Dispatcher.UIThread.Post(() =>
        {
            if (Avalonia.Controls.TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is Control focused && _dialog.IsVisualAncestorOf(focused))
                focused.BringIntoView();
        }, DispatcherPriority.Background);
    }

    /// <summary>How far down the dialog goes, with the margin it keeps at the bottom.</summary>
    private double LowestPart()
    {
        var lowest = 0.0;
        Control? last = null;
        foreach (var part in _dialog.GetVisualDescendants().OfType<Control>())
        {
            if (part is not (TextBlock or Button or TextBox or ComboBox or ScrollViewer)) continue;
            if (!part.IsEffectivelyVisible || part.Bounds.Height <= 0 || IsInSomethingThatScrolls(part)) continue;
            if (part.TranslatePoint(new Point(0, part.Bounds.Height), _dialog) is not { } corner || corner.Y <= lowest) continue;

            lowest = corner.Y;
            last = part;
        }

        // Whichever of the things round it the margin was given to.
        for (var around = last; around != null && !ReferenceEquals(around, _dialog); around = around.GetVisualParent() as Control)
        {
            lowest += around.Margin.Bottom;
            if (!ReferenceEquals(around, last)) lowest += around is Decorator padded ? padded.Padding.Bottom : 0;
        }

        return lowest;
    }

    private bool IsInSomethingThatScrolls(Control part) =>
        part.GetVisualAncestors()
            .TakeWhile(ancestor => !ReferenceEquals(ancestor, _dialog))
            .Any(ancestor => ancestor is ScrollViewer { VerticalScrollBarVisibility: not ScrollBarVisibility.Disabled });
}
