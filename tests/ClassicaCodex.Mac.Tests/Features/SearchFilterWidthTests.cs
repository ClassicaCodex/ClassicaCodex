using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using ClassicaCodex.Mac.Features.Search;
using Xunit;

namespace ClassicaCodex.Mac.Tests.Features;

/// <summary>
/// The filters that choose from a short fixed list were as wide as their
/// longest choice in the Mac's typeface, and a Linux desktop's is wider:
/// "Originals and translations" lost the end of its last letter. No machine
/// the tests run on is sure to have a wide face, so these ask for larger type,
/// which comes to the same.
/// </summary>
public class SearchFilterWidthTests
{
    [AvaloniaTheory]
    [InlineData("Whole words only")]
    [InlineData("Originals and translations")]
    [InlineData("(any era)")]
    public async Task Every_choice_is_shown_whole_in_a_wider_typeface(string choice)
    {
        Screens.ForgetLibrary();
        var window = new SearchWindow { Width = 1140, Height = 760 };
        window.Show();
        await Screens.Settle(2);

        var box = window.GetVisualDescendants().OfType<ComboBox>()
            .Single(b => b.Items.Any(i => i?.ToString() == choice));
        box.FontSize = 17;

        for (var i = 0; i < box.ItemCount; i++)
        {
            box.SelectedIndex = i;
            await Screens.Settle(2);

            var label = box.Items[i]!.ToString()!;
            var shown = box.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == label && t.IsEffectivelyVisible);
            var whole = new TextBlock { Text = label, FontSize = 17, FontFamily = shown.FontFamily };
            whole.Measure(Size.Infinity);

            Assert.True(shown.Bounds.Width >= whole.DesiredSize.Width - 0.5,
                $"\"{label}\" has {shown.Bounds.Width:0} of the {whole.DesiredSize.Width:0} it needs.");
        }

        window.Close();
    }
}
