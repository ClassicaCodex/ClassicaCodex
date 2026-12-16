using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using ClassicaCodex.Core;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Data;
using ClassicaCodex.Data.Repositories;
using ClassicaCodex.Ingestion;
using ClassicaCodex.Mac.Common;
using ClassicaCodex.Mac.Features.Bookmarks;
using ClassicaCodex.Mac.Features.Research;
using ClassicaCodex.Mac.Features.Research.Bench;
using ClassicaCodex.Mac.Features.Research.Bibliography;
using ClassicaCodex.Mac.Features.Research.Echoes;
using ClassicaCodex.Mac.Features.Research.Hypotheses;
using ClassicaCodex.Mac.Features.Research.Inquiry;
using ClassicaCodex.Mac.Features.Settings;
using ClassicaCodex.Mac.Features.Setup;
using ClassicaCodex.Mac.Features.Tags;
using ClassicaCodex.Mac.Features.WorkInfo;
using ClassicaCodex.Mac.Platform;
using ClassicaCodex.Mac.Shell;
using Microsoft.Data.Sqlite;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// A phone shows a dialog as a card narrower than the window it was drawn for,
/// and Settings as a page as narrow as the screen. Neither scrolls sideways,
/// so what does not fit cannot be reached: "Use the library's answer" once ran
/// over Cancel, and "Tag It" off the edge.
/// </summary>
public class PhoneWidthTests
{
    // What a card leaves on an iPhone 402 points wide, and on an Android phone
    // of 360: the screen less the room round the card and the card's own edge.
    private const double Phone = 370;
    private const double NarrowPhone = 328;

    private const string Line = "μῆνιν ἄειδε θεὰ Πηληϊάδεω Ἀχιλῆος";

    [AvaloniaTheory]
    [InlineData(Phone)]
    [InlineData(NarrowPhone)]
    public async Task The_attribution_sheet_keeps_its_buttons_apart_on_a_phone(double width)
    {
        var sheet = new AttributionWindow("Homer", "Iliad", AttributionStatus.Accepted, null, setByUser: true);
        sheet.Show();
        await OnCard(sheet, width);

        AssertButtonsClear(sheet);
        var cancel = Bounds(Named(sheet, "Cancel"), sheet);
        var save = Bounds(Named(sheet, "Save"), sheet);
        sheet.Close();

        Assert.InRange(cancel.Center.Y, save.Center.Y - 1, save.Center.Y + 1);
        Assert.True(save.Left > cancel.Right, "Save is the last button");
    }

    [AvaloniaFact]
    public async Task The_attribution_sheet_has_one_row_of_buttons_on_a_desktop()
    {
        var sheet = new AttributionWindow("Homer", "Iliad", AttributionStatus.Accepted, null, setByUser: true);
        sheet.Show();
        await Screens.Settle(3);

        AssertButtonsClear(sheet);
        var middles = new[] { "Use the library's answer", "Cancel", "Save" }.Select(n => Bounds(Named(sheet, n), sheet).Center.Y).ToList();
        sheet.Close();

        Assert.All(middles, middle => Assert.InRange(middle, middles[0] - 1, middles[0] + 1));
    }

    [AvaloniaTheory]
    [InlineData("tag", Phone)]
    [InlineData("tag", NarrowPhone)]
    [InlineData("bookmark", Phone)]
    [InlineData("bookmark", NarrowPhone)]
    [InlineData("text", Phone)]
    [InlineData("text", NarrowPhone)]
    public async Task A_prompt_fits_the_card_a_phone_gives_it(string prompt, double width)
    {
        SystemWords.OnPhone = true;
        var owner = new Window { Width = 800, Height = 600 };
        try
        {
            owner.Show();
            _ = Ask(prompt, owner);
            await Screens.Settle(3);
            var window = owner.OwnedWindows.Single();
            await OnCard(window, width);

            AssertButtonsClear(window);
            Assert.All(window.GetVisualDescendants().OfType<TextBox>(), box => AssertInside(box, window));
            window.Close();
        }
        finally
        {
            SystemWords.OnPhone = false;
            owner.Close();
        }
    }

