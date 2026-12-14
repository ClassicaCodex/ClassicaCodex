using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.VisualTree;
using ClassicaCodex.Data;
using ClassicaCodex.Mac.Features.MythNetwork;
using ClassicaCodex.Mac.Features.PlacesMap;
using ClassicaCodex.Mac.Shell;
using Microsoft.Data.Sqlite;
using Xunit;

namespace ClassicaCodex.Mac.Tests.Features;

/// <summary>
/// The tools that draw: on a phone's width the drawing has the screen, and
/// what sat in a column beside it takes its place, with a way back. Run on an
/// empty library, so they need no sample: what is checked is where things are,
/// not what the library holds.
/// </summary>
public class PhoneLayoutTests
{
    private const double PhoneWidth = 440;

    [AvaloniaFact]
    public async Task The_places_map_gives_a_phone_the_map_and_a_place_in_turn()
    {
        await WithEmptyLibraryAsync(async main =>
        {
            main.OpenTool("places-map");
            await Screens.Settle(6);
            var map = main.OwnedWindows.OfType<PlacesMapWindow>().Single();
            await Narrow(map);

            // The whole width, opened on the Aegean rather than on the whole map.
            Assert.True(map.Canvas.Bounds.Width > PhoneWidth - 60, $"The map is {map.Canvas.Bounds.Width} wide");
            Assert.Equal(PlacesMapWindow.PhoneZoom, map.Canvas.Zoom, 3);

            // The kinds of place wait behind the button under the zoom buttons.
            var kinds = map.GetVisualDescendants().OfType<CheckBox>().ToList();
            Assert.NotEmpty(kinds);
            Assert.All(kinds, box => Assert.False(box.IsEffectivelyVisible));
            Click(ButtonWithTip(map, "Kinds of place shown on the map"));
            await Screens.Settle(2);
            Assert.All(kinds, box => Assert.True(box.IsEffectivelyVisible));

            // A place takes the map's place, and "‹ Map" brings the map back.
            await map.ShowPlaceAsync("Athens");
            await Screens.Settle(2);
            Assert.False(map.Canvas.IsEffectivelyVisible);
            Assert.True(map.PassageList.IsEffectivelyVisible);

            // The kinds of place go with the map, and the objects found at the
            // place wait behind a link so the passages have the room.
            Assert.All(kinds, box => Assert.False(box.IsEffectivelyVisible));
            Assert.False(map.Artifacts.IsEffectivelyVisible);
            Click(ButtonWithText(map, "No objects found here"));
            await Screens.Settle(2);
            Assert.True(map.Artifacts.IsEffectivelyVisible);
            Click(ButtonWithText(map, "Hide the objects found here"));
            await Screens.Settle(2);
            Assert.False(map.Artifacts.IsEffectivelyVisible);

            Click(ButtonWithText(map, "‹ Map"));
            await Screens.Settle(2);
            Assert.True(map.Canvas.IsEffectivelyVisible);
            Assert.False(map.PassageList.IsEffectivelyVisible);

            // Wide again, both side by side, and the phone's buttons gone.
            await Widen(map);
            Assert.True(map.Canvas.IsEffectivelyVisible);
            Assert.True(map.PassageList.IsEffectivelyVisible);
            Assert.True(map.Artifacts.IsEffectivelyVisible);
            Assert.All(kinds, box => Assert.True(box.IsEffectivelyVisible));
            Assert.False(ButtonWithText(map, "‹ Map").IsVisible);
            Assert.False(ButtonWithTip(map, "Kinds of place shown on the map").IsVisible);
        });
    }

    [AvaloniaFact]
    public async Task The_myth_network_gives_a_phone_the_graph_and_the_passages_in_turn()
    {
        await WithEmptyLibraryAsync(async main =>
        {
            main.OpenTool("myth-network");
            await Screens.Settle(6);
            var network = main.OwnedWindows.OfType<MythNetworkWindow>().Single();
            await Narrow(network);

            Assert.True(network.Canvas.Bounds.Width > PhoneWidth - 60, $"The graph is {network.Canvas.Bounds.Width} wide");

            // The settings and the legend wait behind a button beside Shapes.
            var mode = network.GetVisualDescendants().OfType<ComboBox>().Single();
            Assert.False(mode.IsEffectivelyVisible);
            Click(ButtonWithTip(network, "Co-occurrence, window and minimum shared"));
            await Screens.Settle(2);
            Assert.True(mode.IsEffectivelyVisible);

            // A tag's passages take the graph's place, and "‹ Network" brings it back.
            network.Canvas.ClickNode("Achilles");
            await Screens.Settle(4);
            Assert.False(network.Canvas.IsEffectivelyVisible);
            Assert.False(mode.IsEffectivelyVisible);
            Assert.StartsWith("“Achilles”", network.SelectedLabel);

            Click(ButtonWithText(network, "‹ Network"));
            await Screens.Settle(2);
            Assert.True(network.Canvas.IsEffectivelyVisible);
            Assert.True(mode.IsEffectivelyVisible);

            await Widen(network);
            Assert.True(network.Canvas.IsEffectivelyVisible);
            Assert.True(mode.IsEffectivelyVisible);
            Assert.False(ButtonWithText(network, "‹ Network").IsVisible);
        });
    }

    private static async Task Narrow(Window window)
    {
        window.MinWidth = 0;
        window.MinHeight = 0;
        window.Width = PhoneWidth;
        window.Height = 900;
        await Screens.Settle(8);
    }

    private static async Task Widen(Window window)
    {
        window.Width = 1260;
        window.Height = 820;
        await Screens.Settle(8);
    }

    private static Button ButtonWithTip(Window window, string tip) =>
        window.GetVisualDescendants().OfType<Button>().Single(b => ToolTip.GetTip(b) as string == tip);

    private static Button ButtonWithText(Window window, string text) =>
        window.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == text);

    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    /// <summary>A main window on a library with the schema and nothing in it, closed and deleted afterwards.</summary>
    private static async Task WithEmptyLibraryAsync(Func<MainWindow, Task> test)
    {
        var previousLibrary = DbConnectionFactory.DatabasePath;
        var folder = Path.Combine(Path.GetTempPath(), "classicacodex-phone-layout-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        MainWindow? main = null;

        try
        {
            DbConnectionFactory.Configure(Path.Combine(folder, "library.db"), remember: false);
            await SchemaInitializer.EnsureSchemaAsync();

            Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
            main = new MainWindow { Width = 1280, Height = 800 };
            main.Show();
            await Screens.Settle();

            await test(main);
        }
        finally
        {
            foreach (var owned in main?.OwnedWindows.ToList() ?? new()) owned.Close();
            main?.Close();
            SqliteConnection.ClearAllPools();
            if (previousLibrary != null) DbConnectionFactory.Configure(previousLibrary, remember: false);
            else Screens.ForgetLibrary();
            Directory.Delete(folder, recursive: true);
        }
    }
}
