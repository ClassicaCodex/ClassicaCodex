using ClassicaCodex.Core.Models;
using ClassicaCodex.Mac.Shell;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Where the other reader page opens on a phone, which shows one page at a
/// time. The citations are the library's own, Plato's and Ovid's.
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

    private static List<TextNode> Nodes(string edition, params (string Reference, string Kind)[] rows) =>
        rows.Select((row, i) => new TextNode
        {
            TextNodeId = i + 1,
            CitationRef = $"urn:cts:greekLit:{edition}.{row.Reference}",
            NodeKind = row.Kind,
            Text = row.Reference
        }).ToList();
}
