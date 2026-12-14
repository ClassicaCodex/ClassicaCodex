using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ClassicaCodex.Core;
using ClassicaCodex.Mac.Common;
using ClassicaCodex.Mac.Platform;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// The main page on a small screen: an iPhone, or the iPad app in a narrow
/// Split View.
///
/// On an iPhone, and on an iPad narrower than <see cref="NarrowWidth"/>, the
/// library is a page of its own, over the reader, rather than a column beside
/// it, and choosing a work, or Done, puts the reader back. A phone on its side
/// has room for the two reader pages or for the library beside them, not both.
///
/// Narrower than <see cref="NarrowWidth"/>, on either:
///
/// - the reader shows one of its two pages at a time, with a switch between
///   them above it, and a linked page is brought to the same place when it is
///   switched to;
/// - the toolbar keeps the library, Back, Forward, Search and the tools, and
///   puts the rest under More.
///
/// An iPad wider than that is not changed by anything here. None of it is
/// saved: the sidebar's width, whether it shows and how the two pages share
/// the width are the wide layout's settings.
/// </summary>
public partial class MainWindow
{
    /// <summary>
    /// Two reader pages need about 300 points each to set a line of verse
    /// without breaking its words. The smallest iPad, held upright, is 744
    /// points wide; an iPhone on its side is 874 or more.
    /// </summary>
    internal const double NarrowWidth = 700;

    private bool _narrow;
    private bool _libraryPageOpen;

    /// <summary>The library is a page rather than a column: see the class summary.</summary>
    private bool LibraryIsPage => _narrow || SystemWords.OnPhone;
    private bool _showingTranslation;

    private Border? _pageSwitch;
    private ToggleButton? _originalTab;
    private ToggleButton? _translationTab;
    private GridSplitter? _readerSplitter;
    private Control? _contentColumn;
    private Control? _libraryBar;
    private Button? _moreButton;

    /// <summary>The two pages' widths in the wide layout, kept while the narrow one replaces them.</summary>
    private (GridLength Original, GridLength Translation)? _wideShares;

    partial void ArrangeForDevice()
    {
        // A row above the reader's pages for the switch between them.
        _readerView.RowDefinitions = new RowDefinitions("Auto,*");
        foreach (var child in _readerView.Children) Grid.SetRow(child, 1);
        _readerSplitter = _readerView.Children.OfType<GridSplitter>().FirstOrDefault();

        _pageSwitch = BuildPageSwitch();
        Grid.SetColumnSpan(_pageSwitch, 3);
        _readerView.Children.Add(_pageSwitch);

        _contentColumn = Columns.Children.OfType<Control>().FirstOrDefault(c => Grid.GetColumn(c) == 2);

        _libraryBar = BuildLibraryBar();
        if (SidebarHost.Child is DockPanel sidebarDock) sidebarDock.Children.Insert(0, _libraryBar);

        _moreButton = new Button { Classes = { "toolbar" }, Content = new PathIcon { Data = Glyphs.Get("Dots") }, Flyout = BuildMoreMenu() };
        ToolbarRight.Children.Add(_moreButton);

        SizeChanged += (_, e) =>
        {
            var narrow = e.NewSize.Width > 0 && e.NewSize.Width < NarrowWidth;
            if (narrow == _narrow) return;

            // The page that was hidden stayed where it was; with the two
            // linked, it is brought to where the other has got to.
            var shown = _showingTranslation ? _translationPane : _originalPane;
            var top = _narrow && _panesLinked ? shown.NodeAt(shown.TopIndex) : null;

            _narrow = narrow;
            _libraryPageOpen = false;

            // The sidebar as the settings have it, which ends by arranging the
            // rest for the new width.
            ApplySidebarVisibility();

            if (top == null) return;
            var other = Counterpart(shown);
            var row = RowCiting(other, top.CitationRef);
            if (row >= 0) Dispatcher.UIThread.Post(() => other.ScrollToTop(row), DispatcherPriority.Background);
        };

        ArrangeForWidth();
    }

    partial void ArrangeForWidth()
    {
        // Called once by the constructor before the page has its parts.
        if (_pageSwitch == null) return;

        ArrangeLibrary();
        ArrangeReader();
        ArrangeToolbar();
    }

    partial void ToggleLibraryPage(ref bool handled)
    {
        if (!LibraryIsPage) return;

        handled = true;
        SetLibraryPage(!_libraryPageOpen);
    }

