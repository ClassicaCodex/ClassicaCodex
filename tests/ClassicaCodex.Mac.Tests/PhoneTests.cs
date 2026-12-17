using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using ClassicaCodex.iOS;
using ClassicaCodex.Mac.Common;
using ClassicaCodex.Mac.Features.Stylometry;
using ClassicaCodex.Mac.Shell;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>What a phone's width, and its screen reader, make of the tools.</summary>
public class PhoneTests
{
    [AvaloniaFact]
    public async Task Stylometry_shows_its_works_and_its_results_on_a_phone()
    {
        var window = new StylometryWindow { MinWidth = 0, MinHeight = 0, Width = 411, Height = 800 };
        window.Show();
        await window.WhenIdleAsync();
        await Screens.Settle(3);

        Assert.True(window.WorkList.Bounds.Height > 150, $"the list of works is {window.WorkList.Bounds.Height} high");
        Assert.True(window.ResultsGrid.Bounds.Width > 300, $"the results are {window.ResultsGrid.Bounds.Width} wide");
        Assert.True(window.ResultsGrid.Bounds.Height > 200, $"the results are {window.ResultsGrid.Bounds.Height} high");
        Screens.Save(window, "stylometry-phone");
        window.Close();
    }

    [AvaloniaFact]
    public async Task Stylometry_keeps_its_two_columns_in_a_window()
    {
        var window = new StylometryWindow();
        window.Show();
        await window.WhenIdleAsync();
        await Screens.Settle(3);

        var works = window.WorkList.TranslatePoint(default, window)!.Value;
        var results = window.ResultsGrid.TranslatePoint(default, window)!.Value;
        Assert.True(results.X > works.X + 390);
        Assert.Equal(0, window.GetVisualDescendants().OfType<ScrollViewer>().First().Offset.Y);
        Assert.True(window.Fingerprint.TranslatePoint(default, window)!.Value.Y < window.Height);
        window.Close();
    }

    [Fact]
    public void Only_what_describes_itself_by_its_type_is_given_a_name()
    {
        Assert.True(TouchNames.SaysNothing(ToolCatalog.Get("search")));
        Assert.True(TouchNames.SaysNothing(new StackPanel()));
        Assert.True(TouchNames.SaysNothing(("Xenophon", 1)));
        Assert.False(TouchNames.SaysNothing("Search"));
        Assert.False(TouchNames.SaysNothing(42));
        Assert.False(TouchNames.SaysNothing(null));
    }

    [Theory]
    [InlineData("Zoom in (Ctrl++)", "Zoom in")]
    [InlineData("Move up (Ctrl+↑)", "Move up")]
    [InlineData("Search the library (⌘F)", "Search the library")]
    [InlineData("Export (as a table)", "Export (as a table)")]
    public void A_tip_is_read_without_its_keys(string tip, string read) => Assert.Equal(read, TouchNames.WithoutShortcut(tip));

    [AvaloniaFact]
    public async Task A_button_with_an_icon_is_read_by_its_words_or_its_tip()
    {
        TouchNames.Install();

        var words = new Button { Content = new StackPanel { Children = { Glyphs.Icon("Export"), new TextBlock { Text = "Copy List" } } } };
        var tip = new Button { Content = Glyphs.Icon("Export") };
        ToolTip.SetTip(tip, "Export these passages");
        var named = new Button { Content = Glyphs.Icon("Export") };
        AutomationProperties.SetName(named, "Its own name");
        var marked = new Button
        {
            Content = new StackPanel
            {
                Children = { new TextBlock { Inlines = new InlineCollection { new Run("Sing of "), new Run("Achilles") } } }
            }
        };
        var rows = new ListBox
        {
            ItemsSource = new[] { ToolCatalog.Get("search"), ToolCatalog.Get("tags") },
            ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<ToolEntry>((tool, _) => new TextBlock { Text = tool?.Title })
        };

        var window = new Window { Content = new StackPanel { Children = { words, tip, named, marked, rows } } };
        window.Show();
        await Screens.Settle(3);

        Assert.Equal("Copy List", AutomationProperties.GetName(words));
        Assert.Equal("Export these passages", AutomationProperties.GetName(tip));
        Assert.Equal("Its own name", AutomationProperties.GetName(named));
        Assert.Equal("Sing of Achilles", AutomationProperties.GetName(marked));
        Assert.Equal(new[] { "Search", "Tags" },
            rows.GetVisualDescendants().OfType<ListBoxItem>().Select(AutomationProperties.GetName));

        // As a row is when the list scrolls and it is used for another item.
        words.Content = "Something else";
        await Screens.Settle(3);
        Assert.True(string.IsNullOrEmpty(AutomationProperties.GetName(words)));
        named.Content = "Something else";
        Assert.Equal("Its own name", AutomationProperties.GetName(named));
        window.Close();
    }
}
