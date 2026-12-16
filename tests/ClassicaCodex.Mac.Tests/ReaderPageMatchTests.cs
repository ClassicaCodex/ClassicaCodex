using ClassicaCodex.Core.Models;
using ClassicaCodex.Mac.Shell;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Which passage of one reader page goes with a passage of the other. The
/// citations are the library's own.
/// </summary>
public class ReaderPageMatchTests
{
    private static readonly List<TextNode> CritoGreek = Nodes("tlg0059.tlg003.perseus-grc2",
        ("head", "head"),
        ("43.speaker1", "speaker"), ("43.1", "line"),
        ("43.speaker2", "speaker"), ("43.2", "line"),
        ("43.speaker3", "speaker"), ("43.3", "line"),
        ("44.speaker1", "speaker"), ("44.1", "line"),
        ("44.speaker2", "speaker"), ("44.2", "line"));

    private static readonly List<TextNode> CritoEnglish = Nodes("tlg0059.tlg003.perseus-eng2",
        ("43.speaker1", "speaker"), ("43.1", "line"),
        ("43.speaker2", "speaker"), ("43.2", "line"),
        ("43.speaker3", "speaker"), ("43.3", "line"),
        ("44.speaker1", "speaker"), ("44.1", "line"),
        ("44.speaker2", "speaker"), ("44.2", "line"));

    private static readonly List<TextNode> AmoresLatin = Nodes("phi0959.phi001.perseus-lat2",
        ("head", "head"), ("1.head", "head"), ("1.ep.head", "head"),
        ("1.ep.1", "line"), ("1.ep.2", "line"),
        ("1.1.head", "head"), ("1.1.1", "line"), ("1.1.2", "line"), ("1.1.3", "line"));

    private static readonly List<TextNode> AmoresEnglish = Nodes("phi0959.phi001.perseus-eng2",
        ("1.ep.1", "line"),
        ("1.1.head", "head"), ("1.1.1", "line"), ("1.1.2", "line"), ("1.1.3", "line"));

    /// <summary>
    /// The title at the top of the Greek matched nothing in the translation,
    /// which stayed wherever it had last been read - halfway down, often.
    /// </summary>
    [Fact]
    public void The_top_of_one_page_opens_the_top_of_the_other()
    {
        Assert.Equal(0, ReaderPageMatch.RowShowing(CritoGreek, 0, CritoEnglish));
        Assert.Equal(0, ReaderPageMatch.RowShowing(CritoEnglish, 0, CritoGreek));

        // Ovid's headings, "1.head" among them, read as a section that sorts
        // after "1.ep" and ended the search before the epigram.
        Assert.Equal(0, ReaderPageMatch.RowShowing(AmoresEnglish, 0, AmoresLatin));
        Assert.Equal(0, ReaderPageMatch.RowShowing(AmoresLatin, 0, AmoresEnglish));
    }

    [Fact]
    public void A_passage_opens_with_its_speaker_or_heading_above_it()
    {
        // 44.1 in the Greek, with Crito's name above it in the English.
        Assert.Equal(6, ReaderPageMatch.RowShowing(CritoGreek, 8, CritoEnglish));

        // A speaker's name at the top stands for the speech it heads.
        Assert.Equal(6, ReaderPageMatch.RowShowing(CritoGreek, 7, CritoEnglish));

        // Elegy 1.1, with its heading; and its second line, on its own.
        Assert.Equal(5, ReaderPageMatch.RowShowing(AmoresEnglish, 2, AmoresLatin));
        Assert.Equal(3, ReaderPageMatch.RowShowing(AmoresLatin, 7, AmoresEnglish));
    }

    /// <summary>
    /// The Iliad's lines beside Murray's sections, which carry a third number.
    /// Line 33 opened the section before it, and line 1, at the top of the
    /// Greek, matched nothing.
    /// </summary>
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    public void A_line_opens_the_section_that_starts_with_it(int line, int section)
    {
        var greek = Nodes("tlg0012.tlg001.perseus-grc2", ("1.1", "line"), ("1.32", "line"), ("1.33", "line"), ("1.34", "line"));
        var english = Nodes("tlg0012.tlg001.perseus-eng3", ("1.1.1", "line"), ("1.33.1", "line"), ("1.53.1", "line"));

        Assert.Equal(section, ReaderPageMatch.RowShowing(greek, line, english));
        Assert.Equal(section, ReaderPageMatch.RowHolding(greek, line, english));

        // And back again, each section to the line it starts at.
        Assert.Equal(0, ReaderPageMatch.RowShowing(english, 0, greek));
        Assert.Equal(2, ReaderPageMatch.RowShowing(english, 1, greek));
    }