    partial void LayoutIsTemporary(ref bool temporary) => temporary |= _narrow || _libraryPageOpen;

    partial void ReaderRequested()
    {
        if (_libraryPageOpen) SetLibraryPage(false);
    }

    /// <summary>A jump landed on a line in this page: it has to be the one showing.</summary>
    partial void PassageShown(ReaderPane pane)
    {
        if (!_narrow) return;

        var translation = ReferenceEquals(pane, _translationPane);
        if (translation != _showingTranslation) ShowReaderPage(translation, follow: false);
    }

    private void SetLibraryPage(bool open)
    {
        _libraryPageOpen = open;
        ArrangeLibrary();
    }

    /// <summary>A column beside the reader; or a page over it, or nothing.</summary>
    private void ArrangeLibrary()
    {
        var columns = Columns.ColumnDefinitions;
        _libraryBar!.IsVisible = LibraryIsPage;

        if (!LibraryIsPage)
        {
            // ApplySidebarVisibility has already set the sidebar's own column.
            columns[2].Width = new GridLength(1, GridUnitType.Star);
            if (_contentColumn != null) _contentColumn.IsVisible = true;
            return;
        }

        SidebarSplitter.IsVisible = false;
        SidebarHost.IsVisible = _libraryPageOpen;
        columns[0].Width = _libraryPageOpen ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        columns[2].Width = _libraryPageOpen ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        if (_contentColumn != null) _contentColumn.IsVisible = !_libraryPageOpen;
    }

    /// <summary>Both pages and the splitter when wide; the chosen page under the switch when narrow.</summary>
    private void ArrangeReader()
    {
        var columns = _readerView.ColumnDefinitions;
        _pageSwitch!.IsVisible = _narrow;

        if (_narrow)
        {
            _wideShares ??= (columns[0].Width, columns[2].Width);
            columns[0].Width = _showingTranslation ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
            columns[1].Width = new GridLength(0);
            columns[2].Width = _showingTranslation ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            _readerView.Margin = new Thickness(10, 8, 10, 10);
        }
        else
        {
            if (_wideShares is { } shares)
            {
                columns[0].Width = shares.Original;
                columns[2].Width = shares.Translation;
                _wideShares = null;
            }

            columns[1].Width = new GridLength(14);
            _readerView.Margin = new Thickness(18, 16, 18, 18);
        }

        _originalPane.IsVisible = !_narrow || !_showingTranslation;
        _translationPane.IsVisible = !_narrow || _showingTranslation;
        if (_readerSplitter != null) _readerSplitter.IsVisible = !_narrow;

        _originalTab!.IsChecked = !_showingTranslation;
        _translationTab!.IsChecked = _showingTranslation;
    }

    /// <summary>
    /// Switches the reader to one of its pages. With the pages linked, the one
    /// switched to opens where the other was: it was hidden, so it did not
    /// follow the scrolling.
    /// </summary>
    private void ShowReaderPage(bool translation, bool follow = true)
    {
        if (translation == _showingTranslation)
        {
            ArrangeReader();
            return;
        }

        var leaving = translation ? _originalPane : _translationPane;
        var arriving = translation ? _translationPane : _originalPane;
        var top = leaving.NodeAt(leaving.TopIndex);

        _showingTranslation = translation;
        ArrangeReader();

        if (!follow || !_panesLinked || top == null) return;
        var row = RowCiting(arriving, top.CitationRef);
        if (row < 0) return;

        Dispatcher.UIThread.Post(() => arriving.ScrollToTop(row), DispatcherPriority.Background);
    }

    /// <summary>
    /// The row of <paramref name="pane"/> holding the passage another edition
    /// cites as <paramref name="citationRef"/>: the passage of that number, or
    /// else the last one starting before it. A translation of a play is cut
    /// into speeches and paragraphs, not lines - line 40 of the Greek is in
    /// the paragraph that starts at line 37 - and the rows of the two pages
    /// do not correspond one to one. -1 if nothing in the pane is numbered
    /// the same way.
    /// </summary>
    private static int RowCiting(ReaderPane pane, string citationRef)
    {
        var wanted = PassageAligner.ExtractPassageRef(citationRef).Split('.');
        var found = -1;

        for (var row = 0; row < pane.Count; row++)
        {
            if (pane.NodeAt(row) is not { } node) continue;

            var order = CompareCitations(PassageAligner.ExtractPassageRef(node.CitationRef).Split('.'), wanted);
            if (order == null) continue;
            if (order > 0) break;

            found = row;
            if (order == 0) break;
        }

        return found;
    }

