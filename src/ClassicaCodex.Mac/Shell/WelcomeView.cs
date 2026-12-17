using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using ClassicaCodex.Core;
using ClassicaCodex.Data.Repositories;
using ClassicaCodex.Mac.Common;
using ClassicaCodex.Mac.Platform;
using ClassicaCodex.UI;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// What the reading area shows before a work is open: the welcome art, the
/// way back into whatever was last being read, and the doors most people
/// want first.
/// </summary>
public sealed class WelcomeView : UserControl
{
    /// <summary>
    /// Narrower than this - a phone held upright - the page sets its title
    /// smaller, keeps a smaller margin and runs each card the width of the
    /// screen. A Mac's page is this narrow only with the window at its
    /// narrowest and the sidebar dragged wide, where the wide cards ran off
    /// the edge anyway.
    /// </summary>
    internal const double NarrowWidth = 520;

    private const double WideMargin = 56;
    private const double NarrowMargin = 20;

    private readonly MainWindow _main;
    private readonly StackPanel _column;
    private readonly TextBlock _title;
    private readonly WrapPanel _cards = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly TextBlock _stats = new() { Classes = { "caption" }, Margin = new Thickness(0, 22, 0, 0) };
    private readonly Image _hero = new() { Stretch = Stretch.UniformToFill };
    private readonly Panel _fallback;

    /// <summary>
    /// The page's own color behind the introduction on a narrow page. There
    /// the words run the whole width, so they cross the painting's olive tree
    /// instead of keeping to its bare wall, and cannot be read against it.
    /// </summary>
    private readonly Border _wash = new() { IsVisible = false, IsHitTestVisible = false };
    private readonly TextBlock _subtitle;

