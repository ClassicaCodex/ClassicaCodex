using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Mac.Shell;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Going straight to a passage far from the one on screen, as a search result
/// does. The list guesses the height of every passage it has not drawn, so
/// these are texts whose passages are nothing like the same height.
/// </summary>
public class ReaderJumpTests
{
    private const int Passages = 3000;

    private static async Task<(Window, ReaderPane)> OpenAsync(double height, Func<int, int> sentences)
    {
        var pane = new ReaderPane(PaneRole.Original);
        var window = new Window { Width = 400, Height = height, Content = pane };
        window.Show();
        await Screens.Settle(2);

        var nodes = Enumerable.Range(0, Passages).Select(i => new TextNode
        {
            TextNodeId = i + 1,
            CitationRef = $"1.{i + 1}",
            NodeKind = "line",
            Text = string.Join(' ', Enumerable.Repeat("Sing, goddess, the wrath.", sentences(i)))
        }).ToList();

        pane.Fill(new Edition { EditionId = 1, Language = "eng" }, nodes, new());
        await Screens.Settle(4);
        return (window, pane);
    }

    private static Func<int, int> Uneven()
    {
        var random = new Random(3);
        var lengths = Enumerable.Range(0, Passages).Select(_ => random.Next(1, 60)).ToArray();
        return i => lengths[i];
    }

    /// <summary>Long passages first and short ones last, as in Ammianus' later books.</summary>
    private static int Shrinking(int i) => Math.Max(1, 60 - i / 30);

    [AvaloniaTheory]
    [InlineData(260, false)]
    [InlineData(760, false)]
    [InlineData(260, true)]
    [InlineData(760, true)]
    public async Task A_jump_ends_at_the_passage_however_uneven_the_text(double height, bool shrinking)
    {
        var (window, pane) = await OpenAsync(height, shrinking ? Shrinking : Uneven());
        var random = new Random(11);
        var missed = new List<string>();

        for (var jump = 0; jump < 40; jump++)
        {
            // Not the last screenful, which cannot be scrolled to the top.
            var target = random.Next(Passages - 60);
            var from = pane.TopIndex;

            // As a search result does: the passage is selected, then shown.
            pane.SelectOnly(target);
            await Screens.Settle(1);
            pane.ScrollToTop(target);
            await Screens.Settle(1);

            if (pane.TopIndex != target) missed.Add($"{from} to {target} ended at {pane.TopIndex}");
        }

        window.Close();
        Assert.Empty(missed);
    }

    /// <summary>
    /// The line chosen last, scrolled away from, then gone to again: the same
    /// search result clicked twice. The list keeps that row wherever the page
    /// is, at a place it has guessed, and the page was measured from there.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(260)]
    [InlineData(760)]
    public async Task A_jump_back_to_the_chosen_passage_finds_it(double height)
    {
        var (window, pane) = await OpenAsync(height, Uneven());
        var random = new Random(7);
        var missed = new List<string>();

        for (var jump = 0; jump < 25; jump++)
        {
            var chosen = random.Next(Passages - 60);
            pane.ScrollToTop(chosen);
            await Screens.Settle(1);
            pane.List.SelectedIndex = chosen;
            pane.List.ContainerFromIndex(chosen)!.Focus();
            await Screens.Settle(1);

            var away = random.Next(Passages - 60);
            pane.ScrollToTop(away);
            await Screens.Settle(1);
            if (pane.TopIndex != away) missed.Add($"{chosen} to {away} ended at {pane.TopIndex}");

            pane.ScrollToTop(chosen);
            await Screens.Settle(1);
            if (pane.TopIndex != chosen) missed.Add($"{away} back to {chosen} ended at {pane.TopIndex}");
        }

        window.Close();
        Assert.Empty(missed);
    }

