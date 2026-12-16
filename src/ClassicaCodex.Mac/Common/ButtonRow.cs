using Avalonia;
using Avalonia.Controls;

namespace ClassicaCodex.Mac.Common;

/// <summary>
/// The buttons along the bottom of a dialog, the default one last, kept to the
/// right, with whatever belongs at the left: another button, or a line saying
/// how things stand.
///
/// All on one line where there is room, which on a Mac there is. A phone shows
/// a dialog as a card too narrow for that, and the docked rows this replaces
/// drew the left button over Cancel there, or ran the last one off the edge.
/// Here what does not fit takes a line of its own: the left one above, and the
/// buttons over as many lines as they need.
/// </summary>
public sealed class ButtonRow : Panel
{
    private readonly Control? _left;
    private readonly Control[] _right;

    // Decided when the row is measured, and kept to when it is arranged.
    private readonly List<List<Control>> _lines = new();
    private bool _leftAbove;

    public ButtonRow(Control? left, params Control[] right)
    {
        _left = left;
        _right = right;

        // The buttons first, so Tab reaches them in the order it always has.
        Children.AddRange(right);
        if (left != null) Children.Add(left);
        if (left is TextBlock line) Compact.Wrap(line, this);
    }

    /// <summary>The room between two buttons, and between two lines of them.</summary>
    public double Spacing { get; init; } = 8;

    protected override Size MeasureOverride(Size availableSize)
    {
        var room = availableSize.Width;
        foreach (var child in Children) child.Measure(new Size(room, double.PositiveInfinity));

        _lines.Clear();
        foreach (var button in _right.Where(b => b.IsVisible))
        {
            if (_lines.Count == 0 || Wide(_lines[^1]) + Spacing + button.DesiredSize.Width > room) _lines.Add(new());
            _lines[^1].Add(button);
        }

        var width = _lines.Count == 0 ? 0 : _lines.Max(Wide);
        var height = _lines.Sum(High) + Spacing * Math.Max(0, _lines.Count - 1);
        _leftAbove = false;

        if (_left is not { IsVisible: true } left) return new Size(Math.Min(width, room), height);
        if (_lines.Count == 0) return left.DesiredSize;

        _leftAbove = _lines.Count > 1 || (left.DesiredSize.Width + Spacing + width > room && !CanBeCutShort(left, room));
        if (_leftAbove)
        {
            return new Size(Math.Min(Math.Max(width, left.DesiredSize.Width), room), left.DesiredSize.Height + Spacing + height);
        }

        left.Measure(new Size(Math.Max(0, room - width - Spacing), double.PositiveInfinity));
        return new Size(Math.Min(left.DesiredSize.Width + Spacing + width, room), Math.Max(height, left.DesiredSize.Height));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var top = 0d;

        if (_left is { IsVisible: true } left)
        {
            if (_leftAbove)
            {
                left.Arrange(new Rect(0, 0, finalSize.Width, left.DesiredSize.Height));
                top = left.DesiredSize.Height + Spacing;
            }
            else
            {
                var taken = _lines.Count == 0 ? 0 : Wide(_lines[0]) + Spacing;
                left.Arrange(new Rect(0, 0, Math.Max(0, finalSize.Width - taken), finalSize.Height));
            }
        }

        foreach (var line in _lines)
        {
            // A single line is as high as the row is given, as a docked one was.
            var height = _lines.Count == 1 ? Math.Max(0, finalSize.Height - top) : High(line);
            var x = Math.Max(0, finalSize.Width - Wide(line));
            foreach (var button in line)
            {
                button.Arrange(new Rect(x, top, Math.Min(button.DesiredSize.Width, finalSize.Width), height));
                x += button.DesiredSize.Width + Spacing;
            }

            top += height + Spacing;
        }

        return finalSize;
    }

    /// <summary>
    /// Text at the left may be cut short to stay beside the buttons, and in a
    /// window it is. On a phone's card next to nothing of it would be left, so
    /// there it goes above them. A button can never be cut short.
    /// </summary>
    private static bool CanBeCutShort(Control left, double room) => left is TextBlock && room >= Compact.Width;

    private double Wide(List<Control> line) => line.Sum(b => b.DesiredSize.Width) + Spacing * (line.Count - 1);

    private static double High(List<Control> line) => line.Max(b => b.DesiredSize.Height);
}
