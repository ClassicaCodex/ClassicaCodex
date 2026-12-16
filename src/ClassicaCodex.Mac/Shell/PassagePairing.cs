namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// Two editions of a work laid side by side: for each passage of the one, the
/// passage of the other that it is in.
/// </summary>
/// <remarks>
/// Passages numbered alike are the fixed points. Between two of them, an
/// edition is often cut up in its own way. Butler's Iliad numbers the
/// paragraphs of each section, so that "9.182.1" to "9.182.8" stand beside
/// lines 182 to 333 of the Greek; the Aeneid in English numbers its own lines
/// under the line of the Latin a section starts at. There a passage is put
/// beside the one with as much of the section's text before it.
///
/// The numbers alone are not enough to go by. A tragedy numbers its odes, and
/// the lines in them, so that "2.197" is line 197, in the second ode: going to
/// whatever starts with 2 took the reader from line 2 to line 197. So the fixed
/// points are those that come in the same order in both editions, which line 2
/// and the second ode do not, and of those the ones that account for the most
/// of the text. Golding's Metamorphoses ends with its dedication, whose 853
/// lines are numbered as the lines of Ovid's first book are.
/// </remarks>
public sealed class PassagePairing
{
    /// <summary>How many of the rows that share a citation are tried. A list numbered from 1 on every page has hundreds.</summary>
    private const int MostAlike = 16;

    private readonly PassageOrder _one;
    private readonly int[] _toOther;
    private readonly int[] _toOne;

    private PassagePairing(PassageOrder one, int[] toOther, int[] toOne)
    {
        _one = one;
        _toOther = toOther;
        _toOne = toOne;
    }

    /// <summary>
    /// Two pages side by side, or null where nothing in the two is numbered
    /// alike: Conybeare's Testament of Solomon runs from §1 to §130, beside
    /// McCown's chapters.
    /// </summary>
    /// <remarks>
    /// Some editions put the name of a part before its numbers, and others of
    /// the same work do not. Catullus 1.1 is "lyrics.1.1" in the Latin, and
    /// section 11 of Andocides On the Mysteries is "Narrative.11.1" in the
    /// English. Where nothing matches as it stands, the names are left off -
    /// but not from editions that then divide the work to different depths,
    /// whose first numbers would be counting different things.
    /// </remarks>
    public static PassagePairing? Of(PassageOrder one, PassageOrder other)
    {
        var (a, b) = (one, other);
        var points = FixedPoints(a, b);
        if (points.Count == 0)
        {
            (a, b) = (one.NumbersOnly, other.NumbersOnly);
            if (a.Depth != b.Depth) return null;
            points = FixedPoints(a, b);
            if (points.Count == 0) return null;
        }

        return new PassagePairing(
            one,
            Fill(a, b, points),
            Fill(b, a, points.ConvertAll(point => (point.Other, point.One))));
    }

    /// <summary>The row of the other page with the passage at <paramref name="row"/> of <paramref name="page"/> in it, or -1.</summary>
    public int RowFor(PassageOrder page, int row) => (ReferenceEquals(page, _one) ? _toOther : _toOne)[row];

    /// <summary>
    /// Rows where the two editions are at the same place: of those numbered
    /// alike, the ones that account for the most of both texts with both
    /// running forwards.
    /// </summary>
    private static List<(int One, int Other)> FixedPoints(PassageOrder one, PassageOrder other)
    {
        // Looked for from both sides, so that it does not matter which page asked.
        var found = new HashSet<(int One, int Other)>();
        for (var row = 0; row < one.Count; row++)
            foreach (var match in Alike(one, row, other)) found.Add((row, match));
        for (var row = 0; row < other.Count; row++)
            foreach (var match in Alike(other, row, one)) found.Add((match, row));

        // Last first, so that no row is put after itself below.
        var alike = found.ToList();
        alike.Sort((a, b) => a.One != b.One ? a.One.CompareTo(b.One) : b.Other.CompareTo(a.Other));

        var starts = new bool[one.Count];
        var otherStarts = new bool[other.Count];
        foreach (var (row, match) in alike) starts[row] = otherStarts[match] = true;

        // What can come before each, and how much it accounts for with those
        // before it. most[n], as in a Fenwick tree, is the one that accounts
        // for the most among some of the rows up to n of the other edition.
        var (shares, otherShares) = (Shares(one, starts), Shares(other, otherStarts));
        var total = new double[alike.Count];
        var previous = new int[alike.Count];
        var most = new int[other.Count + 1];
        Array.Fill(most, -1);
        var last = -1;

        for (var pair = 0; pair < alike.Count; pair++)
        {
            var (row, match) = alike[pair];
            previous[pair] = -1;
            for (var at = match; at > 0; at &= at - 1)
                if (More(most[at], previous[pair])) previous[pair] = most[at];

            // Next to nothing for a section, where one of the two is cited on the other
            // page as it stands: line 12 goes with line 12 and not with 12a. But
            // something, as all of Golding's first book is in the dedication too.
            var (citation, otherCitation) = (one.Citation(row)!, other.Citation(match)!);
            var elsewhere = citation != otherCitation && (other.Cited(citation) ?? one.Cited(otherCitation)) != null;
            total[pair] = (shares[row] + otherShares[match]) * (elsewhere ? 0.001 : 1)
                + (previous[pair] < 0 ? 0 : total[previous[pair]]);
            for (var at = match + 1; at < most.Length; at += at & -at)
                if (More(pair, most[at])) most[at] = pair;
            if (More(pair, last)) last = pair;
        }

        var points = new List<(int, int)>();
        for (; last >= 0; last = previous[last]) points.Add(alike[last]);
        points.Reverse();
        return points;

        bool More(int pair, int than) => pair >= 0 && (than < 0 || total[pair] > total[than]);
    }