    /// <summary>Both notes are kept, so the offer to make a project of them is showing too.</summary>
    [AvaloniaTheory]
    [InlineData(Phone)]
    [InlineData(NarrowPhone)]
    public async Task A_saved_inquiry_keeps_its_buttons_apart_on_a_phone(double width)
    {
        await WithEmptyLibraryAsync(async () =>
        {
            var inquiry = new PassageInquiryWindow(new PassageResearchIdentity(
                1, 1, 1, "Homer", "Iliad", "urn:cts:greekLit:tlg0012.tlg001", "urn:cts:greekLit:tlg0012.tlg001.perseus-grc2", "1.1", Line, "grc"));
            inquiry.Show();
            await Screens.Settle(4);
            foreach (var box in inquiry.GetVisualDescendants().OfType<TextBox>().Where(b => !b.IsReadOnly && b.IsEffectivelyVisible))
                box.Text = "Why is it wrath that comes first?";
            await Screens.Settle(2);
            await inquiry.SaveAsync();
            await OnCard(inquiry, width, 760);

            Assert.True(Named(inquiry, "Turn This into a Research Bench Project").IsEffectivelyVisible);
            AssertButtonsClear(inquiry);

            // Research brings two long buttons of its own, for asking Gemini.
            Named(inquiry, "Research").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Screens.Settle(3);
            Assert.True(Named(inquiry, "Suggest Questions with Gemini").IsEffectivelyVisible);

            // The lower ones scroll in behind the buttons at the foot, which
            // of them depending on the height of the card and of the font.
            foreach (var height in new[] { 620, 650, 690, 760 })
            {
                inquiry.Height = height;
                await Screens.Settle(2);
                AssertButtonsClear(inquiry);
            }

            inquiry.Close();
        });
    }

    [AvaloniaTheory]
    [InlineData(Phone)]
    [InlineData(NarrowPhone)]
    public async Task The_manuscript_review_keeps_its_buttons_on_a_phone(double width)
    {
        var review = new MenotaPlanWindow(new MenotaIngestPlan { FileName = "AM-619-4to.xml", ManuscriptId = "AM 619 4to", Language = "non", Orthography = "diplomatic" });
        review.Show();
        await OnCard(review, width, 760);

        AssertButtonsClear(review);
        review.Close();
    }

    /// <summary>
    /// The four dialogs that list candidates to tick share one table, and its
    /// widest column - the title or passage being judged - had no room at all.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("import", Phone)]
    [InlineData("import", NarrowPhone)]
    [InlineData("evidence", Phone)]
    [InlineData("evidence", NarrowPhone)]
    [InlineData("challenge", Phone)]
    [InlineData("challenge", NarrowPhone)]
    [InlineData("echo", Phone)]
    [InlineData("echo", NarrowPhone)]
    public async Task A_list_of_candidates_can_be_read_and_ticked_on_a_phone(string which, double width)
    {
        await WithEmptyLibraryAsync(async () =>
        {
            SystemWords.OnPhone = true;
            try
            {
                var (window, judged) = await CandidatesAsync(which);
                window.Show();
                await Screens.Settle(4);
                if (window is BibliographyImportWindow import) await import.LoadFileAsync(BibliographyFile());
                await OnCard(window, width, 720);
                Screens.Save(window, $"phone-{which}-{width:0}");

                AssertNothingCut(window);
                Assert.All(judged, text => Assert.Contains(window.GetVisualDescendants().OfType<TextBlock>(),
                    block => block.IsEffectivelyVisible && block.Bounds.Width > 100 && block.Text?.Contains(text, StringComparison.Ordinal) == true));
                Assert.Equal(judged.Length, window.GetVisualDescendants().OfType<CheckBox>().Count(b => b.IsEffectivelyVisible));
                window.Close();
            }
            finally
            {
                SystemWords.OnPhone = false;
            }
        });
    }