    public WelcomeView(MainWindow main)
    {
        _main = main;

        _fallback = BuildFallbackArt();

        var title = _title = new TextBlock { Text = "Classica Codex", Classes = { "display" }, FontSize = 46, TextWrapping = TextWrapping.Wrap };
        var subtitle = _subtitle = new TextBlock
        {
            Text = SystemWords.Say("The Greek and Latin classics, their translations and dictionaries, and the languages around them - read side by side, searched, and studied on your own Mac."),
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 500,
            HorizontalAlignment = HorizontalAlignment.Left,
            FontSize = 15,
            Classes = { "muted" },
            Margin = new Thickness(0, 8, 0, 28)
        };

        var column = _column = new StackPanel { Margin = new Thickness(WideMargin, WideMargin, WideMargin, 40), MaxWidth = 760, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.Add(title);
        column.Children.Add(subtitle);
        column.Children.Add(_cards);
        column.Children.Add(_stats);

        var root = new Panel();
        root.Children.Add(_fallback);
        root.Children.Add(_hero);
        _wash.Bind(Border.BackgroundProperty, _wash.GetResourceObservable("Cc.Window"));
        root.Children.Add(_wash);
        root.Children.Add(new ScrollViewer { Content = column });
        Content = root;

        ActualThemeVariantChanged += (_, _) => UpdateHero();
        UpdateHero();

        SizeChanged += (_, _) => FitWidth();
        subtitle.SizeChanged += (_, _) => FitWash();
    }

    private bool IsNarrow => Bounds.Width > 0 && Bounds.Width < NarrowWidth;

    /// <summary>The page's measurements for the width it has: see <see cref="NarrowWidth"/>.</summary>
    private void FitWidth()
    {
        var narrow = IsNarrow;
        var side = narrow ? NarrowMargin : WideMargin;
        _column.Margin = new Thickness(side, narrow ? 28 : WideMargin, side, 40);
        _title.FontSize = narrow ? 36 : 46;

        foreach (var card in _cards.Children.OfType<Button>()) FitCard(card);
        FitWash();
    }

    /// <summary>Nearly solid down to the end of the introduction, then mostly clear so the painting shows around the cards.</summary>
    private void FitWash()
    {
        _wash.IsVisible = IsNarrow && _hero.IsVisible;
        if (!_wash.IsVisible || Bounds.Height <= 0) return;

        var end = Math.Clamp((_column.Margin.Top + _title.Bounds.Height + _subtitle.Margin.Top + _subtitle.Bounds.Height) / Bounds.Height, 0, 0.8);
        _wash.OpacityMask = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb(0xE0, 0, 0, 0), 0),
                new GradientStop(Color.FromArgb(0xE0, 0, 0, 0), end),
                new GradientStop(Color.FromArgb(0x60, 0, 0, 0), Math.Min(1, end + 0.2)),
                new GradientStop(Color.FromArgb(0x60, 0, 0, 0), 1)
            }
        };
    }

    private void FitCard(Button card)
    {
        if (IsNarrow)
        {
            card.Width = Math.Max(200, Bounds.Width - 2 * NarrowMargin);
            card.Margin = new Thickness(0, 0, 0, 12);
        }
        else
        {
            card.Width = card.Tag is true ? 510 : 248;
            card.Margin = new Thickness(0, 0, 14, 14);
        }
    }

    /// <summary>Re-reads what the cards and the counts say - after a library is opened or added to.</summary>
    public async Task RefreshAsync()
    {
        _cards.Children.Clear();

        var saved = ReadingPosition.Load();
        var lastWork = saved == null ? null : _main.LibraryWorks.FirstOrDefault(w => w.CtsUrn == saved.Value.WorkCtsUrn);

        if (lastWork != null && saved != null)
        {
            var author = _main.AuthorNameFor(lastWork);
            _cards.Children.Add(Card("Continue Reading", $"{author}, {lastWork.Title} {PassageCitation.Display(saved.Value.CitationRef)}", "reader", "Work", async () =>
            {
                var target = await new TextNodeRepository().FindByWorkUrnAndCitationAsync(saved.Value.WorkCtsUrn, saved.Value.CitationRef);
                if (target != null) await _main.NavigateToPassageAsync(target.Value.WorkId, target.Value.TextNodeId);
                else await _main.OpenWorkAsync(lastWork.WorkId);
            }, wide: true));
        }

        if (_main.LibraryWorkCount == 0)
        {
            _cards.Children.Add(Card("Set Up Your Library", "Download the classics, dictionaries and lemma data", "setup", "Setup", () => { _main.OpenTool("setup"); return Task.CompletedTask; }, wide: true));
        }

        _cards.Children.Add(Card("Search", "Every passage, every edition", "search", "Search", () => { _main.OpenTool("search"); return Task.CompletedTask; }));
        _cards.Children.Add(Card("Where Should I Start?", "Works worth translating first", "starting-points", "StartingPoints", () => { _main.OpenTool("starting-points"); return Task.CompletedTask; }));
        _cards.Children.Add(Card("Timeline", "The authors across time", "timeline", "Timeline", () => { _main.OpenTool("timeline"); return Task.CompletedTask; }));
        _cards.Children.Add(Card("All Tools", "Everything the app can do", "settings", "Gallery", () => { _main.OpenTool("gallery"); return Task.CompletedTask; }));

        var passages = 0L;
        try { passages = await new WordIndexRepository().GetTextNodeCountAsync(); }
        catch (Exception) { /* counts are decoration */ }

        _stats.Text = _main.LibraryWorkCount == 0
            ? "Your library is empty."
            : $"{_main.LibraryAuthorCount:N0} authors · {_main.LibraryWorkCount:N0} works · {passages:N0} passages";
    }

    private Button Card(string title, string subtitle, string tileKey, string glyph, Func<Task> action, bool wide = false)
    {
        var tile = Art.Tile(tileKey, glyph, 52);
        tile.VerticalAlignment = VerticalAlignment.Center;
        tile.Margin = new Thickness(0, 0, 14, 0);

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 2 };
        text.Children.Add(new TextBlock { Text = title, Classes = { "h3" }, FontSize = 14 });
        text.Children.Add(new TextBlock { Text = subtitle, Classes = { "caption" }, TextWrapping = TextWrapping.Wrap });

        var row = new DockPanel();
        DockPanel.SetDock(tile, Dock.Left);
        row.Children.Add(tile);
        row.Children.Add(text);

        var button = new Button
        {
            Classes = { "tile" },
            Content = row,
            Tag = wide,
            Height = 82
        };
        FitCard(button);
        button.Click += async (_, _) => await action();
        return button;
    }

    private void UpdateHero()
    {
        var dark = ActualThemeVariant == ThemeVariant.Dark;
        var bitmap = Art.Load(dark ? "welcome-hero-dark.png" : "welcome-hero-light.png");
        _hero.Source = bitmap;
        _hero.IsVisible = bitmap != null;
        _fallback.IsVisible = bitmap == null;
        _hero.Opacity = 0.9;
        FitWash();
    }

    /// <summary>
    /// Until the welcome painting arrives: a warm wash and two opening lines
    /// set large and faint - the Odyssey's invocation and the Aeneid's, the
    /// first words most readers of either language ever met.
    /// </summary>
    private static Panel BuildFallbackArt()
    {
        var panel = new Panel { ClipToBounds = true };

        var wash = new Border();
        wash.Bind(Border.BackgroundProperty, wash.GetResourceObservable("Cc.Window"));
        panel.Children.Add(wash);

        var glow = new Border
        {
            Background = new RadialGradientBrush
            {
                Center = new RelativePoint(0.85, 0.15, RelativeUnit.Relative),
                GradientOrigin = new RelativePoint(0.85, 0.15, RelativeUnit.Relative),
                RadiusX = new RelativeScalar(0.75, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.75, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#40C9A45C"), 0),
                    new GradientStop(Color.Parse("#00C9A45C"), 1)
                }
            }
        };
        panel.Children.Add(glow);

        var greek = new TextBlock
        {
            Text = "ἄνδρα μοι ἔννεπε, μοῦσα",
            FontSize = 72,
            Opacity = 0.07,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, -40, 96),
            Classes = { "display" }
        };
        var latin = new TextBlock
        {
            Text = "arma virumque cano",
            FontSize = 60,
            FontStyle = FontStyle.Italic,
            Opacity = 0.06,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 40, 24),
            Classes = { "display" }
        };
        panel.Children.Add(greek);
        panel.Children.Add(latin);
        return panel;
    }
}