    /// <summary>How much of a page each of the rows accounts for, up to the next of them.</summary>
    private static double[] Shares(PassageOrder page, bool[] starts)
    {
        var shares = new double[page.Count];
        var next = page.Count;
        for (var row = page.Count - 1; row >= 0; row--)
        {
            if (!starts[row]) continue;
            shares[row] = (page.Before(next) - page.Before(row)) / (double)Math.Max(1, page.Before(page.Count));
            next = row;
        }

        return shares;
    }

    /// <summary>
    /// The rows numbered like <paramref name="row"/>: cited the same, or
    /// starting the same section. Murray's Iliad calls the section that begins
    /// at line 33 "1.33.1".
    /// </summary>
    private static List<int> Alike(PassageOrder one, int row, PassageOrder other)
    {
        if (one.Citation(row) is not { } citation) return [];

        var found = new List<int>();
        if (other.Cited(citation) is { } same) found.AddRange(same.All);

        foreach (var section in one.SectionsAt(row).Prepend(citation))
        {
            if (section != citation)
            {
                if (found.Count > 0) break;
                if (other.Cited(section) is { } whole) found.AddRange(whole.All);
            }

            if (other.InParts(section) is { } parts) found.AddRange(parts.All);
        }

        if (found.Count <= MostAlike) return found;
        var part = Along(one, row, other);
        return found.OrderBy(match => Math.Abs(match - part)).Take(MostAlike).ToList();
    }

    /// <summary>The row as far down the other page as <paramref name="row"/> is down this one.</summary>
    private static double Along(PassageOrder page, int row, PassageOrder other) => (double)row * other.Count / page.Count;

    /// <summary>For each row of <paramref name="from"/>, the row of <paramref name="to"/> it is in.</summary>
    private static int[] Fill(PassageOrder from, PassageOrder to, List<(int From, int To)> points)
    {
        var rows = new int[from.Count];
        Array.Fill(rows, -1);
        var taken = new bool[to.Count + 1];
        taken[to.Count] = true;

        foreach (var (row, match) in points) rows[row] = match;

        // Out of order, but cited the same: line 1204 of the Agamemnon is
        // printed before 1203 in one edition. Where a number is used twice - a
        // bilingual inscription starts again at 1 for its Aramaic - the nearer.
        // Not among sections, where a line is in one whatever else has its number.
        var bySection = false;
        for (var row = 0; row < rows.Length; row++)
        {
            if (from.Citation(row) is not { Length: > 0 } citation) continue;
            if (rows[row] >= 0) bySection = to.Citation(rows[row]) != citation;
            else if (!bySection && to.Cited(citation) is { } same) rows[row] = same.Nearest(Along(from, row, to));
        }

        foreach (var match in rows)
            if (match >= 0) taken[match] = true;

        for (var row = 0; row < rows.Length;)
        {
            if (rows[row] < 0)
            {
                row++;
                continue;
            }

            var next = row + 1;
            while (next < rows.Length && rows[next] < 0) next++;
            Between(from, row, next, to, rows[row], rows, taken);
            row = next;
        }

        return rows;
    }

    /// <summary>
    /// Places the passages between one that is matched, at
    /// <paramref name="row"/>, and the next that is, among those of the other
    /// edition up to its next: the first that begins in the passage, or else
    /// the one the passage is in.
    /// </summary>
    private static void Between(PassageOrder from, int row, int next, PassageOrder to, int match, int[] rows, bool[] taken)
    {
        if (next == row + 1) return;

        var end = match + 1;
        while (!taken[end]) end++;
        next = WithoutAfterword(from, row, next, to);
        end = WithoutAfterword(to, match, end, from);

        var (start, length) = (from.Before(row), from.Before(next) - from.Before(row));
        var (otherStart, otherLength) = (to.Before(match), to.Before(end) - to.Before(match));
        var holding = match;

        for (var passage = row + 1; passage < next; passage++)
        {
            // A preface among the chapters is left unmatched, not put in one.
            if (from.IsLabel(passage) || !Follows(from, row, passage, to.Citation(match)!, out var isPart)) continue;

            // Line 34 cannot be in a section that starts at line 53. But the
            // third paragraph of section 33 can be at line 41.
            var citation = from.Citation(passage)!;
            var begins = (from.Before(passage) - start) * otherLength;
            var ends = (from.Before(passage + 1) - start) * otherLength;

            for (var candidate = holding + 1; candidate < end; candidate++)
            {
                if (to.IsLabel(candidate) || !Follows(to, match, candidate, from.Citation(row)!, out _)) continue;
                if (!isPart && PassageOrder.Compare(to.Citation(candidate)!, citation) > 0) break;

                var at = (to.Before(candidate) - otherStart) * length;
                if (at >= ends) break;
                holding = candidate;
                if (at >= begins) break;
            }

            rows[passage] = holding;
        }
    }

    /// <summary>
    /// After the last fixed point, where a number of the other edition is used
    /// again: that begins something else, as Golding's dedication is.
    /// </summary>
    private static int WithoutAfterword(PassageOrder page, int point, int end, PassageOrder other)
    {
        if (end < page.Count) return end;

        for (var row = point + 1; row < end; row++)
            if (page.Citation(row) is { } citation && other.Cited(citation) != null) return row;
        return end;
    }

    /// <summary>
    /// Whether a passage goes on from a fixed point, by its number or as a part
    /// of what the fixed point is in the other edition.
    /// </summary>
    private static bool Follows(PassageOrder page, int point, int passage, string otherPoint, out bool isPart)
    {
        var citation = page.Citation(passage)!;
        isPart = PassageOrder.IsWithin(citation, otherPoint);
        return isPart || PassageOrder.Compare(page.Citation(point)!, citation) != null;
    }
}
