using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.VisualTree;
using ClassicaCodex.Mac.Features.WordStudy;
using ClassicaCodex.Mac.Shell;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// A page is a rounded card with a thin outline. Whatever fills it is square,
/// and was painted over the outline where it curves: every header left its
/// page with two corners open.
/// </summary>
public class PageOutlineTests
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task The_readers_page_keeps_its_outline_round_the_corners(bool dark) =>
        await AssertOutlined(new ReaderPane(PaneRole.Original), dark);

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_tools_page_keeps_its_outline_round_the_corners(bool dark) =>
        await AssertOutlined(ToolPane.Build("RESULTS", new Border(), footer: new TextBlock { Text = "Nothing yet" }), dark);

    /// <summary>The map, the network and the timeline fill their page to its edges.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_page_filled_to_its_edges_keeps_its_outline_round_the_corners(bool dark)
    {
        var filled = new Border();
        filled.Bind(Border.BackgroundProperty, filled.GetResourceObservable("Cc.PageHeader"));

        await AssertOutlined(new Border { Classes = { "page" }, Child = filled }, dark);
    }

    private static async Task AssertOutlined(Control page, bool dark)
    {
        page.Margin = new Thickness(20);
        var window = new Window
        {
            Width = 400,
            Height = 300,
            Content = page,
            RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
        };
        window.Show();
        await Screens.Settle(3);
        Screens.Save(window, $"page-outline-{page.GetType().Name}-{(dark ? "dark" : "light")}");

        window.SetRenderScaling(PageCorners.Scale);
        await Screens.Settle(2);
        foreach (var (corner, seen, outline) in PageCorners.Read(window, PageCorners.PagesIn(window).Single()))
            Assert.True(PageCorners.Same(seen, outline), $"The outline is {outline}, and the {corner} corner is {seen}.");

        window.Close();
    }
}

/// <summary>Reads the colour halfway round each corner of a page, where its outline should be.</summary>
internal static class PageCorners
{
    /// <summary>Drawn this large the outline is four pixels wide, and the middle of it is nothing but outline.</summary>
    public const int Scale = 4;

    public static IEnumerable<Border> PagesIn(Visual root) =>
        root.GetVisualDescendants()
            .OfType<Border>()
            .Where(b => b.Classes.Contains("page") && b.IsEffectivelyVisible && b.Bounds.Width > 40 && b.Bounds.Height > 40);

    public static IEnumerable<(string Corner, Color Seen, Color Outline)> Read(TopLevel window, Border page)
    {
        var frame = window.CaptureRenderedFrame()!;
        var outline = ((ISolidColorBrush)page.BorderBrush!).Color;

        // The outline's middle runs half its width in from the edge, and the
        // corner's radius is measured to it.
        var radius = page.CornerRadius.TopLeft;
        var halfway = page.BorderThickness.Left / 2 + radius - radius / Math.Sqrt(2);
        var (right, bottom) = (page.Bounds.Width - halfway, page.Bounds.Height - halfway);

        foreach (var (corner, x, y) in new[]
                 {
                     ("top left", halfway, halfway),
                     ("top right", right, halfway),
                     ("bottom left", halfway, bottom),
                     ("bottom right", right, bottom)
                 })
        {
            var at = page.TranslatePoint(new Point(x, y), window)!.Value * Scale;
            yield return (corner, At(frame, (int)at.X, (int)at.Y), outline);
        }
    }

    public static bool Same(Color a, Color b) =>
        Math.Abs(a.R - b.R) <= 2 && Math.Abs(a.G - b.G) <= 2 && Math.Abs(a.B - b.B) <= 2;

    private static Color At(WriteableBitmap frame, int x, int y)
    {
        using var locked = frame.Lock();
        var pixel = new byte[4];
        Marshal.Copy(locked.Address + y * locked.RowBytes + x * 4, pixel, 0, 4);
        return locked.Format == Avalonia.Platform.PixelFormats.Rgba8888
            ? Color.FromRgb(pixel[0], pixel[1], pixel[2])
            : Color.FromRgb(pixel[2], pixel[1], pixel[0]);
    }
}