    /// <summary>
    /// 1.10 after 1.9, a chapter before its own sections. Null where the two
    /// are not numbered alike - a speaker's name, a preface - and so say
    /// nothing about each other's place.
    /// </summary>
    private static int? CompareCitations(string[] a, string[] b)
    {
        for (var i = 0; i < Math.Min(a.Length, b.Length); i++)
        {
            var aNumber = int.TryParse(a[i], out var x);
            var bNumber = int.TryParse(b[i], out var y);
            if (aNumber != bNumber) return null;

            var order = aNumber ? x.CompareTo(y) : string.CompareOrdinal(a[i], b[i]);
            if (order != 0) return order;
        }

        return a.Length.CompareTo(b.Length);
    }

    /// <summary>On a narrow screen the toolbar has room for five buttons and the title.</summary>
    private void ArrangeToolbar()
    {
        foreach (var button in new Control[] { BookmarksButton, TagsButton, LinkPanesButton, TextSizeButton, AppearanceButton })
            button.IsVisible = !_narrow;

        _moreButton!.IsVisible = _narrow;
    }

    /// <summary>Original and Translation, drawn as the sidebar draws Library and Tools.</summary>
    private Border BuildPageSwitch()
    {
        _originalTab = PageTab("Original");
        _translationTab = PageTab("Translation");
        _originalTab.Click += (_, _) => ShowReaderPage(translation: false);
        _translationTab.Click += (_, _) => ShowReaderPage(translation: true);

        var segment = new Border
        {
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(2),
            Margin = new Thickness(0, 0, 0, 8),
            IsVisible = false,
            Child = new UniformGrid { Columns = 2, Children = { _originalTab, _translationTab } }
        };
        segment.Bind(Border.BackgroundProperty, segment.GetResourceObservable("Cc.Hover"));
        return segment;

        static ToggleButton PageTab(string label) => new()
        {
            Content = new TextBlock { Text = label, FontWeight = FontWeight.Medium },
            Classes = { "segment" },
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(6, 4),
            CornerRadius = new CornerRadius(6)
        };
    }

    /// <summary>The library page's way back to the reader without choosing a work.</summary>
    private Control BuildLibraryBar()
    {
        var done = new Button
        {
            Content = "Done",
            FontWeight = FontWeight.SemiBold,
            MinHeight = 44,
            MinWidth = 80,
            Padding = new Thickness(12, 0),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent
        };
        done.Click += (_, _) => SetLibraryPage(false);

        var bar = new Panel { MinHeight = 48, IsVisible = false, Children = { done } };
        DockPanel.SetDock(bar, Dock.Top);
        return bar;
    }

    /// <summary>What the narrow toolbar has no room for.</summary>
    private MenuFlyout BuildMoreMenu()
    {
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedRight };

        menu.Items.Add(Item("Bookmarks", "Bookmarks", () => OpenTool("bookmarks")));
        menu.Items.Add(Item("Tags", "Tags", () => OpenTool("tags")));

        // After the menu has gone, or the two would be on screen together.
        menu.Items.Add(Item("Text Size", "TextSize", () =>
            Dispatcher.UIThread.Post(() => BuildTextSizeFlyout().ShowAt(_moreButton!))));

        var appearance = new MenuItem { Header = "Appearance", Icon = Glyphs.Icon("Appearance"), MinHeight = 44 };
        foreach (var (label, choice) in new[]
                 {
                     (SystemWords.Say("Follow macOS"), AppearanceChoice.System),
                     ("Parchment (light)", AppearanceChoice.Light),
                     ("Lamplight (dark)", AppearanceChoice.Dark)
                 })
        {
            var option = new MenuItem { Header = label, ToggleType = MenuItemToggleType.Radio, GroupName = "phone-appearance", MinHeight = 44 };
            option.Click += (_, _) => ApplyAppearance(choice);
            appearance.Items.Add(option);
        }

        menu.Items.Add(appearance);
        menu.Opening += (_, _) =>
        {
            var index = (int)MacSettings.Current.Appearance;
            for (var i = 0; i < appearance.Items.Count; i++)
                ((MenuItem)appearance.Items[i]!).IsChecked = i == index;
        };

        return menu;

        static MenuItem Item(string header, string glyph, Action action)
        {
            var item = new MenuItem { Header = header, Icon = Glyphs.Icon(glyph), MinHeight = 44 };
            item.Click += (_, _) => action();
            return item;
        }
    }
}