    /// <summary>
    /// Both pages of the reader, linked, with a search result opened in either.
    /// Each page moved the other while it was still on its way, and that moved
    /// it again: on a small screen a third of the jumps in Ammianus ended
    /// somewhere else.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(832, 420)]
    [InlineData(1360, 860)]
    public async Task With_two_linked_pages_both_end_where_the_jump_was_going(double width, double height)
    {
        var window = new MainWindow { Width = width, Height = height };
        window.Show();
        await Screens.Settle(4);
        var pages = window.GetVisualDescendants().OfType<ReaderPane>().ToArray();
        ((Control)pages[0].Parent!).IsVisible = true;

        var lengths = new Random(3);
        for (var page = 0; page < 2; page++)
        {
            var first = page * Passages + 1;
            pages[page].Fill(new Edition { EditionId = page + 1, Language = page == 0 ? "lat" : "eng" }, Enumerable.Range(0, Passages).Select(i => new TextNode
            {
                TextNodeId = first + i,
                CitationRef = $"1.{i + 1}",
                NodeKind = "line",
                Text = string.Join(' ', Enumerable.Repeat("Sing, goddess, the wrath.", lengths.Next(1, 60)))
            }).ToList(), new());
        }
        await Screens.Settle(4);

        var go = typeof(MainWindow).GetMethod("SelectByTextNodeId", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic)!;
        var random = new Random(11);
        var missed = new List<string>();
        for (var jump = 0; jump < 40; jump++)
        {
            var target = random.Next(Passages - 60);
            var page = pages[jump % 2];
            var other = pages[1 - jump % 2];
            Assert.Equal(true, go.Invoke(window, [page, page.NodeAt(target)!.TextNodeId]));
            await Screens.Settle(3);

            // The page jumped in shows the passage, a little below the top, and
            // the other starts where that one does, or as much further on as
            // it has to for the passage to be on it as well.
            if (!Shows(page, target) || !Shows(other, target) || other.TopIndex < page.TopIndex || other.TopIndex > target)
                missed.Add($"to {target}, pages at {pages[0].TopIndex} and {pages[1].TopIndex}");
        }

        window.Close();
        Assert.Empty(missed);
    }

    private static bool Shows(ReaderPane pane, int index)
    {
        var scroller = pane.List.GetVisualDescendants().OfType<ScrollViewer>().First();
        var row = pane.List.GetRealizedContainers().FirstOrDefault(c => pane.List.IndexFromContainer(c) == index);
        return row?.TranslatePoint(new Point(0, 0), scroller) is { } at && at.Y < scroller.Viewport.Height && at.Y + row.Bounds.Height > 0;
    }

    [AvaloniaFact]
    public async Task A_jump_draws_about_a_page_and_not_the_passages_between()
    {
        var (window, pane) = await OpenAsync(760, Uneven());
        var random = new Random(5);
        var drawn = 0;
        var most = 0;
        pane.List.ContainerPrepared += (_, _) => drawn++;

        for (var jump = 0; jump < 30; jump++)
        {
            var target = random.Next(Passages - 60);
            drawn = 0;
            pane.SelectOnly(target);
            await Screens.Settle(1);
            pane.ScrollToTop(target);
            await Screens.Settle(1);
            most = Math.Max(most, drawn);
        }

        window.Close();
        Assert.True(most < 150, $"one jump drew {most} passages");
    }

    [AvaloniaFact]
    public async Task The_other_page_is_told_once_where_a_jump_ended()
    {
        var (window, pane) = await OpenAsync(260, Uneven());
        var told = new List<int>();
        pane.TopChanged += p => told.Add(p.TopIndex);

        pane.ScrollToTop(2000);

        Assert.Equal([2000], told);
        window.Close();
    }

    [AvaloniaFact]
    public async Task The_arrow_keys_still_scroll_the_page_to_the_passage_they_choose()
    {
        var (window, pane) = await OpenAsync(260, _ => 1);
        pane.SelectOnly(0);
        await Screens.Settle(1);
        Assert.True(pane.List.ContainerFromIndex(0)!.Focus());

        for (var press = 0; press < 30; press++)
        {
            window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            await Screens.Settle(1);
        }

        var scroller = pane.List.GetVisualDescendants().OfType<ScrollViewer>().First();
        var row = pane.List.GetRealizedContainers().Single(c => pane.List.IndexFromContainer(c) == pane.SelectedIndex);
        var top = row.TranslatePoint(new Point(0, 0), scroller)!.Value.Y;

        Assert.Equal(30, pane.SelectedIndex);
        Assert.InRange(top, 0, scroller.Viewport.Height - row.Bounds.Height + 1);
        window.Close();
    }
}
