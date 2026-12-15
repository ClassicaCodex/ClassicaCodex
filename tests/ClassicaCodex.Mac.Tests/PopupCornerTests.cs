using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Tooltips, menus and drop-down lists have rounded corners, which need a
/// desktop that can show one window through another. A Linux desktop without a
/// compositor cannot, and there the corners came out white - on a page of
/// Lamplight, four bright specks around every tip.
/// </summary>
public sealed class PopupCornerTests : IDisposable
{
    public PopupCornerTests() => TestApp.Platform.OverlayPopups = false;

    public void Dispose() => TestApp.Platform.OverlayPopups = true;

    public static TheoryData<string, bool> Everything
    {
        get
        {
            var data = new TheoryData<string, bool>();
            foreach (var kind in new[] { "tip", "context menu", "drop-down list", "flyout", "menu flyout", "menu bar" })
            foreach (var dark in new[] { false, true })
                data.Add(kind, dark);
            return data;
        }
    }

    [AvaloniaTheory]
    [MemberData(nameof(Everything))]
    public async Task A_popup_is_square_where_nothing_shows_through_it(string kind, bool dark)
    {
        var (window, root) = await Open(kind, dark, seeThrough: false);
        Assert.Equal(WindowTransparencyLevel.None, root.ActualTransparencyLevel);

        var frame = root.CaptureRenderedFrame()!;
        int right = frame.PixelSize.Width - 1, bottom = frame.PixelSize.Height - 1;
        var outline = Screens.ColorAt(frame, right / 2, 0);
        var corners = new[] { (0, 0), (right, 0), (0, bottom), (right, bottom) }
            .Select(at => Screens.ColorAt(frame, at.Item1, at.Item2)).ToList();
        window.Close();

        Assert.All(corners, corner => Assert.True(Near(corner, outline), $"A corner is {corner}; the outline is {outline}."));
        if (dark) Assert.True(outline.R < 128, $"The outline of a dark {kind} is {outline}.");
    }

    [AvaloniaTheory]
    [MemberData(nameof(Everything))]
    public async Task A_popup_stays_rounded_everywhere_else(string kind, bool dark)
    {
        var (window, root) = await Open(kind, dark, seeThrough: true);
        Assert.Equal(WindowTransparencyLevel.Transparent, root.ActualTransparencyLevel);

        var outer = root.GetVisualDescendants().OfType<Border>().First(b => b.BorderBrush != null && b.BorderThickness != default);
        var radius = outer.CornerRadius;
        window.Close();

        Assert.NotEqual(default, radius);
    }

    /// <summary>One popup of each kind the app uses, open, and the window the system gives it.</summary>
    private static async Task<(Window, PopupRoot)> Open(string kind, bool dark, bool seeThrough)
    {
        var button = new Button { Content = "A button", Width = 160, Height = 30 };
        var list = new ComboBox { Width = 160, ItemsSource = new[] { "One", "Two", "Three" } };
        var file = new MenuItem { Header = "File", ItemsSource = new[] { new MenuItem { Header = "Open" }, new MenuItem { Header = "Close" } } };
        var window = new Window
        {
            Width = 400,
            Height = 300,
            RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = new StackPanel { Children = { new Menu { ItemsSource = new[] { file } }, button, list } }
        };
        if (!seeThrough)
        {
            // What a desktop without a compositor answers, whatever it is asked for.
            window.Styles.Add(new Style(x => x.OfType<PopupRoot>())
            {
                Setters = { new Setter(TopLevel.TransparencyLevelHintProperty, new[] { WindowTransparencyLevel.None }) }
            });
        }
        window.Show();
        await Screens.Settle(3);

        Visual inside;
        switch (kind)
        {
            case "tip":
                inside = new TextBlock { Text = "[3.4]" };
                ToolTip.SetTip(button, inside);
                ToolTip.SetIsOpen(button, true);
                break;
            case "context menu":
                var context = new ContextMenu { ItemsSource = new[] { new MenuItem { Header = "Copy" }, new MenuItem { Header = "Bookmark" } } };
                button.ContextMenu = context;
                context.Open(button);
                inside = context;
                break;
            case "drop-down list":
                list.IsDropDownOpen = true;
                await Screens.Settle(3);
                inside = list.ContainerFromIndex(0)!;
                break;
            case "flyout":
                var content = new TextBlock { Text = "Collections", Margin = new Thickness(20) };
                new Flyout { Content = content }.ShowAt(button);
                inside = content;
                break;
            case "menu flyout":
                var item = new MenuItem { Header = "Export" };
                new MenuFlyout { ItemsSource = new[] { item } }.ShowAt(button);
                inside = item;
                break;
            default:
                file.Open();
                await Screens.Settle(3);
                inside = file.ContainerFromIndex(0)!;
                break;
        }

        // Long enough for a tip to fade in.
        await Task.Delay(250);
        await Screens.Settle(3);
        var root = (PopupRoot)TopLevel.GetTopLevel(inside)!;
        Screens.Save(root, $"popup-{kind.Replace(' ', '-')}-{(dark ? "dark" : "light")}-{(seeThrough ? "see-through" : "solid")}");
        return (window, root);
    }

    private static bool Near(Color a, Color b) =>
        Math.Abs(a.R - b.R) <= 6 && Math.Abs(a.G - b.G) <= 6 && Math.Abs(a.B - b.B) <= 6;
}
