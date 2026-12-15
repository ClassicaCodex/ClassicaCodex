using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using ClassicaCodex.Core;
using ClassicaCodex.Mac.Features.WorkInfo;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// A box of one line keeps it in the middle. The Mac's fonts have shorter lines
/// than the ones Windows and Linux use, and the room left over went below the
/// text: "Filter authors" stood clear above the middle of its box.
/// </summary>
public class TextBoxCentringTests
{
    [AvaloniaTheory]
    [InlineData("search", 28)]
    [InlineData("search", 40)]
    [InlineData(null, 32)]
    [InlineData(null, 40)]
    public async Task One_line_is_in_the_middle_of_its_box(string? kind, double height)
    {
        var box = new TextBox { PlaceholderText = "Filter authors", Width = 200, MinHeight = height };
        if (kind != null) box.Classes.Add(kind);
        var window = new Window { Width = 300, Height = 200, Content = new StackPanel { Children = { box } } };
        window.Show();
        await Screens.Settle(3);

        // Both the hint and what is typed over it.
        var hint = box.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Placeholder");
        var text = box.GetVisualDescendants().OfType<TextPresenter>().Single();
        var offHint = Middle(hint, hint.TextLayout.Height, box) - box.Bounds.Height / 2;
        box.Text = "Homer";
        await Screens.Settle(3);
        var offText = Middle(text, text.TextLayout.Height, box) - box.Bounds.Height / 2;
        window.Close();

        Assert.InRange(offHint, -1, 1);
        Assert.InRange(offText, -1, 1);
    }

    [AvaloniaFact]
    public async Task A_box_for_many_lines_starts_at_the_top()
    {
        var box = new TextBox { AcceptsReturn = true, Text = "One line so far", Width = 200, Height = 120 };
        var window = new Window { Width = 300, Height = 200, Content = new StackPanel { Children = { box } } };
        window.Show();
        await Screens.Settle(3);

        var text = box.GetVisualDescendants().OfType<TextPresenter>().Single();
        var top = text.TranslatePoint(default, box)!.Value.Y;
        window.Close();

        Assert.InRange(top, 0, 12);
    }

    /// <summary>Return saves this one, so it says it takes one line, but it is tall enough for two.</summary>
    [AvaloniaFact]
    public async Task The_note_on_an_attribution_starts_at_the_top()
    {
        var sheet = new AttributionWindow("Homer", "Iliad", AttributionStatus.Accepted, "Short note", setByUser: true);
        sheet.Show();
        await Screens.Settle(3);

        var note = sheet.GetVisualDescendants().OfType<TextBox>().Single();
        var text = note.GetVisualDescendants().OfType<TextPresenter>().Single();
        var top = text.TranslatePoint(default, note)!.Value.Y;
        sheet.Close();

        Assert.InRange(top, 0, 12);
    }

    /// <summary>The middle of the lines themselves, which are drawn from the top of whatever holds them.</summary>
    private static double Middle(Visual holder, double lines, Visual box) =>
        holder.TranslatePoint(new Point(0, lines / 2), box)!.Value.Y;
}
