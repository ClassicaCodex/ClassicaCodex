using System.Reflection;
using Avalonia;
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
        scroller.Offset += new Vector(0, 12);
        await Screens.Settle(6);
        Assert.Equal((325, 10), (greek.TopIndex, english.TopIndex));

        // Into another section, and the Greek is at its first line.
        english.ScrollToTop(4);
        await Screens.Settle(6);
        Assert.Equal((120, 4), (greek.TopIndex, english.TopIndex));

        window.Close();
    }

    /// <summary>
    /// Reopening the app, Back and a search result all go to a passage without
    /// the reader choosing it in the page. Only the page it was in had it
    /// marked, and after a jump within a work the other still had the passage
    /// chosen before.
    /// </summary>
    [AvaloniaFact]
    public async Task A_jump_marks_the_passage_in_both_pages()
    {
        var (window, greek, english) = await ShownAsync();

        GoTo(window, greek, 314);
        await Screens.Settle(6);
        Assert.Equal((314, 10), (greek.SelectedIndex, english.SelectedIndex));

        GoTo(window, english, 4);
        await Screens.Settle(6);
        Assert.Equal((120, 4), (greek.SelectedIndex, english.SelectedIndex));

        window.Close();
    }

    /// <summary>
    /// A jump leaves two lines above the passage. At the first line of a
    /// section those are in the section before, which fills a small page, so
    /// the one marked was below its edge.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(832, 420)]
    [InlineData(1360, 860)]
    public async Task The_passage_marked_in_the_other_page_is_on_screen(double width, double height)
    {
        var (window, greek, english) = await ShownAsync(width, height);

        foreach (var section in new[] { 10, 3, 14, 4, 9 })
        {
            GoTo(window, greek, section * 30);
            await Screens.Settle(6);

            Assert.Equal((section * 30, section), (greek.SelectedIndex, english.SelectedIndex));
            Assert.True(Shows(greek, section * 30), $"line {section * 30 + 1} is off the page");
            Assert.True(Shows(english, section), $"section {section} is off the page, which is at {english.TopIndex}");
        }

        window.Close();
    }

    /// <summary>
    /// Back goes to the passage the reader was at, which is the one they went
    /// to and not the one marked to go with it. Taking the original's first
    /// put a second stop in the history for every jump into a translation.
    /// </summary>
    [AvaloniaFact]
    public async Task The_place_to_go_back_to_is_in_the_page_the_passage_was_chosen_in()
    {
        var (window, greek, english) = await ShownAsync();
        typeof(MainWindow).GetField("_openWork", Private)!.SetValue(window, new Work { WorkId = 7, Title = "Iliad" });

        GoTo(window, english, 4);
        Assert.Equal((7, english.NodeAt(4)!.TextNodeId), Position());

        GoTo(window, greek, 314);
        Assert.Equal((7, greek.NodeAt(314)!.TextNodeId), Position());

        english.List.SelectedIndex = 2;
        Assert.Equal((7, english.NodeAt(2)!.TextNodeId), Position());

        window.Close();

        (int, long?)? Position() => ((int, long?)?)typeof(MainWindow).GetMethod("CurrentPosition", Private)!.Invoke(window, null);
    }

    [AvaloniaFact]
    public async Task A_jump_leaves_the_other_page_alone_when_they_are_not_linked()
    {
        var (window, greek, english) = await ShownAsync();
        english.SelectOnly(2);
        typeof(MainWindow).GetField("_panesLinked", Private)!.SetValue(window, false);

        GoTo(window, greek, 314);
        await Screens.Settle(6);

        Assert.Equal((314, 2), (greek.SelectedIndex, english.SelectedIndex));
        Assert.Equal(0, english.TopIndex);
        window.Close();
    }

    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

    private static async Task<(MainWindow Window, ReaderPane Greek, ReaderPane English)> ShownAsync(double width = 1360, double height = 860)
    {
        var window = new MainWindow { Width = width, Height = height };
        window.Show();
        await Screens.Settle(4);
        var (greek, english) = Pages(window);
        ((Control)greek.Parent!).IsVisible = true;
        greek.Fill(new Edition { EditionId = 1, Language = "grc" }, Greek(), new());
        english.Fill(new Edition { EditionId = 2, Language = "eng" }, English(), new());
        await Screens.Settle(4);
        return (window, greek, english);
    }

    /// <summary>Goes to a passage as a search result does, and as the app does when it reopens.</summary>
    private static void GoTo(MainWindow window, ReaderPane page, int row) =>
        Assert.Equal(true, typeof(MainWindow).GetMethod("SelectByTextNodeId", Private)!.Invoke(window, [page, page.NodeAt(row)!.TextNodeId]));

    private static bool Shows(ReaderPane page, int row)
    {
        var scroller = page.List.GetVisualDescendants().OfType<ScrollViewer>().First();
        return page.List.ContainerFromIndex(row) is { } drawn
            && drawn.TranslatePoint(new Point(0, 0), scroller) is { } at
            && at.Y < scroller.Viewport.Height - 10 && at.Y + drawn.Bounds.Height > 10;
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
