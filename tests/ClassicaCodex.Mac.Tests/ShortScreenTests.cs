using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Core.Reactions;
using ClassicaCodex.iOS;
using ClassicaCodex.Mac.Features.Reactions;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Dialogs on a screen shorter than they are: a phone held sideways, which has
/// about 400 points of height for one, or under 200 with the keyboard up. What
/// did not fit was cut off, and that was the buttons, so a dialog with no other
/// way out could not be left.
/// </summary>
public class ShortScreenTests
{
    /// <summary>
    /// "What am I reading?", whose text asks for 470 points to itself. Its OK
    /// was below the edge, and dragging the page only moved the text.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(420)]
    [InlineData(300)]
    [InlineData(180)]
    public async Task The_explanation_of_the_reactions_keeps_its_button_on_a_short_screen(double height)
    {
        var sheet = ReactionsWindow.BuildExplanationSheet();
        var content = (Control)sheet.Content!;
        sheet.Content = null;
        var window = new Window { Width = 560, Height = height, Content = content };
        window.Show();
        await Screens.Settle(3);

        var ok = Named(window, "OK");
        Assert.InRange(BottomOf(ok, window), ok.Bounds.Height, height);
        Assert.True(window.GetVisualDescendants().OfType<ScrollViewer>().First().Viewport.Height > 20);
        Screens.Save(window, $"reactions-explanation-{height}");
        window.Close();
    }

    [AvaloniaFact]
    public async Task A_dialog_taller_than_the_screen_scrolls_to_its_last_button()
    {
        var (window, card) = await OpenAsync(Stack(paragraphs: 12, Button("OK")), 360);

        Assert.True(card.Extent.Height > card.Viewport.Height + 20, "the dialog cannot be scrolled");
        card.ScrollToEnd();
        await Screens.Settle(3);

        var ok = Named(window, "OK");
        Assert.InRange(BottomOf(ok, card), ok.Bounds.Height, card.Bounds.Height);
        Assert.True(card.Bounds.Height <= 360);
        window.Close();
    }

    /// <summary>A dialog may give its margin to something inside its outermost panel.</summary>
    [AvaloniaFact]
    public async Task A_scrolled_dialog_keeps_the_margin_below_its_last_button()
    {
        var stack = Stack(paragraphs: 12, Button("OK"));
        stack.Margin = new Thickness(18, 18, 18, 20);
        var (window, card) = await OpenAsync(new DockPanel { Children = { new Border { Padding = new Thickness(0, 0, 0, 6), Child = stack } } }, 360);

        card.ScrollToEnd();
        await Screens.Settle(3);

        Assert.Equal(card.Bounds.Height - 26, BottomOf(Named(window, "OK"), card), 1.5);
        window.Close();
    }

    [AvaloniaFact]
    public async Task A_dialog_that_fits_is_as_tall_as_it_was_and_does_not_scroll()
    {
        var (window, card) = await OpenAsync(Stack(paragraphs: 2, Button("OK")), 360);

        Assert.Equal(ScrollBarVisibility.Disabled, card.VerticalScrollBarVisibility);
        Assert.Equal(card.Extent.Height, card.Viewport.Height, 1);
        Assert.InRange(card.Bounds.Height, 60, 300);
        window.Close();
    }

    /// <summary>
    /// A picker's list gives up its height and scrolls by itself. Scrolling the
    /// dialog round it would draw the whole library at once to find its height.
    /// </summary>
    [AvaloniaFact]
    public async Task A_dialog_whose_list_gives_way_is_left_to_it()
    {
        var list = new ListBox { ItemsSource = Enumerable.Range(1, 3000).Select(i => $"Work {i}").ToList() };
        var ok = Button("OK");
        DockPanel.SetDock(ok, Dock.Bottom);
        var (window, card) = await OpenAsync(new DockPanel { Margin = new Thickness(18), Children = { ok, list } }, 300);

        Assert.Equal(ScrollBarVisibility.Disabled, card.VerticalScrollBarVisibility);
        Assert.InRange(BottomOf(ok, card), ok.Bounds.Height, card.Bounds.Height);
        Assert.InRange(list.GetRealizedContainers().Count(), 1, 60);
        window.Close();
    }