    /// <summary>A selection is the passage alone, where an opened page starts at the name above it.</summary>
    [Fact]
    public void A_selection_is_the_passage_without_the_labels_above_it()
    {
        Assert.Equal(7, ReaderPageMatch.RowHolding(CritoGreek, 8, CritoEnglish));
        Assert.Equal(7, ReaderPageMatch.RowHolding(CritoGreek, 7, CritoEnglish));
        Assert.Equal(6, ReaderPageMatch.RowHolding(AmoresEnglish, 2, AmoresLatin));
        Assert.Equal(-1, ReaderPageMatch.RowHolding(CritoGreek, -1, CritoEnglish));
    }

    [Fact]
    public void Pages_numbered_differently_leave_the_other_where_it_is()
    {
        var unnumbered = Nodes("x.y.z-eng1", ("preface", "line"), ("intro", "line"));

        Assert.Equal(-1, ReaderPageMatch.RowShowing(CritoGreek, 2, unnumbered));
        Assert.Equal(-1, ReaderPageMatch.RowShowing(CritoGreek, -1, CritoEnglish));
    }

    /// <summary>
    /// Ammianus in Latin has a heading over every chapter and Rolfe's English
    /// has none, so chapter 10 was ten rows further on in the one. A search
    /// result opened with the translation ten passages past it.
    /// </summary>
    [Fact]
    public void Headings_only_one_page_has_do_not_put_the_other_out()
    {
        var latin = Nodes("stoa0023.stoa001.perseus-lat2",
            ("14.1.head", "head"), ("14.1.1.1", "line"), ("14.2.head", "head"), ("14.2.1.1", "line"),
            ("14.3.head", "head"), ("14.3.1.1", "line"), ("14.3.2.1", "line"));
        var english = Nodes("stoa0023.stoa001.perseus-eng2",
            ("14.1.1.1", "line"), ("14.2.1.1", "line"), ("14.3.1.1", "line"), ("14.3.2.1", "line"));

        Assert.Equal(2, ReaderPageMatch.RowShowing(latin, 5, english));
        Assert.Equal(4, ReaderPageMatch.RowShowing(english, 2, latin));
    }

    /// <summary>
    /// Verse has lines 12b and 49c. Read as words they could not be placed
    /// beside 12 and 49, and sent the other page back up the play.
    /// </summary>
    [Fact]
    public void A_lettered_line_comes_after_the_line_it_is_numbered_from()
    {
        var greek = Nodes("tlg0019.tlg006.perseus-grc2", ("12", "line"), ("12b", "line"), ("12c", "line"), ("13", "line"), ("14", "line"));
        var english = Nodes("tlg0019.tlg006.perseus-eng2", ("9", "line"), ("12", "line"), ("12b", "line"), ("14", "line"));

        Assert.Equal(new[] { 1, 2, 2, 2, 3 }, Enumerable.Range(0, 5).Select(row => ReaderPageMatch.RowHolding(greek, row, english)));

        // And a line whose translation has only its lettered halves.
        var halves = Nodes("tlg0019.tlg006.perseus-eng2", ("11", "line"), ("13a", "line"), ("13b", "line"));
        Assert.Equal(1, ReaderPageMatch.RowHolding(greek, 3, halves));
    }

    /// <summary>Line 1204 of the Agamemnon is printed before line 1203.</summary>
    [Fact]
    public void Lines_an_editor_has_moved_are_found_where_they_were_put()
    {
        var greek = Nodes("tlg0085.tlg005.perseus-grc2", ("1202", "line"), ("1203", "line"), ("1204", "line"), ("1205", "line"));
        var moved = Nodes("tlg0085.tlg005.perseus-eng3", ("1202", "line"), ("1204", "line"), ("1203", "line"), ("1205", "line"));

        Assert.Equal(new[] { 0, 2, 1, 3 }, Enumerable.Range(0, 4).Select(row => ReaderPageMatch.RowHolding(greek, row, moved)));
    }

