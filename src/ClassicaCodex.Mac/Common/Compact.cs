using Avalonia.Controls;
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
}
