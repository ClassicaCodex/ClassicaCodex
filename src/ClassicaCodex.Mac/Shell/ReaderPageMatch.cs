using ClassicaCodex.Core;
using ClassicaCodex.Core.Models;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// Where one reader page should open to show what the other shows, for a
/// screen with room for one page at a time: an iPhone, or an iPad in a narrow
/// Split View. The page that was hidden did not follow the scrolling, so it
/// is brought to the passage the other has at its top when it is switched to.
/// </summary>
public static class ReaderPageMatch
{
    /// <summary>
    /// The row of <paramref name="to"/> to put at the top so that it opens
    /// where <paramref name="from"/> is; -1 when nothing in the two is
    /// numbered alike, and <paramref name="to"/> should stay where it is.
    /// </summary>
    public static int RowShowing(ReaderPane from, ReaderPane to) =>
        RowShowing(Nodes(from), from.TopIndex, Nodes(to));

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
    /// it had last been read.
    /// </remarks>
    public static int RowShowing(IReadOnlyList<TextNode> from, int top, IReadOnlyList<TextNode> to)
    {
        if (top < 0 || top >= from.Count) return -1;

        var passage = top;
        while (passage < from.Count && IsLabel(from[passage])) passage++;
        if (passage == from.Count) return -1;

        var row = RowCiting(to, from[passage].CitationRef);
        if (row < 0) return -1;

        while (row > 0 && IsLabel(to[row - 1])) row--;
        return row;
    }

    /// <summary>
    /// The passage of <paramref name="pane"/> another edition cites as
    /// <paramref name="citationRef"/>: the passage of that number, or else the
    /// last one starting before it. A translation of a play is cut into
    /// speeches and paragraphs, not lines - line 40 of the Greek is in the
    /// paragraph that starts at line 37 - and the rows of the two pages do not
    /// correspond one to one. Labels are passed over: a heading's "1.head"
    /// read as a section named "head", which sorts after Ovid's "1.ep" and
    /// ended the search before it reached the epigram.
    /// </summary>
    private static int RowCiting(IReadOnlyList<TextNode> pane, string citationRef)
    {
        var wanted = PassageAligner.ExtractPassageRef(citationRef).Split('.');
        var found = -1;

        for (var row = 0; row < pane.Count; row++)
        {
            if (IsLabel(pane[row])) continue;

            var order = CompareCitations(PassageAligner.ExtractPassageRef(pane[row].CitationRef).Split('.'), wanted);
            if (order == null) continue;
            if (order > 0) break;

            found = row;
            if (order == 0) break;
        }

        return found;
    }

    /// <summary>
    /// 1.10 after 1.9, a chapter before its own sections. Null where the two
    /// are not numbered alike - a preface, a book of epigrams beside a book of
    /// poems - and so say nothing about each other's place.
    /// </summary>
    private static int? CompareCitations(string[] a, string[] b)
    {
        for (var i = 0; i < Math.Min(a.Length, b.Length); i++)
        {
            var aNumber = int.TryParse(a[i], out var x);
            var bNumber = int.TryParse(b[i], out var y);
            if (aNumber != bNumber) return null;

            var order = aNumber ? x.CompareTo(y) : string.CompareOrdinal(a[i], b[i]);
            if (order != 0) return order;
        }

        return a.Length.CompareTo(b.Length);
    }

    /// <summary>Anything but a passage of the text: a heading, a speaker, a stage direction, a cast list.</summary>
    private static bool IsLabel(TextNode node) =>
        !string.IsNullOrWhiteSpace(node.NodeKind)
        && !string.Equals(node.NodeKind, TextNodeKinds.Line, StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyList<TextNode> Nodes(ReaderPane pane)
    {
        var nodes = new List<TextNode>(pane.Count);
        for (var row = 0; row < pane.Count; row++) nodes.Add(pane.NodeAt(row)!);
        return nodes;
    }
}
