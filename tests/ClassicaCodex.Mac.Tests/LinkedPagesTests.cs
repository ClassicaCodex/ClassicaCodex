using System.Reflection;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Mac.Shell;
using ClassicaCodex.UI;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// What the main window does to one page when the reader scrolls the other or
/// chooses a line in it. The two pages are Greek numbered by line beside
/// English in sections of thirty, as Murray's Iliad is.
/// </summary>
public class LinkedPagesTests
{
    /// <summary>Row for row, choosing line 9 chose the ninth section, which is line 285.</summary>
    [AvaloniaTheory]
    [InlineData(9, 0)]
    [InlineData(31, 1)]
    [InlineData(600, 19)]
    public void Choosing_a_line_chooses_the_section_it_is_in(int line, int section)
    {
        var (greek, english) = MainWindowPages();

        greek.List.SelectedIndex = line - 1;

        Assert.Equal(section, english.SelectedIndex);
        Assert.Equal(line - 1, greek.SelectedIndex);
    }

    [AvaloniaFact]
    public void Choosing_a_section_chooses_its_first_line()
    {
        var (greek, english) = MainWindowPages();

        english.List.SelectedIndex = 3;

        Assert.Equal("1.91", greek.SelectedNode!.CitationRef[^4..]);
    }

    /// <summary>
    /// The two pages on screen together, each scrolled in turn. A section of
    /// the English is thirty lines of the Greek, so most scrolling within one
    /// must leave the other page alone: nudging the English sent the Greek
    /// back to the section's first line.
    /// </summary>
    [AvaloniaFact]
    public async Task Side_by_side_each_page_follows_the_other_by_citation()
    {
        var window = new MainWindow { Width = 1360, Height = 860 };
        window.Show();
        await Screens.Settle(4);
        var (greek, english) = Pages(window);
        ((Control)greek.Parent!).IsVisible = true;
        greek.Fill(new Edition { EditionId = 1, Language = "grc" }, Greek(), new());
        english.Fill(new Edition { EditionId = 2, Language = "eng" }, English(), new());
        await Screens.Settle(4);
        Assert.True(english.IsEffectivelyVisible);

        greek.ScrollToTop(310);
        await Screens.Settle(6);
        Assert.Equal((310, 10), (greek.TopIndex, english.TopIndex));

        // On within the section, and the English a little, as a finger does it.
        greek.ScrollToTop(325);
        await Screens.Settle(6);
        Assert.Equal((325, 10), (greek.TopIndex, english.TopIndex));

        var scroller = english.List.GetVisualDescendants().OfType<ScrollViewer>().First();
        scroller.Offset += new Avalonia.Vector(0, 12);
        await Screens.Settle(6);
        Assert.Equal((325, 10), (greek.TopIndex, english.TopIndex));

        // Into another section, and the Greek is at its first line.
        english.ScrollToTop(4);
        await Screens.Settle(6);
        Assert.Equal((120, 4), (greek.TopIndex, english.TopIndex));

        window.Close();
    }

    /// <summary>The main window's own two pages, so that a choice in one is passed on as the app passes it.</summary>
    private static (ReaderPane Greek, ReaderPane English) MainWindowPages()
    {
        Assert.True(PaneSyncSettings.Enabled);

        var (greek, english) = Pages(new MainWindow());
        greek.Fill(new Edition { EditionId = 1, Language = "grc" }, Greek(), new());
        english.Fill(new Edition { EditionId = 2, Language = "eng" }, English(), new());
        return (greek, english);
    }

    private static (ReaderPane Greek, ReaderPane English) Pages(MainWindow window)
    {
        return (Page("_originalPane"), Page("_translationPane"));

        ReaderPane Page(string field) =>
            (ReaderPane)typeof(MainWindow).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(window)!;
    }

    private static List<TextNode> Greek() => Enumerable.Range(1, 600)
        .Select(line => Node(line, $"perseus-grc2.1.{line}", "μῆνιν ἄειδε θεὰ Πηληϊάδεω Ἀχιλῆος"))
        .ToList();

    private static List<TextNode> English() => Enumerable.Range(0, 20)
        .Select(section => Node(9000 + section, $"perseus-eng3.1.{section * 30 + 1}.1",
            string.Join(" ", Enumerable.Repeat("The wrath sing, goddess, of Peleus' son, Achilles", 14 + section % 5))))
        .ToList();

    private static TextNode Node(int id, string reference, string text) => new()
    {
        TextNodeId = id,
        CitationRef = $"urn:cts:greekLit:tlg0012.tlg001.{reference}",
        NodeKind = TextNodeKinds.Line,
        Text = text
    };
}
