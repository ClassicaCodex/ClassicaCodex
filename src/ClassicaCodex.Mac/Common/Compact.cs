using Avalonia.Controls;
using Avalonia.Media;
using ClassicaCodex.Mac.Platform;

namespace ClassicaCodex.Mac.Common;

/// <summary>
/// When a tool lays itself out for a phone: one column, and what is used
/// less often behind a button.
///
/// On an iPhone at any width - turned on its side it has the width of a
/// small iPad but not the height, and a tool that fills its width with
/// controls leaves no room below them for what they find. On an iPad, in a
/// window narrower than <see cref="Width"/>, which Split View makes. A Mac
/// window is never that narrow: none allows less than 820 points.
/// </summary>
public static class Compact
{
    public const double Width = 600;

    /// <summary>Whether a tool this wide is laid out compactly.</summary>
    public static bool At(double width) => SystemWords.OnPhone || (width > 0 && width < Width);

    /// <summary>
    /// Calls <paramref name="arrange"/> with whether <paramref name="control"/>
    /// is compact, once it has a size and again whenever that changes.
    /// </summary>
    public static void Follow(Control control, Action<bool> arrange)
    {
        bool? current = null;
        control.SizeChanged += (_, e) =>
        {
            var compact = At(e.NewSize.Width);
            if (compact == current) return;

            current = compact;
            arrange(compact);
        };
    }

    /// <summary>
    /// Gives a line saying how things stand as many lines as it needs where
    /// <paramref name="across"/>, which it runs along, is compact. In a window
    /// it keeps to one and is cut short if it must be, so that what is above it
    /// does not move as it changes; a phone would cut most of them short, and
    /// has no other way to show the rest.
    /// </summary>
    public static void Wrap(TextBlock line, Control across) => Follow(across, compact =>
    {
        line.TextWrapping = compact ? TextWrapping.Wrap : TextWrapping.NoWrap;
        line.TextTrimming = compact ? TextTrimming.None : TextTrimming.CharacterEllipsis;
    });
}