    /// <summary>What was ticked stays ticked when the table changes shape, as it does when a tablet's window is resized.</summary>
    [AvaloniaFact]
    public async Task Ticks_survive_a_change_of_width()
    {
        await WithEmptyLibraryAsync(async () =>
        {
            var import = (BibliographyImportWindow)(await CandidatesAsync("import")).Window;
            import.Show();
            await Screens.Settle(4);
            await import.LoadFileAsync(BibliographyFile());
            await Screens.Settle(2);
            var dropped = import.Records.Items[0];
            import.Records.SetChecked(dropped, false);
            var kept = Assert.Single(import.Records.Checked);
            var headers = Headers(import);
            Screens.Save(import, "import-in-a-window");

            await OnCard(import, 500, 720);
            Assert.Same(kept, Assert.Single(import.Records.Checked));
            Assert.Equal(new[] { false, true }, Boxes(import));
            Assert.DoesNotContain("DOI / identifier", Headers(import));
            AssertNothingCut(import);

            import.Width = 1120;
            await Screens.Settle(4);
            Assert.Same(kept, Assert.Single(import.Records.Checked));
            Assert.Equal(new[] { false, true }, Boxes(import));
            Assert.Equal(headers, Headers(import));
            Assert.Contains("DOI / identifier", headers);
            AssertNothingCut(import);
            import.Close();
        });

        static List<bool> Boxes(Window window) => window.GetVisualDescendants().OfType<CheckBox>().Select(b => b.IsChecked == true).ToList();
        static List<string?> Headers(Window window) => window.GetVisualDescendants().OfType<TextBlock>()
            .Where(t => t.IsEffectivelyVisible && t.FindAncestorOfType<ListBox>() is null && t.FindAncestorOfType<CheckTable<BibliographyImportWindow.ImportRow>>() is not null)
            .Select(t => t.Text).ToList();
    }

    /// <summary>The whole screen here, not a card: Settings has a page to itself.</summary>
    [AvaloniaTheory]
    [InlineData(SettingsWindow.General, 402)]
    [InlineData(SettingsWindow.General, 360)]
    [InlineData(SettingsWindow.Reading, 402)]
    [InlineData(SettingsWindow.Reading, 360)]
    [InlineData(SettingsWindow.Ai, 402)]
    [InlineData(SettingsWindow.Ai, 360)]
    [InlineData(SettingsWindow.Voice, 402)]
    [InlineData(SettingsWindow.Voice, 360)]
    [InlineData(SettingsWindow.Library, 402)]
    [InlineData(SettingsWindow.Library, 360)]
    public async Task A_page_of_settings_fits_a_phone(string pane, double width)
    {
        var main = new MainWindow { Width = 1200, Height = 800 };
        main.Show();
        await Screens.Settle();
        SystemWords.OnPhone = true;
        MacDataFolder.OnDevice = true;
        try
        {
            var settings = new SettingsWindow(main, pane);
            settings.Show(main);
            await OnCard(settings, width, 760);
            Screens.Save(settings, $"phone-settings-{pane}-{width:0}");

            AssertNothingCut(settings);
            settings.Close();
        }
        finally
        {
            SystemWords.OnPhone = false;
            MacDataFolder.OnDevice = false;
            main.Close();
        }
    }

    /// <summary>In a window a long line about how things stand is cut short, and the buttons stay where they are.</summary>
    [AvaloniaTheory]
    [InlineData(900, false)]
    [InlineData(Phone, true)]
    public async Task A_line_of_text_beside_the_buttons_goes_above_them_only_on_a_phone(double width, bool above)
    {
        var status = new TextBlock { Text = string.Concat(Enumerable.Repeat("Nothing is saved until you choose to save it. ", 6)), TextTrimming = TextTrimming.CharacterEllipsis };
        var close = new Button { Content = "Close", MinWidth = 84 };
        var save = new Button { Content = "Save", MinWidth = 84 };
        var window = new Window { Width = width, Height = 200, Content = new StackPanel { Children = { new ButtonRow(status, close, save) } } };
        window.Show();
        await Screens.Settle(3);

        var text = Bounds(status, window);
        var button = Bounds(close, window);
        var last = Bounds(save, window);
        window.Close();

        Assert.Equal(above, text.Bottom <= button.Top);
        if (!above) Assert.InRange(text.Right, 1, button.Left);
        Assert.InRange(last.Right, width - 1, width + 1);
    }

