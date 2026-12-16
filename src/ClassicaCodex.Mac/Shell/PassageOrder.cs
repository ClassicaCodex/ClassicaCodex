using ClassicaCodex.Core;
using ClassicaCodex.Core.Models;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// The passages of one reader page in reading order: what each is cited as,
/// and how much text comes before it. <see cref="PassagePairing"/> lays two of
/// these side by side.
/// </summary>
public sealed class PassageOrder
{
    /// <summary>The citation of each row without its edition, or null for a label.</summary>
    private readonly string?[] _citations;

    /// <summary>How much text comes before each row, and last how much there is in all.</summary>
    private readonly long[] _before;

    /// <summary>The rows cited so, in reading order.</summary>
    private readonly Dictionary<string, Rows> _cited = new(StringComparer.Ordinal);

    /// <summary>The rows where a section that is cited in parts starts: "1.33", for the row cited "1.33.1".</summary>
    private readonly Dictionary<string, Rows> _sections = new(StringComparer.Ordinal);

    private PassageOrder? _numbersOnly;
    private (PassageOrder Other, PassagePairing? Pairing)? _lastPaired;

    public PassageOrder(IReadOnlyList<TextNode> nodes)
        : this(
            nodes.Select(node => IsLabelKind(node) ? null : PassageAligner.ExtractPassageRef(node.CitationRef)).ToArray(),
            TextBefore(nodes))
    {
    }

    private PassageOrder(string?[] citations, long[] before)
    {
        _citations = citations;
        _before = before;

        string? last = null;
        for (var row = 0; row < citations.Length; row++)
        {
            if (citations[row] is not { Length: > 0 } citation) continue;

            Add(_cited, citation, row);
            foreach (var section in SectionsStarting(citation, last)) Add(_sections, section, row);
            last = citation;
        }

        static void Add(Dictionary<string, Rows> to, string key, int row) =>
            to[key] = to.TryGetValue(key, out var rows) ? rows.And(row) : new Rows(row, null);
    }

    /// <summary>How many rows the page has, labels included.</summary>
    public int Count => _citations.Length;

    /// <summary>
    /// Anything but a passage of the text: a heading, a speaker, a stage
    /// direction, a cast list.
    /// </summary>
    public bool IsLabel(int row) => _citations[row] == null;

    /// <summary>The passage a row is, or the one it heads if it is a label; -1 where no passage follows.</summary>
    public int PassageAt(int row)
    {
        while (row < Count && IsLabel(row)) row++;
        return row < Count ? row : -1;
    }

    /// <summary>
    /// The row of <paramref name="other"/> with the passage at
    /// <paramref name="row"/> in it; -1 for a label, and where nothing there
    /// is numbered like it.
    /// </summary>
    public int RowIn(PassageOrder other, int row)
    {
        if (_lastPaired is { } last && ReferenceEquals(last.Other, other)) return last.Pairing?.RowFor(this, row) ?? -1;

        var pairing = PassagePairing.Of(this, other);
        _lastPaired = (other, pairing);
        other._lastPaired = (this, pairing);
        return pairing?.RowFor(this, row) ?? -1;
    }

    internal string? Citation(int row) => _citations[row];

    internal long Before(int row) => _before[row];

    /// <summary>The rows cited as <paramref name="citation"/>, none for a citation not used here.</summary>
    internal Rows? Cited(string citation) => _cited.TryGetValue(citation, out var rows) ? rows : null;

    /// <summary>The rows where <paramref name="citation"/> starts in parts: "1.33.1", for "1.33".</summary>
    internal Rows? InParts(string citation) => _sections.TryGetValue(citation, out var rows) ? rows : null;

    /// <summary>The sections that start at a row and that it is only a part of, the smallest first.</summary>
    internal IEnumerable<string> SectionsAt(int row)
    {
        if (_citations[row] is not { } citation) return [];

        var last = row - 1;
        while (last >= 0 && _citations[last] is not { Length: > 0 }) last--;
        return SectionsStarting(citation, last < 0 ? null : _citations[last]);
    }

    /// <summary>The same passages without the words before their numbers.</summary>
    internal PassageOrder NumbersOnly =>
        _numbersOnly ??= new PassageOrder(Array.ConvertAll(_citations, FromFirstNumber), _before);

    /// <summary>How many numbers most of the citations have after the first.</summary>
    internal int Depth => _citations.OfType<string>().CountBy(citation => citation.Count(c => c == '.'))
        .OrderByDescending(depth => depth.Value).FirstOrDefault().Key;

