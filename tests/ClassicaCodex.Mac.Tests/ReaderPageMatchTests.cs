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

    /// <summary>
    /// Butler's Iliad numbers the paragraphs of a section, and all eight of
    /// 9.182 stand beside lines 182 to 333. Every line after the first opened
    /// the last of them, and every paragraph the first of the lines.
    /// </summary>
    [Fact]
    public void A_line_opens_the_paragraph_of_its_section_that_it_is_in()
    {
        var greek = Lines("tlg0012.tlg001.perseus-grc2", Enumerable.Range(182, 12).Select(line => ($"9.{line}", 40)));
        var english = Lines("tlg0012.tlg001.perseus-eng4",
            ("9.182.1", 80), ("9.182.2", 160), ("9.182.3", 80), ("9.182.4", 80), ("9.192.1", 80));

        Assert.Equal(
            new[] { 0, 0, 1, 1, 1, 1, 2, 2, 3, 3, 4, 4 },
            Enumerable.Range(0, 12).Select(row => ReaderPageMatch.RowHolding(greek, row, english)));
        Assert.Equal(
            new[] { 0, 2, 6, 8, 10 },
            Enumerable.Range(0, 5).Select(row => ReaderPageMatch.RowHolding(english, row, greek)));
    }

    /// <summary>
    /// The Aeneid in English numbers its own lines, under the line of the Latin
    /// that each group of them starts at: 1.8.12 is its line 12, and Latin 8.
    /// </summary>
    [Fact]
    public void Verse_translated_in_verse_is_followed_within_a_group_of_lines()
    {
        var latin = Lines("phi0690.phi003.perseus-lat2", Enumerable.Range(1, 11).Select(line => ($"1.{line}", 44)));
        var english = Lines("phi0690.phi003.perseus-eng2",
            Enumerable.Range(1, 11).Select(line => ($"1.1.{line}", 40)).Concat(Enumerable.Range(12, 5).Select(line => ($"1.8.{line}", 40))));

        Assert.Equal("1.1.1", At(latin, "1.1"));
        Assert.Equal("1.1.6", At(latin, "1.4"));
        Assert.Equal("1.1.11", At(latin, "1.7"));
        Assert.Equal("1.8.12", At(latin, "1.8"));
        Assert.Equal("1.8.15", At(latin, "1.10"));

        string At(List<TextNode> from, string line) =>
            english[ReaderPageMatch.RowHolding(from, from.FindIndex(node => node.Text.StartsWith(line + " ")), english)].Text.Split(' ')[0];
    }

    /// <summary>
    /// The odes of a tragedy are numbered, and the lines in them with the rest
    /// of the play, so "2.13" is line 13. The translation numbers one line in
    /// five. One line down from the top, the English went to the second ode.
    /// </summary>
    [Fact]
    public void A_line_is_not_taken_for_the_ode_of_the_same_number()
    {
        var greek = Lines("tlg0006.tlg011.perseus-grc2",
            Enumerable.Range(1, 8).Select(line => ($"{line}", 40))
                .Concat(Enumerable.Range(9, 4).Select(line => ($"1.{line}", 30)))
                .Concat(Enumerable.Range(13, 4).Select(line => ($"2.{line}", 30)))
                .Concat(Enumerable.Range(17, 4).Select(line => ($"{line}", 40))));
        var english = Lines("tlg0006.tlg011.perseus-eng2",
            ("1", 160), ("5", 160), ("1.9", 60), ("1.11", 60), ("2.13", 60), ("2.15", 60), ("17", 160));

        Assert.Equal(
            new[] { 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 6, 6 },
            Enumerable.Range(0, 20).Select(row => ReaderPageMatch.RowHolding(greek, row, english)));
        Assert.Equal(
            new[] { 0, 4, 8, 10, 12, 14, 16 },
            Enumerable.Range(0, 7).Select(row => ReaderPageMatch.RowHolding(english, row, greek)));
    }

    /// <summary>
    /// Golding's Metamorphoses ends with its dedication, numbered 1.1 on as
    /// Ovid's first book is. Line 1.5 of the Latin opened the dedication.
    /// </summary>
    [Fact]
    public void Lines_numbered_the_same_after_the_poem_are_not_the_poem()
    {
        var latin = Lines("phi0959.phi006.perseus-lat2",
            Enumerable.Range(1, 8).Select(line => ($"1.{line}", 40)).Concat(Enumerable.Range(1, 20).Select(line => ($"2.{line}", 40))));
        var english = Lines("phi0959.phi006.perseus-eng4",
            Enumerable.Range(1, 4).Select(line => ($"1.1.{line}", 40))
                .Concat(Enumerable.Range(5, 4).Select(line => ($"1.5.{line}", 40)))
                .Concat(Enumerable.Range(1, 20).Select(line => ($"2.1.{line}", 40)))
                .Concat(Enumerable.Range(1, 8).Select(line => ($"1.{line}", 40))));

        Assert.Equal(Enumerable.Range(0, 28), Enumerable.Range(0, 28).Select(row => ReaderPageMatch.RowHolding(latin, row, english)));
        Assert.Equal(Enumerable.Range(0, 28), Enumerable.Range(0, 28).Select(row => ReaderPageMatch.RowHolding(english, row, latin)));
        Assert.Equal(-1, ReaderPageMatch.RowHolding(english, 30, latin));
    }

    /// <summary>
    /// Livy is in two files, and the second starts at book 31. Beside the
    /// first, all of it opened the end of book 30.
    /// </summary>
    [Fact]
    public void A_part_the_other_edition_has_not_got_leaves_it_where_it_is()
    {
        var first = Nodes("phi0914.phi001.perseus-lat2", ("29.1.1", "line"), ("30.1.1", "line"), ("30.1.2", "line"));
        var second = Nodes("phi0914.phi001.perseus-lat5", ("31.1.1", "line"), ("31.1.2", "line"), ("32.1.1", "line"));

        Assert.Equal(-1, ReaderPageMatch.RowHolding(second, 1, first));
        Assert.Equal(-1, ReaderPageMatch.RowShowing(second, 1, first));
    }

    /// <summary>Lucan's translation letters its lines, "1.1.tr" and then "1.1.tra", which are parts of 1.1 though no number says so.</summary>
    [Fact]
    public void Lines_lettered_within_a_section_are_in_it()
    {
        var latin = Lines("phi0917.phi001.perseus-lat2", ("1.1", 40), ("1.2", 40), ("1.3", 40), ("2.1", 40));
        var english = Lines("phi0917.phi001.perseus-eng2", ("1.1.tr", 40), ("1.1.tra", 40), ("1.1.trb", 40), ("2.1.tr", 40));

        Assert.Equal(Enumerable.Range(0, 4), Enumerable.Range(0, 4).Select(row => ReaderPageMatch.RowHolding(latin, row, english)));
        Assert.Equal(Enumerable.Range(0, 4), Enumerable.Range(0, 4).Select(row => ReaderPageMatch.RowHolding(english, row, latin)));
    }

    /// <summary>Passages with a set length of text, for what goes by how much there is.</summary>
    private static List<TextNode> Lines(string edition, params IEnumerable<(string Reference, int Length)> rows) =>
        rows.Select((row, i) => new TextNode
        {
            TextNodeId = i + 1,
            CitationRef = $"urn:cts:greekLit:{edition}.{row.Reference}",
            NodeKind = "line",
            Text = (row.Reference + " ").PadRight(row.Length - 1, 'x')
        }).ToList();

    private static List<TextNode> Nodes(string edition, params (string Reference, string Kind)[] rows) =>
        rows.Select((row, i) => new TextNode
        {
            TextNodeId = i + 1,
            CitationRef = $"urn:cts:greekLit:{edition}.{row.Reference}",
            NodeKind = row.Kind,
            Text = row.Reference
        }).ToList();
}