    /// <summary>The middle button comes and goes in the inquiry window, and leaves no gap when it has gone.</summary>
    [AvaloniaFact]
    public async Task A_button_that_is_not_showing_takes_no_room()
    {
        var close = new Button { Content = "Close", MinWidth = 84 };
        var hidden = new Button { Content = "Make a project of it", IsVisible = false };
        var save = new Button { Content = "Save", MinWidth = 84 };
        var window = new Window { Width = 500, Height = 200, Content = new StackPanel { Children = { new ButtonRow(null, close, hidden, save) } } };
        window.Show();
        await Screens.Settle(3);
        var gap = Bounds(save, window).Left - Bounds(close, window).Right;
        hidden.IsVisible = true;
        await Screens.Settle(3);
        AssertButtonsClear(window);
        var shown = hidden.Bounds.Width;
        window.Close();

        Assert.Equal(8, gap, 1);
        Assert.True(shown > 0);
    }

    /// <summary>
    /// The longest things a status line says, above the buttons of a dialog and
    /// along the foot of a tool. A phone shows all of it; a window keeps it to a
    /// line, so that nothing above it moves.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(Phone, true)]
    [InlineData(NarrowPhone, true)]
    [InlineData(700, false)]
    public async Task A_status_line_is_whole_on_a_phone_and_one_line_in_a_window(double width, bool phone)
    {
        const string said = "Created the selected AI-proposed project with reviewable questions, hypotheses, experiments, and reading leads.";
        var beside = Ui.Status();
        var along = Ui.Status();
        beside.Text = along.Text = "Ready.";
        var bar = Ui.ButtonBar(beside, new Button { Content = "Close", MinWidth = 84 }, new Button { Content = "Import Selected" });
        var strip = Ui.StatusBar(along);
        var window = new Window { Width = width, Height = 400, Content = new StackPanel { Children = { bar, strip } } };
        window.Show();
        await Screens.Settle(3);
        var before = strip.Bounds.Height;

        // Set once it is showing, as a tool does when a step is done.
        beside.Text = along.Text = said;
        await Screens.Settle(3);

        AssertButtonsClear(window);
        foreach (var line in new[] { beside, along })
        {
            if (phone) Assert.DoesNotContain(line.TextLayout.TextLines, l => l.HasCollapsed);
            Assert.Equal(phone, line.TextLayout.TextLines.Count > 1);
            Assert.True(line.TextLayout.Height <= line.Bounds.Height + 1, "The last of it is cut off.");
            Assert.True(Bounds(line, window).Right <= width);
        }

        if (!phone) Assert.Equal(before, strip.Bounds.Height);
        Assert.True(Bounds(strip, window).Top >= Bounds(bar, window).Bottom - 1);
        window.Close();
    }

    private static Task Ask(string prompt, Window owner) => prompt switch
    {
        "tag" => TagPrompt.AskAsync(owner, Line),
        "bookmark" => BookmarkPrompt.AskAsync(owner, Line),
        _ => TextPrompt.Ask(owner, "Translate This Work", "Name your translation:", "My Iliad")
    };

    /// <summary>The window at the width of a phone's card, as high as it needs unless told.</summary>
    private static async Task OnCard(Window window, double width, double? height = null)
    {
        await Screens.Settle(3);
        window.MinWidth = window.MinHeight = 0;
        if (height is { } tall) window.Height = tall;
        else window.SizeToContent = SizeToContent.Height;
        window.Width = width;
        await Screens.Settle(4);
        Assert.Equal(width, window.Bounds.Width, 1);
    }

    private static void AssertButtonsClear(Window window)
    {
        var buttons = window.GetVisualDescendants().OfType<Button>()
            .Where(b => b.IsEffectivelyVisible && b.TemplatedParent is null or ContentControl && b.FindAncestorOfType<ScrollBar>() is null)
            .ToList();
        Assert.True(buttons.Count > 1);

        foreach (var button in buttons) AssertInside(button, window);

        for (var i = 0; i < buttons.Count; i++)
        for (var j = i + 1; j < buttons.Count; j++)
        {
            var both = Drawn(buttons[i], buttons[j], window).Intersect(Drawn(buttons[j], buttons[i], window));
            Assert.False(both.Width > 0.5 && both.Height > 0.5,
                $"“{Label(buttons[i])}” and “{Label(buttons[j])}” overlap by {both.Width:0} by {both.Height:0}");
        }
    }