    private static string? FromFirstNumber(string? citation)
    {
        if (citation == null) return null;

        var number = citation.AsSpan().IndexOfAnyInRange('0', '9');
        return number <= 0 ? citation : citation[(citation.LastIndexOf('.', number) + 1)..];
    }

    /// <summary>
    /// What <paramref name="citation"/> is a part of - "1.33" and "1" for
    /// "1.33.1", "12" for "12a" - that <paramref name="last"/>, the passage
    /// before it, is not.
    /// </summary>
    private static IEnumerable<string> SectionsStarting(string citation, string? last)
    {
        for (var end = citation.Length - 1; end > 0; end--)
        {
            if (citation[end] != '.' && (!char.IsAsciiDigit(citation[end - 1]) || char.IsAsciiDigit(citation[end]))) continue;

            if (last != null && IsWithin(last, citation.AsSpan(0, end))) yield break;
            yield return citation[..end];
        }
    }

    /// <summary>"1.33.1" is in "1.33", and "12a" in "12".</summary>
    internal static bool IsWithin(string passage, ReadOnlySpan<char> section) =>
        passage.AsSpan().StartsWith(section, StringComparison.Ordinal)
        && (passage.Length == section.Length
            || passage[section.Length] == '.'
            || (char.IsAsciiDigit(section[^1]) && !char.IsAsciiDigit(passage[section.Length])));

    /// <summary>
    /// Which of two citations comes first, as <see cref="string.CompareTo(string)"/>
    /// has it: 1.10 after 1.9, 12b after 12 and before 13, and a chapter before
    /// its own sections. Null where they are not numbered alike: a preface
    /// beside a chapter, or a book of epigrams beside a book of poems, say
    /// nothing about each other's place.
    /// </summary>
    internal static int? Compare(string a, string b)
    {
        var (i, j) = (0, 0);
        var numbered = false; // a number has been read in the part being compared

        while (i < a.Length && j < b.Length)
        {
            if (char.IsAsciiDigit(a[i]) && char.IsAsciiDigit(b[j]))
            {
                var one = Number(a, ref i);
                var other = Number(b, ref j);
                var order = one.Length != other.Length ? one.Length.CompareTo(other.Length) : one.SequenceCompareTo(other);
                if (order != 0) return order;
                numbered = true;
                continue;
            }

            if (a[i] != b[j])
            {
                // 12 beside 12b, and 12b beside 12c, are in order. Words are not.
                if (!numbered) return null;
                return a[i] == '.' ? -1 : b[j] == '.' ? 1 : a[i].CompareTo(b[j]);
            }

            if (a[i] == '.') numbered = false;
            i++;
            j++;
        }

        if (i == a.Length && j == b.Length) return 0;
        if (!numbered && (i < a.Length ? a[i] : b[j]) != '.') return null;
        return i == a.Length ? -1 : 1;

        // By length and then by digit, which no number is too long for.
        static ReadOnlySpan<char> Number(string text, ref int at)
        {
            var start = at;
            while (at < text.Length && char.IsAsciiDigit(text[at])) at++;
            return text.AsSpan(start, at - start).TrimStart('0');
        }
    }

    private static long[] TextBefore(IReadOnlyList<TextNode> nodes)
    {
        var before = new long[nodes.Count + 1];
        for (var row = 0; row < nodes.Count; row++)
            before[row + 1] = before[row] + (IsLabelKind(nodes[row]) ? 0 : (nodes[row].Text?.Length ?? 0) + 1);
        return before;
    }

    private static bool IsLabelKind(TextNode node) =>
        !string.IsNullOrWhiteSpace(node.NodeKind)
        && !string.Equals(node.NodeKind, TextNodeKinds.Line, StringComparison.OrdinalIgnoreCase);

    /// <summary>One row, as a citation nearly always has, or more.</summary>
    internal readonly record struct Rows(int First, List<int>? Rest)
    {
        public Rows And(int row)
        {
            var rest = Rest ?? [];
            rest.Add(row);
            return new Rows(First, rest);
        }

        public IEnumerable<int> All => Rest == null ? [First] : Rest.Prepend(First);

        /// <summary>The one that lies nearest to <paramref name="part"/> of the way through.</summary>
        public int Nearest(double part) =>
            Rest == null ? First : All.MinBy(row => Math.Abs(row - part));
    }
}
