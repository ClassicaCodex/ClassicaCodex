using ClassicaCodex.Core;
using ClassicaCodex.Core.Models;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// The passages of one reader page, sorted by citation, so that the passage
/// another edition cites can be looked up each time a page is scrolled.
/// </summary>
/// <remarks>
/// Sorted, because the rows of a page are not always in the order of their
/// numbers: an editor who moves line 1204 above line 1203 prints them in that
/// order, and reading down the rows for "the last one before 1203" stopped a
/// line short.
/// </remarks>
public sealed class PassageOrder
{
    /// <summary>The citation of each row without its edition, or null for a label.</summary>
    private readonly string?[] _citations;

    /// <summary>The rows that are passages, by citation; where two are cited alike, in reading order.</summary>
    private readonly int[] _sorted;

    private (PassageOrder? Other, bool Shares) _lastShared;
    private PassageOrder? _numbersOnly;

    public PassageOrder(IReadOnlyList<TextNode> nodes)
        : this(nodes.Select(node => IsLabelKind(node) ? null : PassageAligner.ExtractPassageRef(node.CitationRef)).ToArray())
    {
    }

    private PassageOrder(string?[] citations)
    {
        _citations = citations;
        var passages = new List<int>(citations.Length);
        var inOrder = true;

        for (var row = 0; row < citations.Length; row++)
        {
            if (citations[row] is not { } citation) continue;

            if (passages.Count > 0 && Compare(citations[passages[^1]]!, citation, out _) > 0) inOrder = false;
            passages.Add(row);
        }

        _sorted = passages.ToArray();
        if (inOrder) return;

        Array.Sort(_sorted, (a, b) =>
        {
            var order = Compare(_citations[a]!, _citations[b]!, out _);
            return order != 0 ? order : a.CompareTo(b);
        });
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
    /// The row with the passage that row <paramref name="row"/> of
    /// <paramref name="from"/> is, which must be a passage and not a label; -1
    /// where nothing here is numbered like it.
    /// </summary>
    /// <remarks>
    /// The passage of the same number, or else the one that starts with it, or
    /// else the last one before it. A translation of a play is cut into
    /// speeches and paragraphs, not lines - line 40 of the Greek is in the
    /// paragraph that starts at line 37 - and Murray's Iliad calls the section
    /// that begins at line 33 "1.33.1".
    /// </remarks>
    public int RowHolding(PassageOrder from, int row)
    {
        var wanted = from._citations[row];
        if (string.IsNullOrEmpty(wanted)) return -1;

        var at = FirstNotBefore(wanted);
        if (at < _sorted.Length)
        {
            var citation = _citations[_sorted[at]]!;
            if (citation == wanted || StartsWithin(citation, wanted)) return Nearest(at, from, row);
        }

        if (at == 0) return -1;

        Compare(_citations[_sorted[at - 1]]!, wanted, out var alike);
        return alike ? Nearest(FirstNotBefore(_citations[_sorted[at - 1]]!), from, row) : -1;
    }

    /// <summary>
    /// Two pages as they can be looked up in each other, or null where nothing
    /// in the two is numbered alike: Conybeare's Testament of Solomon runs from
    /// §1 to §130, beside McCown's chapters.
    /// </summary>
    /// <remarks>
    /// Some editions put the name of a part before its numbers, and others of
    /// the same work do not. Catullus 1.1 is "lyrics.1.1" in the Latin, and
    /// section 11 of Andocides On the Mysteries is "Narrative.11.1" in the
    /// English. Where nothing matches as it stands, the names are left off -
    /// but not from editions that then divide the work to different depths,
    /// whose first numbers would be counting different things.
    /// </remarks>
    public static (PassageOrder One, PassageOrder Other)? Alike(PassageOrder one, PassageOrder other)
    {
        if (other.Holds(one) || one.Holds(other)) return (one, other);

        var (numbers, otherNumbers) = (one.NumbersOnly, other.NumbersOnly);
        if (numbers.Depth != otherNumbers.Depth) return null;
        return otherNumbers.Holds(numbers) || numbers.Holds(otherNumbers) ? (numbers, otherNumbers) : null;
    }

    /// <summary>Whether any passage of <paramref name="from"/> can be found here.</summary>
    private bool Holds(PassageOrder from)
    {
        if (ReferenceEquals(_lastShared.Other, from)) return _lastShared.Shares;

        var shares = from._sorted.Any(row => RowHolding(from, row) >= 0);
        _lastShared = (from, shares);
        return shares;
    }

    /// <summary>The same passages without the words before their numbers.</summary>
    private PassageOrder NumbersOnly => _numbersOnly ??= new PassageOrder(Array.ConvertAll(_citations, FromFirstNumber));

    private int Depth => _sorted.Length == 0 ? 0 : _citations[_sorted[0]]!.Count(c => c == '.');

    private static string? FromFirstNumber(string? citation)
    {
        if (citation == null) return null;

        var number = citation.AsSpan().IndexOfAnyInRange('0', '9');
        return number <= 0 ? citation : citation[(citation.LastIndexOf('.', number) + 1)..];
    }

    /// <summary>
    /// Of the rows cited as the one at <paramref name="at"/> is, the one that
    /// lies where <paramref name="row"/> does in <paramref name="from"/>.
    /// </summary>
    /// <remarks>
    /// A citation is not always unique. A bilingual inscription numbers its
    /// Aramaic from 1 again after its Akkadian, and a manuscript that gives
    /// several poems starts each at line 1. Such editions are mostly built row
    /// for row, and then this is the same row.
    /// </remarks>
    private int Nearest(int at, PassageOrder from, int row)
    {
        var citation = _citations[_sorted[at]]!;
        var nearest = _sorted[at];
        var least = long.MaxValue;

        for (; at < _sorted.Length && _citations[_sorted[at]] == citation; at++)
        {
            var distance = Math.Abs((long)_sorted[at] * from.Count - (long)row * Count);
            if (distance >= least) continue;
            least = distance;
            nearest = _sorted[at];
        }

        return nearest;
    }

    private int FirstNotBefore(string citation)
    {
        var low = 0;
        var high = _sorted.Length;
        while (low < high)
        {
            var middle = (low + high) / 2;
            if (Compare(_citations[_sorted[middle]]!, citation, out _) < 0) low = middle + 1;
            else high = middle;
        }

        return low;
    }

    /// <summary>"1.33.1" is the start of "1.33", and "12a" of "12".</summary>
    private static bool StartsWithin(string citation, string whole) =>
        citation.Length > whole.Length
        && citation.StartsWith(whole, StringComparison.Ordinal)
        && (citation[whole.Length] == '.' || (char.IsAsciiDigit(whole[^1]) && !char.IsAsciiDigit(citation[whole.Length])));

    /// <summary>
    /// 1.10 after 1.9, 12b after 12 and before 13, a chapter before its own
    /// sections, and a number before a word.
    /// </summary>
    /// <param name="alike">
    /// Whether the two are numbered alike, so that one can be said to come
    /// before the other. A preface beside a chapter, or a book of epigrams
    /// beside a book of poems, say nothing about each other's place: the order
    /// given for them is only for sorting by.
    /// </param>
    internal static int Compare(string a, string b, out bool alike)
    {
        var i = 0;
        var j = 0;
        var numbered = false; // a number has been read in the part being compared

        while (i < a.Length && j < b.Length)
        {
            if (char.IsAsciiDigit(a[i]) && char.IsAsciiDigit(b[j]))
            {
                var order = CompareNumbers(a, ref i, b, ref j);
                numbered = true;
                if (order == 0) continue;
                alike = true;
                return order;
            }

            if (a[i] == b[j])
            {
                if (a[i] == '.') numbered = false;
                i++;
                j++;
                continue;
            }

            // One part is over where the other goes on: 12 beside 12b.
            if (a[i] == '.' || b[j] == '.')
            {
                alike = numbered;
                return a[i] == '.' ? -1 : 1;
            }

            // The letters after a number are in order, 12b and 12c. Words are not.
            alike = numbered && !char.IsAsciiDigit(a[i]) && !char.IsAsciiDigit(b[j]);
            if (char.IsAsciiDigit(a[i]) != char.IsAsciiDigit(b[j])) return char.IsAsciiDigit(a[i]) ? -1 : 1;
            return a[i].CompareTo(b[j]);
        }

        if (i == a.Length && j == b.Length)
        {
            alike = true;
            return 0;
        }

        alike = numbered || (i < a.Length ? a[i] : b[j]) == '.';
        return i == a.Length ? -1 : 1;
    }

    /// <summary>By length and then by digit, which no number is too long for.</summary>
    private static int CompareNumbers(string a, ref int i, string b, ref int j)
    {
        var x = Number(a, ref i);
        var y = Number(b, ref j);
        return x.Length != y.Length ? x.Length.CompareTo(y.Length) : x.SequenceCompareTo(y);

        static ReadOnlySpan<char> Number(string text, ref int at)
        {
            var start = at;
            while (at < text.Length && char.IsAsciiDigit(text[at])) at++;
            return text.AsSpan(start, at - start).TrimStart('0');
        }
    }

    private static bool IsLabelKind(TextNode node) =>
        !string.IsNullOrWhiteSpace(node.NodeKind)
        && !string.Equals(node.NodeKind, TextNodeKinds.Line, StringComparison.OrdinalIgnoreCase);
}