    /// <summary>
    /// Every control is drawn at its whole width, whatever holds it, and every
    /// text has room. Says which are not by their label - never by what is in a
    /// box, because two of them are for API keys.
    /// </summary>
    private static void AssertNothingCut(Window window)
    {
        var faults = new List<string>();
        foreach (var control in window.GetVisualDescendants().OfType<Control>()
                     .Where(c => c is TextBlock or Button or ComboBox or TextBox or Slider && c.IsEffectivelyVisible)
                     .Where(c => c.FindAncestorOfType<ScrollBar>() is null && c.FindAncestorOfType<TextBox>() is null))
        {
            if (control is TextBlock { Text: null or "" }) continue;
            var left = 0d;
            var right = control.Bounds.Width;
            foreach (var holder in control.GetVisualAncestors().OfType<Control>().Where(a => a.ClipToBounds || a == window))
            {
                var start = control.TranslatePoint(default, holder)!.Value.X;
                left = Math.Max(left, -start);
                right = Math.Min(right, holder.Bounds.Width - start);
            }

            if (right - left < control.Bounds.Width - 1) faults.Add($"“{Label(control)}” shows {Math.Max(0, right - left):0} of its {control.Bounds.Width:0}");
            else if (control.Bounds.Width < 1) faults.Add($"“{Label(control)}” has no room");
            else if (control is TextBlock { TextTrimming: var trimming } text && trimming == TextTrimming.None && text.TextLayout.Width > text.Bounds.Width + 1)
                faults.Add($"“{Label(control)}” needs {text.TextLayout.Width:0} and has {text.Bounds.Width:0}");
        }

        Assert.True(faults.Count == 0, $"At {window.Bounds.Width:0} wide: " + string.Join("; ", faults));
    }

    private static void AssertInside(Control control, Window window)
    {
        var bounds = Bounds(control, window);
        Assert.True(bounds.Left >= 0 && bounds.Right <= window.Bounds.Width,
            $"“{Label(control)}” runs from {bounds.Left:0} to {bounds.Right:0} on a card {window.Bounds.Width:0} wide");
    }

    private static Rect Bounds(Control control, Window window) =>
        new(control.TranslatePoint(default, window)!.Value, control.Bounds.Size);

    /// <summary>
    /// Where a control is drawn, for setting against another. What scrolls is
    /// drawn only inside what it scrolls in, and is not over a button below
    /// that. Two that scroll together are compared whole, because both can be
    /// out of sight and still be one over the other.
    /// </summary>
    private static Rect Drawn(Control control, Control other, Window window) =>
        control.GetVisualAncestors().OfType<Control>()
            .Where(holder => holder.ClipToBounds && !holder.IsVisualAncestorOf(other))
            .Aggregate(Bounds(control, window), (drawn, holder) => drawn.Intersect(Bounds(holder, window)));

    private static Button Named(Window window, string label) =>
        window.GetVisualDescendants().OfType<Button>().Single(b => Label(b) == label);