    /// <summary>
    /// A bilingual inscription numbers its Aramaic from 1 again, and the
    /// editions of it are built row for row. The citation alone would send the
    /// second line 1 to the first.
    /// </summary>
    [Fact]
    public void A_number_used_twice_means_the_one_in_the_same_place()
    {
        var signs = Nodes("oracc.q003622.cuneiform-akk1", ("1", "line"), ("2", "line"), ("1", "line"), ("2", "line"), ("3", "line"));
        var english = Nodes("oracc.q003622.english-eng1", ("1", "line"), ("2", "line"), ("1", "line"), ("2", "line"), ("3", "line"));
        Assert.Equal(Enumerable.Range(0, 5), Enumerable.Range(0, 5).Select(row => ReaderPageMatch.RowHolding(signs, row, english)));

        // Not quite row for row: the nearer of the two.
        var headed = Nodes("oracc.q003622.headed-eng1",
            ("head", "head"), ("1", "line"), ("2", "line"), ("head2", "head"), ("1", "line"), ("2", "line"), ("3", "line"));
        Assert.Equal(new[] { 1, 2, 4, 5, 6 }, Enumerable.Range(0, 5).Select(row => ReaderPageMatch.RowHolding(signs, row, headed)));
    }

    /// <summary>
    /// Catullus 1.1 is "lyrics.1.1" in the Latin and "1.1" in the English, and
    /// Andocides has the names on the other side.
    /// </summary>
    [Fact]
    public void A_name_before_the_numbers_is_left_off_when_the_other_page_has_none()
    {
        var latin = Nodes("phi0472.phi001.perseus-lat2",
            ("lyrics.1.1", "line"), ("lyrics.1.2", "line"), ("lyrics.2.1", "line"), ("elegies.65.1", "line"));
        var english = Nodes("phi0472.phi001.perseus-eng3",
            ("1.head", "head"), ("1.1", "line"), ("1.2", "line"), ("2.head", "head"), ("2.1", "line"), ("65.1", "line"));

        Assert.Equal(3, ReaderPageMatch.RowShowing(latin, 2, english));
        Assert.Equal(5, ReaderPageMatch.RowHolding(latin, 3, english));
        Assert.Equal(2, ReaderPageMatch.RowHolding(english, 4, latin));

        // "priora.1.2" is chapter 2 of book 1, and "1.1.2.1" is as well. With the
        // name left off, the first would be found in book 2.
        var one = Nodes("tlg0086.tlg001.1st1K-grc1", ("priora.1.2", "line"), ("priora.2.1", "line"));
        var other = Nodes("tlg0086.tlg001.1st1K-grc2", ("1.1.2.1", "line"), ("1.2.1.1", "line"));
        Assert.Equal(-1, ReaderPageMatch.RowHolding(one, 0, other));
    }

    /// <summary>Conybeare's sections of the Testament of Solomon are not McCown's chapters.</summary>
    [Fact]
    public void Two_numberings_with_nothing_in_common_are_not_matched()
    {
        var greek = Nodes("testament-of-solomon:mccown", ("1.0", "line"), ("1.1", "line"), ("1.2", "line"));
        var english = Nodes("testament-of-solomon:conybeare", ("§1", "line"), ("§2", "line"), ("§3", "line"));

        Assert.Equal(-1, ReaderPageMatch.RowShowing(greek, 1, english));
        Assert.Equal(-1, ReaderPageMatch.RowHolding(english, 1, greek));
    }

    /// <summary>A cast list, or a first book nobody translated, opens the other page at what comes next.</summary>
    [Fact]
    public void Passages_only_one_page_has_are_passed_over()
    {
        var latin = Nodes("phi0119.phi012.perseus-lat2", ("1.1.speaker1", "speaker"), ("1.1.1", "line"), ("1.1.2", "line"));
        var english = Nodes("phi0119.phi012.perseus-eng2", ("front.cast", "line"), ("front.scene", "line"), ("1.1.speaker1", "speaker"), ("1.1.1", "line"));

        Assert.Equal(0, ReaderPageMatch.RowShowing(english, 0, latin));
        Assert.Equal(-1, ReaderPageMatch.RowHolding(english, 0, latin));
    }

    private static List<TextNode> Nodes(string edition, params (string Reference, string Kind)[] rows) =>
        rows.Select((row, i) => new TextNode
        {
            TextNodeId = i + 1,
            CitationRef = $"urn:cts:greekLit:{edition}.{row.Reference}",
            NodeKind = row.Kind,
            Text = row.Reference
        }).ToList();
}