    /// <summary>The same picker with more round its list than there is room for, as with the keyboard up.</summary>
    [AvaloniaFact]
    public async Task A_dialog_with_a_list_and_no_room_left_scrolls_without_drawing_all_of_it()
    {
        var list = new ListBox { ItemsSource = Enumerable.Range(1, 3000).Select(i => $"Work {i}").ToList(), MinHeight = 80 };
        var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto"), Margin = new Thickness(18) };
        var top = Stack(paragraphs: 3);
        var ok = Button("OK");
        Grid.SetRow(list, 1);
        Grid.SetRow(ok, 2);
        grid.Children.AddRange([top, list, ok]);
        var (window, card) = await OpenAsync(grid, 180);

        card.ScrollToEnd();
        await Screens.Settle(3);

        Assert.InRange(BottomOf(ok, card), ok.Bounds.Height, card.Bounds.Height);
        Assert.InRange(list.GetRealizedContainers().Count(), 1, 60);
        window.Close();
    }

    [AvaloniaFact]
    public async Task A_dialog_that_grows_past_the_screen_begins_to_scroll()
    {
        var stack = Stack(paragraphs: 2, Button("OK"));
        var (window, card) = await OpenAsync(stack, 300);
        Assert.Equal(ScrollBarVisibility.Disabled, card.VerticalScrollBarVisibility);

        stack.Children.Insert(0, Stack(paragraphs: 12));
        await Screens.Settle(3);
        card.ScrollToEnd();
        await Screens.Settle(3);

        var ok = Named(window, "OK");
        Assert.InRange(BottomOf(ok, card), ok.Bounds.Height, card.Bounds.Height);
        window.Close();
    }

    /// <summary>
    /// The keyboard takes half the screen: the field being typed in stays in
    /// sight, and putting the keyboard away puts the dialog back as it was.
    /// </summary>
    [AvaloniaFact]
    public async Task The_field_being_typed_in_stays_in_sight_when_the_keyboard_comes_up()
    {
        var field = new TextBox { Height = 40 };
        var stack = Stack(paragraphs: 4, field, Button("Save"));
        var (window, card) = await OpenAsync(stack, 400);
        var before = card.Bounds.Height;
        Assert.Equal(ScrollBarVisibility.Disabled, card.VerticalScrollBarVisibility);
        field.Focus();

        ((Layoutable)card).MaxHeight = 150;
        card.Refit();
        await Screens.Settle(4);
        Assert.InRange(BottomOf(field, card), field.Bounds.Height - 1, 151);

        ((Layoutable)card).MaxHeight = 400;
        card.Refit();
        await Screens.Settle(4);
        Assert.Equal(ScrollBarVisibility.Disabled, card.VerticalScrollBarVisibility);
        Assert.Equal(before, card.Bounds.Height, 1);
        window.Close();
    }

    /// <summary>
    /// The debates themselves. A phone held sideways leaves the page about 350
    /// points, of which the banner, the heading and the introduction took all
    /// but a line: what was said could be read one line at a time.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(790, 350)]
    [InlineData(900, 480)]
    [InlineData(411, 760)]
    public async Task A_debate_gets_most_of_a_short_screen(double width, double height)
    {
        var window = await OpenDebateAsync(width, height);
        var heading = Heading(window);
        var conversation = Conversation(window);
        Screens.Save(window, $"debate-{width}x{height}");

        // It opens as it always did, on the label and then the heading.
        var banner = window.GetVisualDescendants().OfType<Panel>().Single(panel => panel.Name == "FictionBanner");
        Assert.InRange(TopOf(heading, window), banner.Bounds.Height, height);

        conversation.Offset = new Vector(0, 400);
        await Screens.Settle(3);
        Screens.Save(window, $"debate-{width}x{height}-scrolled");

        Assert.True(BottomOf(heading, window) <= banner.Bounds.Height, "the heading stays where it was");
        Assert.True(conversation.Viewport.Height >= height / 2, $"the conversation has {conversation.Viewport.Height} of {height}");

        // The label and the way out are not part of what scrolls.
        Assert.Equal(0, TopOf(banner, window), 1);
        Assert.InRange(BottomOf(Named(window, "Close"), window), 0, height);
        window.Close();
    }