    private static string Label(Control control) =>
        control is TextBox box
            ? box.PlaceholderText ?? "a text box"
            : control is TextBlock block ? block.Text ?? string.Empty
            : control is Slider ? "a slider"
            : string.Concat(control.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text));

    /// <summary>One of the dialogs with a table of candidates, and the part of each that is being judged.</summary>
    private static async Task<(Window Window, string[] Judged)> CandidatesAsync(string which)
    {
        switch (which)
        {
            case "import":
                var project = new ResearchProject { Name = "The last argument for immortality" };
                var research = new ResearchRepository();
                project.ResearchProjectId = await research.SaveProjectAsync(project);
                await research.SaveQuestionAsync(new ResearchQuestion
                {
                    ResearchProjectId = project.ResearchProjectId,
                    Text = "Does the final proof show that the soul is indestructible, or only that it is deathless while it lasts?"
                });
                return (new BibliographyImportWindow(project), new[] { "The Final Proof of the Immortality", "Plato: Phaedo" });

            case "evidence":
                return (new EvidenceReviewWindow(new[]
                {
                    new EvidenceCandidatePreview("The watchman", "1", "urn:test:1", "θεοὺς μὲν αἰτῶ τῶνδ᾽ ἀπαλλαγὴν πόνων", EvidenceRelationship.Contextualizes, null, "medium", "Opens the waiting."),
                    new EvidenceCandidatePreview("The beacon", "22", "urn:test:22", "ὦ χαῖρε λαμπτήρ", EvidenceRelationship.Contradicts, null, "medium", "Joy before the fall.")
                }, "gemini-test", 1, challengeTheory: false), new[] { "θεοὺς μὲν αἰτῶ", "ὦ χαῖρε λαμπτήρ" });

            case "challenge":
                return (new HypothesisChallengeReviewWindow(new GeminiHypothesisChallengeResult("gemini-test", "prompt", new[]
                {
                    new HypothesisChallengeProposal("rivalHypothesis", "A later interpolation", "The beacon speech is post-Aeschylean.", "Its diction is unusual.", "", "", ""),
                    new HypothesisChallengeProposal("experiment", "Count rare words", "Compare the beacon speech's vocabulary.", "Discriminates the rivals.", "Stylometry", "Ordinary rates.", "A cluster of late forms.")
                })), new[] { "The beacon speech is post-Aeschylean", "Compare the beacon speech's vocabulary" });

            default:
                var source = new PassageResearchIdentity(1, 1, 1, "Aeschylus", "Libation Bearers", "urn:cts:greekLit:tlg0085.tlg006",
                    "urn:cts:greekLit:tlg0085.tlg006.perseus-grc2", "1", Line, "grc");
                return (new EchoCaptureWindow(new EchoCaptureRequest(ResearchEchoMethod.RareWordOverlap, source, "Orestes in the Odyssey",
                    "Homer, Odyssey", "Rare-word overlap", null, null, null, new[]
                    {
                        new EchoCaptureCandidate(2, 29, "Homer", "Odyssey", "1.29", "μνήσατο γὰρ κατὰ θυμὸν ἀμύμονος Αἰγίσθοιο", 0.9, null, "Orestes' revenge held up as a model."),
                        new EchoCaptureCandidate(2, 30, "Homer", "Odyssey", "1.30", "τόν ῥ᾽ Ἀγαμεμνονίδης τηλεκλυτὸς ἔκταν᾽ Ὀρέστης", 0.8, null, null)
                    })), new[] { "μνήσατο γὰρ κατὰ θυμὸν", "τηλεκλυτὸς ἔκταν᾽" });
        }
    }

    /// <summary>Two records beside the library the test is using, which goes when that does.</summary>
    private static string BibliographyFile()
    {
        var path = Path.Combine(Path.GetDirectoryName(DbConnectionFactory.DatabasePath)!, "phaedo.bib");
        File.WriteAllText(path, """
            @article{frede1978,
              author = {Frede, Dorothea},
              title = {The Final Proof of the Immortality of the Soul in Plato's Phaedo 102a-107a},
              journal = {Phronesis},
              year = {1978},
              doi = {10.1163/156852878X00028}
            }
            @book{gallop1975,
              author = {Gallop, David},
              title = {Plato: Phaedo},
              publisher = {Clarendon Press},
              year = {1975}
            }
            """);
        return path;
    }

    private static async Task WithEmptyLibraryAsync(Func<Task> test)
    {
        var previousLibrary = DbConnectionFactory.DatabasePath;
        var folder = Path.Combine(Path.GetTempPath(), "classicacodex-phone-width-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            DbConnectionFactory.Configure(Path.Combine(folder, "library.db"), remember: false);
            await SchemaInitializer.EnsureSchemaAsync();
            await test();
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (previousLibrary != null) DbConnectionFactory.Configure(previousLibrary, remember: false);
            else Screens.ForgetLibrary();
            Directory.Delete(folder, recursive: true);
        }
    }
}
