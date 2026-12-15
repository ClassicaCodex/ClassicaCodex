using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Library or Tools, Original or Translation: the chosen half of a switch is
/// raised. In Lamplight it was the colour of a card, which is darker than the
/// switch, so only the brightness of its label said which half was chosen.
/// </summary>
public class ChosenSegmentTests
{
    [AvaloniaTheory]
    [InlineData("Cc.Sidebar", false)]
    [InlineData("Cc.Sidebar", true)]
    [InlineData("Cc.Window", false)]
    [InlineData("Cc.Window", true)]
    // The Mac's sidebar, which takes some of its colour from the desktop.
    [InlineData("Cc.SidebarTranslucent", false)]
    [InlineData("Cc.SidebarTranslucent", true)]
    public async Task The_chosen_half_stands_out_from_the_switch(string behind, bool dark)
    {
        var chosen = Half("Library");
        chosen.IsChecked = true;
        var other = Half("Tools");
        var track = new Border { Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { chosen, other } } };
        track.Bind(Border.BackgroundProperty, track.GetResourceObservable("Cc.Hover"));
        var ground = new Border { Child = track };
        ground.Bind(Border.BackgroundProperty, ground.GetResourceObservable(behind));

        var window = new Window
        {
            SizeToContent = SizeToContent.WidthAndHeight,
            Background = Brushes.Gray,
            Content = ground,
            RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
        };
        window.Show();
        await Screens.Settle(3);

        // Clear of the labels, which are in the middle.
        var frame = window.CaptureRenderedFrame()!;
        var raised = Luminance(Screens.ColorAt(frame, 10, 15));
        var flat = Luminance(Screens.ColorAt(frame, 190, 15));
        var ink = Luminance(((ISolidColorBrush)chosen.FindResource(window.ActualThemeVariant, "Cc.Ink")!).Color);
        window.Close();

        Assert.True(raised > flat, "The chosen half is darker than the switch it is raised from.");
        Assert.True(Contrast(raised, flat) >= 1.25, $"The chosen half is only {Contrast(raised, flat):0.00} to 1 against the switch.");
        Assert.True(Contrast(ink, raised) >= 4.5, $"The chosen half's label is only {Contrast(ink, raised):0.0} to 1 against it.");
    }

    private static ToggleButton Half(string label) => new()
    {
        Classes = { "segment" },
        Content = label,
        Width = 100,
        Height = 30,
        HorizontalContentAlignment = HorizontalAlignment.Center
    };

    private static double Contrast(double a, double b) => (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);

    /// <summary>Relative luminance, as WCAG defines it.</summary>
    private static double Luminance(Color c)
    {
        static double Linear(byte channel)
        {
            var v = channel / 255.0;
            return v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Linear(c.R) + 0.7152 * Linear(c.G) + 0.0722 * Linear(c.B);
    }
}