    [AvaloniaFact]
    public async Task A_debate_with_room_keeps_its_heading_in_sight()
    {
        foreach (var debate in ReactionLibrary.Packs.Select(pack => pack.Debate))
        {
            var window = await OpenDebateAsync(900, 740, debate);
            var heading = Heading(window, debate);
            var top = TopOf(heading, window);

            Conversation(window).Offset = new Vector(0, 400);
            await Screens.Settle(2);

            Assert.True(Math.Abs(top - TopOf(heading, window)) < 1, $"the heading of \"{debate.Title}\" scrolls away");
            window.Close();
        }
    }

    /// <summary>Turning a phone, or drawing a window out: the heading comes back, and goes again.</summary>
    [AvaloniaFact]
    public async Task A_debate_keeps_its_place_when_the_screen_is_turned()
    {
        var window = await OpenDebateAsync(790, 350);
        var conversation = Conversation(window);
        var turn = window.GetVisualDescendants().OfType<CriticPortrait>().ElementAt(2);
        conversation.Offset += new Vector(0, TopOf(turn, conversation));
        await Screens.Settle(3);
        Assert.InRange(TopOf(turn, conversation), -1, 1);

        window.Height = 900;
        await Screens.Settle(4);
        Assert.InRange(TopOf(Heading(window), window), 0, 200);
        Assert.InRange(TopOf(turn, conversation), -1, 1);

        window.Height = 350;
        await Screens.Settle(4);
        Assert.InRange(TopOf(turn, conversation), -1, 1);
        window.Close();
    }

    private static async Task<ReactionsWindow> OpenDebateAsync(double width, double height, ReactionDebate? debate = null)
    {
        var work = new Work { WorkId = -1, Title = "Iliad", CtsUrn = "urn:none" };
        IReadOnlyList<ReactionDebate> debates = debate == null ? ReactionLibrary.DebatesFor("Homer", "Iliad") : [debate];
        var window = new ReactionsWindow(work, "Homer", debates) { MinWidth = 0, MinHeight = 0, Width = width, Height = height };
        window.Show();
        for (var i = 0; i < 80 && window.Views.Count == 0; i++) await Screens.Settle(1);
        await Screens.Settle(3);
        return window;
    }

    private static TextBlock Heading(ReactionsWindow window, ReactionDebate? debate = null) =>
        window.GetVisualDescendants().OfType<TextBlock>().First(text => text.Text == (debate ?? window.Selected).Title && text.Classes.Contains("h1"));

    private static ScrollViewer Conversation(ReactionsWindow window) =>
        window.GetVisualDescendants().OfType<CriticPortrait>().First().FindAncestorOfType<ScrollViewer>()!;

    private static async Task<(Window Window, CardScroller Card)> OpenAsync(Control content, double height)
    {
        // Held as a dialog is: centred, as tall as it asks to be, up to a limit.
        var card = new CardScroller(new ContentControl { Content = content })
        {
            MaxHeight = height,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        var window = new Window { Width = 500, Height = 700, Content = card };
        window.Show();
        await Screens.Settle(4);
        return (window, card);
    }

    private static StackPanel Stack(int paragraphs, params Control[] rest)
    {
        var stack = new StackPanel { Margin = new Thickness(18), Spacing = 8 };
        for (var i = 0; i < paragraphs; i++)
            stack.Children.Add(new TextBlock { Text = "Nobody in antiquity had these conversations, and most of the speakers are invented people.", TextWrapping = TextWrapping.Wrap });
        stack.Children.AddRange(rest);
        return stack;
    }

    private static Button Button(string label) => new() { Content = label, Height = 44 };

    private static Button Named(Visual root, string label) =>
        root.GetVisualDescendants().OfType<Button>().Single(button => Equals(button.Content, label));

    private static double TopOf(Control control, Visual within) =>
        control.TranslatePoint(default, within)!.Value.Y;

    private static double BottomOf(Control control, Visual within) =>
        control.TranslatePoint(new Point(0, control.Bounds.Height), within)!.Value.Y;
}
