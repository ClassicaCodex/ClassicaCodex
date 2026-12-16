using ClassicaCodex.Core.Models;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// Where one reader page should be to show what the other shows, by citation.
/// Row for row will not do it: the translation of Ammianus leaves out ten of
/// the headings the Latin has, and opened ten passages past a search result.
///
/// Side by side, it keeps one page with the other as it is scrolled. On a
/// screen with room for one page at a time - a phone, or an iPad in a narrow
/// Split View - the hidden page does not follow the scrolling, and is brought
/// to the passage the other has at its top when it is switched to.
/// </summary>
public static class ReaderPageMatch
{
    /// <summary>
    /// The row of <paramref name="to"/> to put at the top so that it opens
    /// where <paramref name="from"/> is; -1 when nothing in the two is
    /// numbered alike, and <paramref name="to"/> should stay where it is.
    /// </summary>
    public static int RowShowing(ReaderPane from, ReaderPane to) =>
        RowShowing(from.Order, from.TopIndex, to.Order);

    public static int RowShowing(IReadOnlyList<TextNode> from, int top, IReadOnlyList<TextNode> to) =>
        RowShowing(new PassageOrder(from), top, new PassageOrder(to));

    /// <summary>
    /// The row of <paramref name="to"/> that shows what <paramref name="from"/>
    /// shows from row <paramref name="top"/> down.
    /// </summary>
    /// <remarks>
    /// A title, a heading, a speaker's name or a stage direction has no number
    /// of its own to be found by - "head", "1.ep.head", "43.speaker3",
    /// "stage8" - so it stands for the passage it heads. A page whose top is
    /// one is matched by the first passage below it, and the page it is
    /// matched in opens on the labels above that passage as well. The top of
    /// one page so opens the top of the other: before, Plato's title at the
    /// top of the Greek matched nothing, and the translation stayed wherever
    /// it had last been read. A passage only one of the two has, such as a
    /// cast list before the first act, is passed over in the same way.
    /// </remarks>
    private static int RowShowing(PassageOrder from, int top, PassageOrder to)
    {
        if (top < 0 || top >= from.Count || PassageOrder.Alike(from, to) is not { } alike) return -1;
        (from, to) = alike;

        for (var row = top; row < from.Count; row++)
            if (Found(row) is var found and >= 0) return found;
        for (var row = top - 1; row >= 0; row--)
            if (Found(row) is var found and >= 0) return found;
        return -1;

        int Found(int row)
        {
            if (from.IsLabel(row)) return -1;

            var found = to.RowHolding(from, row);
            while (found > 0 && to.IsLabel(found - 1)) found--;
            return found;
        }
    }

    /// <summary>
    /// The row of <paramref name="to"/> to select when the reader selects row
    /// <paramref name="row"/> of <paramref name="from"/>; -1 for none.
    /// </summary>
    public static int RowHolding(ReaderPane from, int row, ReaderPane to) =>
        RowHolding(from.Order, row, to.Order);

    public static int RowHolding(IReadOnlyList<TextNode> from, int row, IReadOnlyList<TextNode> to) =>
        RowHolding(new PassageOrder(from), row, new PassageOrder(to));

    /// <summary>
    /// The row of <paramref name="to"/> with the passage at row
    /// <paramref name="row"/> of <paramref name="from"/> in it. The passage
    /// itself, without the labels above it that <see cref="RowShowing(ReaderPane, ReaderPane)"/>
    /// adds: a selection marks what was chosen, not where a page starts.
    /// </summary>
    private static int RowHolding(PassageOrder from, int row, PassageOrder to)
    {
        if (row < 0 || row >= from.Count || PassageOrder.Alike(from, to) is not { } alike) return -1;

        var passage = from.PassageAt(row);
        return passage < 0 ? -1 : alike.Other.RowHolding(alike.One, passage);
    }

    /// <summary>
    /// Where <paramref name="follower"/> has to go now that
    /// <paramref name="leader"/> has been scrolled, or -1 to leave it alone.
    /// </summary>
    /// <remarks>
    /// It is left alone while it already shows the passage. One section of
    /// Murray's Iliad is thirty lines of the Greek, so the Greek at line 25 and
    /// the English at the section those lines are in are together, and nudging
    /// the English must not send the Greek back to line 1.
    /// </remarks>
    public static int RowToFollow(ReaderPane leader, ReaderPane follower)
    {
        var leading = leader.TopIndex;
        var following = follower.TopIndex;

        var row = RowShowing(leader.Order, leading, follower.Order);
        if (row < 0 || row == following) return -1;
        if (following < 0) return row;

        var sameForFollower = follower.Order.PassageAt(following) == follower.Order.PassageAt(row);
        var sameForLeader = RowHolding(follower.Order, following, leader.Order) is var held and >= 0
            && held == leader.Order.PassageAt(leading);
        return sameForFollower || sameForLeader ? -1 : row;
    }
}
