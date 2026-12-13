using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.VisualTree;
using ClassicaCodex.Core.Bfm;
using ClassicaCodex.Data;
using ClassicaCodex.Data.Repositories;
using ClassicaCodex.Ingestion;
using ClassicaCodex.Ingestion.AiTranslations;
using ClassicaCodex.Mac.Common;
using ClassicaCodex.Mac.Features.Setup;
using ClassicaCodex.Mac.Shell;
using ClassicaCodex.UI;
using Xunit;
using Git = LibGit2Sharp;
using Models = ClassicaCodex.Core.Models;

namespace ClassicaCodex.Mac.Tests.Features;

/// <summary>
/// Setup points the one static library connection at file after file, so
/// these run on their own rather than beside tests reading the sample library.
/// </summary>
[CollectionDefinition("Setup", DisableParallelization = true)]
public sealed class SetupCollection
{
}

[Collection("Setup")]
public class SetupTests
{
    private const string SparseCloneRoot =
        "/tmp/claude-0/-home-user-ClassicaCodex/1abf1c29-957a-5f3b-874f-f652d21d2070/scratchpad/corpus";

    [AvaloniaFact]
    public async Task Guided_steps_come_from_the_catalogue_including_the_newest_collections()
    {
        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();

        var main = await scratch.MainAsync();
        var guided = new GuidedSetupWindow(main);
        guided.Show(main);
        await Screens.Settle();

        var catalogue = SetupDataSourceCatalog.Build(
            new AuthorRepository(), new LemmaRepository(), new DefinitionRepository(), new ArtifactRepository(), new EditionRepository());

        // Every source, in the catalogue's order, and nothing else - the
        // window presents the catalogue rather than a list of its own.
        Assert.Equal(catalogue.Select(s => s.Title), guided.Sources.Select(s => s.Title));
        Assert.Equal(catalogue.Count + 5, guided.TotalSteps);
        Assert.Equal(guided.FirstSourceStepIndex + catalogue.Count, guided.WordIndexStepIndex);

        // The angels-and-demons collections, the most recent the catalogue
        // has gained, are steps here without anything on the Mac naming them.
        foreach (var newest in new[] { "The Goetia", "Pseudo-Dionysius", "Aquinas", "The Quran", "Rabbinic texts", "Pseudepigrapha", "Early English Books", "The Hebrew Bible" })
            Assert.Contains(guided.Sources, s => s.Title.StartsWith(newest, StringComparison.Ordinal));

        Screens.Save(guided, "setup-guided-01-welcome");

        await guided.GoToStepAsync(GuidedSetupWindow.DatabaseStepIndex);
        Assert.Equal(GuidedSetupWindow.DatabaseStepIndex, guided.CurrentStep);
        Assert.Equal(StepState.Complete, guided.StateOfStep(GuidedSetupWindow.DatabaseStepIndex));
        Assert.StartsWith("Ready:", guided.StatusText);
        Screens.Save(guided, "setup-guided-02-library-file");

        // The Menota step, which is the one with links, a readiness check, a
        // folder on screen and a second button.
        var menota = guided.Sources.ToList().FindIndex(s => MenotaReview.IsReviewStep(s));
        Assert.True(menota >= 0);
        await guided.GoToStepAsync(guided.FirstSourceStepIndex + menota);
        Assert.Equal("Download & Install", guided.ActionText);
        Screens.Save(guided, "setup-guided-04-menota");

        await guided.GoToStepAsync(guided.FirstSourceStepIndex + guided.Sources.ToList().FindIndex(s => s.Title.StartsWith("Patrologia", StringComparison.Ordinal)));
        Screens.Save(guided, "setup-guided-05-longest-description");

        await guided.GoToStepAsync(guided.FinishStepIndex);
        Screens.Save(guided, "setup-guided-07-finish");

        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        await guided.GoToStepAsync(guided.FirstSourceStepIndex + menota);
        await Screens.Settle(3);
        Screens.Save(guided, "setup-guided-04-menota-dark");
        await guided.GoToStepAsync(0);
        await Screens.Settle(3);
        Screens.Save(guided, "setup-guided-01-welcome-dark");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;

        await CloseAsync(guided);
        main.Close();
    }

    /// <summary>
    /// On an iPad, Download & Install does the whole Menota step, so Review &
    /// Import - a form per manuscript, made for a desktop - is neither offered
    /// nor named there. A Mac keeps it.
    /// </summary>
    [AvaloniaFact]
    public async Task The_Menota_step_offers_Review_and_Import_on_a_Mac_and_not_on_an_iPad()
    {
        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();
        var main = await scratch.MainAsync();

        foreach (var onDevice in new[] { false, true })
        {
            MacDataFolder.OnDevice = onDevice;
            try
            {
                var guided = new GuidedSetupWindow(main);
                guided.Show(main);
                await Screens.Settle();

                var menota = guided.Sources.ToList().FindIndex(s => MenotaReview.IsReviewStep(s));
                await guided.GoToStepAsync(guided.FirstSourceStepIndex + menota);

                Assert.Equal("Download & Install", guided.ActionText);
                Assert.Equal(onDevice ? null : "Review & Import", guided.SecondaryText);
                Assert.Equal(!onDevice, guided.DescriptionText.Contains("Review & Import", StringComparison.Ordinal));
                Assert.Contains("is left out of the import", guided.DescriptionText);

                await CloseAsync(guided);
            }
            finally
            {
                MacDataFolder.OnDevice = false;
            }
        }

        main.Close();
    }

    [AvaloniaFact]
    public async Task Readiness_reflects_an_empty_library_and_the_sample_one()
    {
        using var scratch = new Scratch();

        // An empty library: every collection still to do, nothing partly
        // done, and the index not built - rings, not crosses.
        await scratch.FreshLibraryAsync();
        var main = await scratch.MainAsync();
        var guided = new GuidedSetupWindow(main);
        guided.Show(main);
        await guided.RefreshAllCompletionAsync();
        await guided.GoToStepAsync(guided.FirstSourceStepIndex);

        for (var i = 0; i < guided.Sources.Count; i++)
            Assert.Equal(StepState.Pending, guided.StateOfStep(guided.FirstSourceStepIndex + i));
        Assert.Equal("Not loaded yet.", guided.StatusText);
        Assert.Equal("Download & Install", guided.ActionText);

        await guided.GoToStepAsync(guided.WordIndexStepIndex);
        Assert.Equal(StepState.Pending, guided.StateOfStep(guided.WordIndexStepIndex));
        Assert.Equal("Not built yet.", guided.StatusText);
        Assert.Equal("Build Word Index", guided.ActionText);
        Screens.Save(guided, "setup-guided-06-word-index-empty");
        await CloseAsync(guided);
        main.Close();

        if (scratch.SampleCopy() is not { } sample) return;

        // The sample library has both dictionaries, Greek and Latin lemma data
        // and a finished word index - and texts that were ingested without a
        // collection stamp, which is what an install that predates the stamp
        // looks like, so those steps rightly still offer to install.
        DbConnectionFactory.Configure(sample, remember: false);
        await SchemaInitializer.EnsureSchemaAsync();
        main = await scratch.MainAsync();
        guided = new GuidedSetupWindow(main);
        guided.Show(main);
        await guided.RefreshAllCompletionAsync();
        await guided.GoToStepAsync(guided.CurrentStep);

        int Step(string title) => guided.FirstSourceStepIndex + guided.Sources.ToList().FindIndex(s => s.Title.StartsWith(title, StringComparison.Ordinal));

        Assert.Equal(StepState.Complete, guided.StateOfStep(Step("Dictionaries")));
        Assert.Equal(StepState.Complete, guided.StateOfStep(Step("Greek Lemma Data")));
        Assert.Equal(StepState.Complete, guided.StateOfStep(Step("Latin Lemma Data")));
        // The sample's Perseus texts are a sparse clone, but the tool that
        // builds it stamps their collection as setup does once an ingest has
        // finished - so setup counts the step done, as it would for any
        // library whose Greek ingest completed. A collection never installed
        // is still waiting.
        Assert.Equal(StepState.Complete, guided.StateOfStep(Step("Ancient Greek Texts")));
        Assert.Equal(StepState.Pending, guided.StateOfStep(Step("The Goetia")));

        await guided.GoToStepAsync(Step("Dictionaries"));
        Assert.Equal("Already loaded.", guided.StatusText);
        Assert.Equal("Re-download & Re-install", guided.ActionText);
        Screens.Save(guided, "setup-guided-03-source-loaded");

        await guided.GoToStepAsync(guided.WordIndexStepIndex);
        Assert.Equal(StepState.Complete, guided.StateOfStep(guided.WordIndexStepIndex));
        Assert.StartsWith("Up to date - ", guided.StatusText);
        Assert.Equal("Rebuild Index", guided.ActionText);
        Screens.Save(guided, "setup-guided-06-word-index-sample");

        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        await guided.GoToStepAsync(Step("Dictionaries"));
        await Screens.Settle(3);
        Screens.Save(guided, "setup-guided-03-source-loaded-dark");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        await CloseAsync(guided);

        // Advanced Setup reads the same answers from the same catalogue.
        var advanced = new AdvancedSetupWindow(main);
        advanced.Show(main);
        await Screens.Settle(10);
        var titles = Enumerable.Range(0, advanced.RowCount).Select(advanced.RowTitle).ToList();
        Assert.Equal(StepState.Complete, advanced.RowState(titles.FindIndex(t => t.StartsWith("Dictionaries", StringComparison.Ordinal))));
        Assert.Equal(StepState.Complete, advanced.RowState(titles.FindIndex(t => t.StartsWith("Ancient Greek Texts", StringComparison.Ordinal))));
        Assert.Equal(StepState.Pending, advanced.RowState(titles.FindIndex(t => t.StartsWith("The Goetia", StringComparison.Ordinal))));
        Screens.Save(advanced, "setup-advanced-sample");
        advanced.GetVisualDescendants().OfType<ScrollViewer>().First().ScrollToEnd();
        await Screens.Settle(3);
        Screens.Save(advanced, "setup-advanced-sample-bottom");
        advanced.GetVisualDescendants().OfType<ScrollViewer>().First().ScrollToHome();
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        await Screens.Settle(3);
        Screens.Save(advanced, "setup-advanced-sample-dark");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        advanced.Close();

        // The word index on its own, with the out-of-date logic.
        var index = new WordIndexWindow();
        index.Show(main);
        await index.RefreshStatusAsync();
        Assert.Equal(StepState.Complete, index.State);
        Assert.StartsWith("Up to date - ", index.StatusText);
        Screens.Save(index, "setup-word-index");
        index.Close();

        main.Close();
    }

    [AvaloniaFact]
    public void Data_folder_proposal_avoids_synced_folders()
    {
        using var scratch = new Scratch();
        var home = scratch.Home;
        var cloudDocs = Path.Combine(home, "Library", "Mobile Documents", "com~apple~CloudDocs");
        var inDocuments = Path.Combine(home, "Documents", "ClassicaCodexData");
        var onDesktop = Path.Combine(home, "Desktop", "Downloads for Codex");

        // Desktop & Documents off: an ordinary Documents folder is just a folder.
        Assert.Null(MacDataFolder.SyncedBy(inDocuments, home));
        Assert.Null(MacDataFolder.SyncedBy(onDesktop, home));

        // On: iCloud Drive has grown a Documents and a Desktop of its own.
        Directory.CreateDirectory(Path.Combine(cloudDocs, "Documents"));
        Directory.CreateDirectory(Path.Combine(cloudDocs, "Desktop"));
        Assert.Equal("iCloud Drive", MacDataFolder.SyncedBy(inDocuments, home)?.Service);
        Assert.Contains("Desktop & Documents", MacDataFolder.SyncedBy(inDocuments, home)?.Reason);
        Assert.Equal("iCloud Drive", MacDataFolder.SyncedBy(onDesktop, home)?.Service);
        Assert.Null(MacDataFolder.SyncedBy(Path.Combine(home, "DocumentsOld", "x"), home));

        // iCloud Drive itself, and the File Provider folders other services use.
        Assert.Equal("iCloud Drive", MacDataFolder.SyncedBy(Path.Combine(cloudDocs, "Codex"), home)?.Service);
        Assert.Equal("Google Drive", MacDataFolder.SyncedBy(Path.Combine(home, "Library", "CloudStorage", "GoogleDrive-reader@example.com", "My Drive", "x"), home)?.Service);
        Assert.Equal("Dropbox", MacDataFolder.SyncedBy(Path.Combine(home, "Library", "CloudStorage", "Dropbox", "x"), home)?.Service);

        // What the Mac proposes is never synced, whatever iCloud is doing.
        var proposal = MacDataFolder.Unsynced(home);
        Assert.Equal(Path.Combine(home, "ClassicaCodexData"), proposal);
        Assert.Null(MacDataFolder.SyncedBy(proposal, home));

        // With nothing chosen, that is what setup adopts - unless the shared
        // default already holds downloads, which are not stranded.
        DataFolderSettings.Root = DataFolderSettings.DefaultRoot;
        var defaultHoldsDownloads = Directory.Exists(DataFolderSettings.DefaultRoot)
                                    && Directory.EnumerateFileSystemEntries(DataFolderSettings.DefaultRoot).Any();
        Assert.Equal(defaultHoldsDownloads ? DataFolderSettings.DefaultRoot : proposal, MacDataFolder.Proposed(home));

        MacDataFolder.AdoptProposalIfUnchosen();
        Assert.Equal(defaultHoldsDownloads ? DataFolderSettings.DefaultRoot : proposal, DataFolderSettings.Root);

        // A folder the reader chose is kept, synced or not: it is warned about,
        // not overridden.
        DataFolderSettings.Root = inDocuments;
        Assert.Equal(inDocuments, MacDataFolder.Proposed(home));
        MacDataFolder.AdoptProposalIfUnchosen();
        Assert.Equal(inDocuments, DataFolderSettings.Root);
    }

    [AvaloniaFact]
    public void An_iPad_keeps_its_downloads_in_Documents_whatever_was_saved_before()
    {
        using var scratch = new Scratch();
        MacDataFolder.OnDevice = true;

        // The first iPad build saved the Mac's proposal, the top of its app
        // container, where it could not write. A saved folder is not kept here.
        DataFolderSettings.Root = MacDataFolder.Unsynced(scratch.Home);

        Assert.Equal(DataFolderSettings.DefaultRoot, MacDataFolder.Proposed());
        MacDataFolder.AdoptProposalIfUnchosen();
        Assert.Equal(DataFolderSettings.DefaultRoot, DataFolderSettings.Root);
    }

    [AvaloniaFact]
    public async Task A_new_library_on_an_iPad_goes_where_the_app_looks_and_setup_opens()
    {
        using var scratch = new Scratch();
        MacDataFolder.OnDevice = true;
        Directory.CreateDirectory(Path.GetDirectoryName(MacDataFolder.DeviceLibrary)!);

        var main = await scratch.MainAsync();
        await main.CreateLibraryAsync();
        await Screens.Settle();

        Assert.True(File.Exists(MacDataFolder.DeviceLibrary));
        Assert.Equal(MacDataFolder.DeviceLibrary, DbConnectionFactory.DatabasePath);
        Assert.NotEmpty(main.OwnedWindows);

        foreach (var window in main.OwnedWindows.ToList()) window.Close();
        await Screens.Settle();
        main.Close();
    }

    [AvaloniaFact]
    public async Task Creating_a_library_on_an_iPad_never_writes_over_the_one_there()
    {
        using var scratch = new Scratch();
        MacDataFolder.OnDevice = true;
        Directory.CreateDirectory(Path.GetDirectoryName(MacDataFolder.DeviceLibrary)!);
        await File.WriteAllTextAsync(MacDataFolder.DeviceLibrary, "a reader's library");

        var main = await scratch.MainAsync();

        // Not awaited: it waits on the warning this test is here to see.
        var creating = main.CreateLibraryAsync();
        await Screens.Settle();

        Assert.NotEmpty(main.OwnedWindows);
        Assert.Equal("a reader's library", await File.ReadAllTextAsync(MacDataFolder.DeviceLibrary));

        foreach (var window in main.OwnedWindows.ToList()) window.Close();
        await creating;
        main.Close();
    }

    [AvaloniaFact]
    public async Task The_download_folder_step_warns_about_icloud_and_takes_an_unsynced_folder()
    {
        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();
        Directory.CreateDirectory(Path.Combine(scratch.Home, "Library", "Mobile Documents", "com~apple~CloudDocs", "Documents"));

        var synced = Path.Combine(scratch.Home, "Documents", "ClassicaCodexData");
        DataFolderSettings.Root = synced;

        var main = await scratch.MainAsync();
        var guided = new GuidedSetupWindow(main);
        guided.Show(main);
        await guided.RefreshAllCompletionAsync();
        await guided.GoToStepAsync(GuidedSetupWindow.DataFolderStepIndex);

        Assert.Equal(StepState.Attention, guided.StateOfStep(GuidedSetupWindow.DataFolderStepIndex));
        Assert.Contains("is synced by iCloud Drive", guided.StatusText);
        Assert.Equal(synced, guided.PathText);
        Screens.Save(guided, "setup-guided-02b-download-folder-icloud");

        // The sources are aimed at the folder in force.
        Assert.StartsWith(synced, guided.Sources[0].DefaultDestination);

        // Choosing a folder outside it moves every step with it.
        var unsynced = MacDataFolder.Unsynced(scratch.Home);
        SetPath(guided, unsynced);
        await DismissingAlerts(guided, guided.ApplyDataFolderAsync());

        Assert.Equal(unsynced, DataFolderSettings.Root);
        Assert.True(Directory.Exists(unsynced));
        Assert.DoesNotContain("iCloud", guided.StatusText);
        Assert.NotEqual(StepState.Problem, guided.StateOfStep(GuidedSetupWindow.DataFolderStepIndex));
        Assert.StartsWith(unsynced, guided.Sources[0].DefaultDestination);
        Screens.Save(guided, "setup-guided-02c-download-folder-chosen");

        await CloseAsync(guided);
        main.Close();
    }

    [AvaloniaFact]
    public async Task Ingesting_a_local_Perseus_folder_through_the_guided_step_produces_works()
    {
        var aeschylus = Path.Combine(SparseCloneRoot, "greek", "data", "tlg0085");
        if (!Directory.Exists(aeschylus)) return;

        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();
        DataFolderSettings.Root = Path.Combine(scratch.Root, "downloads");

        var main = await scratch.MainAsync();
        Assert.Empty(main.LibraryWorks);

        var guided = new GuidedSetupWindow(main);
        guided.Show(main);
        await guided.RefreshAllCompletionAsync();

        var index = guided.Sources.ToList().FindIndex(s => s.Title == "Ancient Greek Texts");
        var greek = guided.Sources[index];
        await guided.GoToStepAsync(guided.FirstSourceStepIndex + index);

        // What the clone would have left: the repository's data folder, here
        // one author from the sparse checkout. The step's own action then runs
        // exactly as after a download - off the UI thread, reporting as it goes.
        CopyDirectory(aeschylus, Path.Combine(greek.DefaultDestination, "data", "tlg0085"));
        await guided.RunSourceActionAsync(greek, greek.RunIngest, fetch: false);

        Assert.Equal(StepState.Complete, guided.StateOfStep(guided.FirstSourceStepIndex + index));
        Assert.StartsWith("Ancient Greek Texts is ready", guided.StatusText);
        Assert.Equal("Re-download & Re-install", guided.ActionText);
        Screens.Save(guided, "setup-guided-08-ingested");

        // The reader's library has the works now, without setup being closed.
        await Screens.Settle(4);
        Assert.Contains(main.LibraryWorks, w => w.Title.Contains("Agamemnon", StringComparison.OrdinalIgnoreCase));
        Assert.True(await new EditionRepository().IsCollectionCompleteAsync(SetupDataSourceCatalog.CollectionKeys.PerseusGreek));

        // And the index, never built, says so - then builds.
        await guided.GoToStepAsync(guided.WordIndexStepIndex);
        Assert.Equal("Not built yet.", guided.StatusText);
        await guided.RunWordIndexAsync();
        Assert.Equal(StepState.Complete, guided.StateOfStep(guided.WordIndexStepIndex));
        Assert.Equal("Word index built.", guided.StatusText);
        await guided.GoToStepAsync(guided.FinishStepIndex);
        await guided.GoToStepAsync(guided.WordIndexStepIndex);
        Assert.StartsWith("Up to date - ", guided.StatusText);

        await CloseAsync(guided);
        main.Close();
    }

    [AvaloniaFact]
    public async Task Menota_review_merges_splits_and_confirms_a_plan()
    {
        var plan = new MenotaIngestPlan
        {
            FileName = "AM-619-4to.xml",
            ManuscriptId = "AM 619 4to",
            Language = "non",
            Orthography = "diplomatic",
            DeclaredAuthors = { "Alcuin" },
            Notes = { "3 catalogue item(s); 4 division(s) at depth 1.", "Item 2 has no matching heading; matched by order." },
            Works =
            {
                Work("De virtutibus et vitiis", "head-text", "1", 4120, "Alcuin", "body/div[1]"),
                Work("De virtutibus (cont.)", "position", "1", 980, "", "body/div[2]"),
                Work("Gamal norsk homiliebok", "unmatched", "", 28750, "", "body/div[3]", "body/div[4]")
            }
        };
        plan.Works[2].Section = "Homilies";

        using var scratch = new Scratch();
        var main = await scratch.MainAsync();
        var review = new MenotaPlanWindow(plan);
        review.Show(main);
        await Screens.Settle();

        Assert.Equal(3, review.Rows.Count);
        Assert.Contains("3 of 3 work(s) selected", review.Summary);
        Screens.Save(review, "setup-menota-review");

        review.Rows[1].Include = false;
        Assert.Contains("2 of 3 work(s) selected", review.Summary);

        review.Select(0, 1);
        await review.MergeSelectedAsync();
        Assert.Equal(2, plan.Works.Count);
        Assert.Equal("merged", plan.Works[0].MatchBasis);
        Assert.Equal(new[] { "body/div[1]", "body/div[2]" }, plan.Works[0].DivPaths);

        review.Select(1);
        await review.SplitSelectedAsync();
        Assert.Equal(3, plan.Works.Count);
        Assert.Equal("Gamal norsk homiliebok (2)", plan.Works[2].Title);
        Assert.NotEqual(plan.Works[1].UrnSlug, plan.Works[2].UrnSlug);

        // Only a row still unmatched is flagged - not one that inherited the
        // flagged row's control when the table redrew after the split.
        await Screens.Settle(3);
        foreach (var row in review.GetVisualDescendants().OfType<DataGridRow>().Where(r => r.DataContext != null))
            Assert.Equal(((MenotaPlanWindow.PlanRow)row.DataContext!).Unmatched, row.Classes.Contains("unmatched"));

        // Three names for one man is three authors in the library.
        Assert.Single(MenotaPlanWindow.AuthorFamilies(new[] { "Alcuin", "Alcuin (homilies)", "Snorri" }));
        Assert.Empty(MenotaPlanWindow.AuthorFamilies(new[] { "Alcuin", "Snorri" }));

        review.SetAuthor(review.Rows.Skip(1), "Anonymous homilist");
        review.Commit();
        Assert.True(plan.Confirmed);
        Assert.Equal("Anonymous homilist", plan.Works[2].Author);

        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        await Screens.Settle(3);
        Screens.Save(review, "setup-menota-review-dark");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;

        review.Close();
        main.Close();
    }

    [AvaloniaFact]
    public async Task Menota_import_waits_for_the_entity_file()
    {
        using var scratch = new Scratch();
        var main = await scratch.MainAsync();

        var catalogue = SetupDataSourceCatalog.Build(
            new AuthorRepository(), new LemmaRepository(), new DefinitionRepository(), new ArtifactRepository(), new EditionRepository());
        var menota = Assert.Single(catalogue, MenotaReview.IsReviewStep);

        var folder = Path.Combine(scratch.Root, "menota");
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder, "AM-28-8vo.xml"), "<TEI xmlns=\"http://www.tei-c.org/ns/1.0\"/>");

        Assert.Equal(SetupReadinessState.Missing, menota.CheckReadiness!(folder).State);

        // No entity table, no review and no import: plans made without it
        // would carry replacement characters into the library for good.
        var proceed = await DismissingAlerts(main, MenotaReview.PrepareSecondaryAsync(menota, main, folder));
        Assert.False(proceed);
        Assert.False(File.Exists(MenotaIngestPlan.PlanPathFor(Path.Combine(folder, "AM-28-8vo.xml"))));

        main.Close();
    }

    [AvaloniaFact]
    public async Task The_synchronous_review_for_the_shim_waits_for_the_reader()
    {
        using var scratch = new Scratch();
        var main = await scratch.MainAsync();

        var folder = Path.Combine(scratch.Root, "menota");
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder, "AM-28-8vo.xml"), "<TEI xmlns=\"http://www.tei-c.org/ns/1.0\"/>");

        // The reader pressing OK on the entity-file alert, from inside the
        // nested frame the synchronous call waits in.
        var dismiss = new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        dismiss.Tick += (_, _) =>
        {
            foreach (var alert in main.OwnedWindows.ToList()) alert.Close();
        };
        dismiss.Start();

        var proceed = MenotaReview.Run(new MacWindowHandle(main), folder);
        dismiss.Stop();

        // The answer is the review's - no entity file, no import - not the
        // shim's unconditional "proceed": the alert was shown and answered
        // while the call waited.
        Assert.True(Avalonia.Threading.Dispatcher.UIThread.SupportsRunLoops);
        Assert.False(proceed);

        await Screens.Settle(2);
        foreach (var alert in main.OwnedWindows.ToList()) alert.Close();
        main.Close();
    }

    [AvaloniaFact]
    public async Task The_choice_and_the_manual_windows_open()
    {
        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();
        var main = await scratch.MainAsync();

        var choice = new SetupChoiceWindow(libraryIsEmpty: true);
        choice.Show(main);
        await Screens.Settle();
        Screens.Save(choice, "setup-choice");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        await Screens.Settle(3);
        Screens.Save(choice, "setup-choice-dark");
        Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        choice.Choose(SetupMode.Guided);

        var ingest = new IngestWindow(main);
        ingest.Show(main);
        await Screens.Settle();
        Screens.Save(ingest, "setup-ingest-corpus");
        ingest.Close();

        var lemmas = new LemmaIngestWindow();
        lemmas.Show(main);
        await lemmas.ShowExistingCountAsync();
        Assert.Equal("Currently loaded: 0 lemma mapping(s), 0 dictionary entr(ies).", lemmas.StatusText);
        Screens.Save(lemmas, "setup-load-lemmas");
        lemmas.Close();

        var advanced = new AdvancedSetupWindow(main);
        advanced.Show(main);
        await Screens.Settle(8);
        for (var i = 0; i < advanced.RowCount; i++) Assert.Equal(StepState.Pending, advanced.RowState(i));
        Screens.Save(advanced, "setup-advanced-empty");
        advanced.Close();

        main.Close();
    }

    /// <summary>
    /// The AI translations step fetched twice through SetupRunner, as both
    /// Mac setup windows fetch it, from a repository whose second commit
    /// fixes a file by renaming it - what ai-translations did to AM 677 4to.
    /// The old file names lines its source does not have, and left in the
    /// folder it would fail on every run and the step would never read
    /// complete. The clone mirrors the translations folder, so it is gone.
    /// </summary>
    [Fact]
    public async Task Ai_translations_refetch_drops_a_file_renamed_upstream_and_completes()
    {
        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();

        const string first = "urn:menota:anonymous:untitled-section-1";
        const string renamed = "urn:menota:anonymous:untitled-section-105";
        await MenotaSourceAsync(first, "1r.1");
        await MenotaSourceAsync(renamed, "DiII.10.20");

        var step = Assert.Single(
            SetupDataSourceCatalog.Build(
                new AuthorRepository(), new LemmaRepository(), new DefinitionRepository(), new ArtifactRepository(),
                new EditionRepository()),
            s => s.RepoUrl == AiTranslationsIngestService.RepositoryUrl);

        var repository = Path.Combine(scratch.Root, "ai-translations.git");
        step.RepoUrl = repository;

        Task<IngestOutcome> RunAsync() => SetupRunner.RunAsync(
            step, step.DefaultDestination, step.RunIngest, fetch: true, new Progress<string>(_ => { }), _ => { },
            "Downloading...", "Installing...", CancellationToken.None);

        // Folio references, which are not lines of the default plan's work.
        CommitTip(repository, ("translations/menota_anonymous_untitled-section-1.json",
            TranslationJson(first, "40v.20", "the folio the translator's library cited")));
        Assert.Single((await RunAsync()).SkippedFiles);
        Assert.False(await step.CheckComplete());

        CommitTip(repository, ("translations/menota_anonymous_untitled-section-105.json",
            TranslationJson(renamed, "DiII.10.20", "the same line under its div")));
        var outcome = await RunAsync();

        Assert.Empty(outcome.SkippedFiles);
        Assert.Equal(
            new[] { "menota_anonymous_untitled-section-105.json" },
            Directory.GetFiles(Path.Combine(step.DefaultDestination, AiTranslationsIngestService.TranslationsFolder))
                .Select(Path.GetFileName));
        Assert.True(await step.CheckComplete());
    }

    [Fact]
    public void A_new_library_gets_one_library_extension()
    {
        // The save panel is told no file types - told them, macOS added a
        // second .db to "classicacodex.db" - so the extension is seen to here.
        Assert.Equal("/Users/reader/classicacodex.db", Files.WithLibraryExtension("/Users/reader/classicacodex.db"));
        Assert.Equal("/Users/reader/Greek.SQLite", Files.WithLibraryExtension("/Users/reader/Greek.SQLite"));
        Assert.Equal("/Users/reader/Latin.sqlite3", Files.WithLibraryExtension("/Users/reader/Latin.sqlite3"));
        Assert.Equal("/Users/reader/classicacodex.db", Files.WithLibraryExtension("/Users/reader/classicacodex"));
        Assert.Equal("/Users/reader/notes.txt.db", Files.WithLibraryExtension("/Users/reader/notes.txt"));
    }

    private static MenotaWorkPlan Work(string title, string basis, string item, int words, string author, params string[] divs) => new()
    {
        Title = title,
        MatchBasis = basis,
        MsItemN = item,
        WordCount = words,
        Author = author,
        UrnSlug = MenotaIngestPlanner.Slug(title),
        DivPaths = divs.ToList(),
        Section = "Alcuin"
    };

    /// <summary>
    /// The Medieval French Texts (BFM) step is withheld from setup, because its
    /// 500 separate downloads took far too long. Neither window lists it, so
    /// going through every step never starts them and no step is left waiting
    /// on them. A library that installed the texts before keeps them, under
    /// their collection's name, and the step itself still builds - and reads as
    /// installed for that library - for when it comes back.
    /// </summary>
    [AvaloniaFact]
    public async Task Medieval_French_is_withheld_from_setup_and_a_library_that_has_it_keeps_it()
    {
        using var scratch = new Scratch();
        await scratch.FreshLibraryAsync();

        // One BFM text, as the step left it while it was still offered.
        const string bfm = SetupDataSourceCatalog.CollectionKeys.Bfm;
        var authorId = await new AuthorRepository().UpsertAsync(new Models.Author
        {
            CtsUrn = "urn:bfm:author:marie-de-france", Name = "Marie de France", Namespace = "bfm", Language = "fro"
        });
        var workId = await new WorkRepository().UpsertAsync(new Models.Work
        {
            AuthorId = authorId, CtsUrn = "urn:bfm:lais", Title = "Lais"
        });
        var editionId = await new EditionRepository().UpsertAsync(new Models.Edition
        {
            WorkId = workId, CtsUrn = "urn:bfm:lais:dipl", Kind = Models.EditionKind.Original, Language = "fro",
            SourcePath = Path.Combine(scratch.Root, "data", "bfm", "lais.xml"), Collection = bfm
        });
        await new TextNodeRepository().BulkInsertAsync(new List<Models.TextNode>
        {
            new() { EditionId = editionId, CitationRef = "1", SortOrder = 0, Text = "Ki Deus ad duné escience", NodeKind = Models.TextNodeKinds.Line }
        });
        await new EditionRepository().MarkCollectionCompleteAsync(bfm);

        bool IsBfm(SetupDataSource s) =>
            s.RepoUrl == BfmCatalogue.HomeUrl || s.Title.Contains("BFM", StringComparison.Ordinal);

        var main = await scratch.MainAsync();
        var guided = new GuidedSetupWindow(main);
        guided.Show(main);
        await guided.RefreshAllCompletionAsync();

        Assert.DoesNotContain(guided.Sources, IsBfm);
        Assert.Equal(
            SetupDataSourceCatalog.Build(new AuthorRepository(), new LemmaRepository(), new DefinitionRepository(),
                new ArtifactRepository(), new EditionRepository()).Select(s => s.Title),
            guided.Sources.Select(s => s.Title));
        await CloseAsync(guided);

        var advanced = new AdvancedSetupWindow(main);
        advanced.Show(main);
        await Screens.Settle(10);
        Assert.DoesNotContain(Enumerable.Range(0, advanced.RowCount).Select(advanced.RowTitle),
            t => t.Contains("BFM", StringComparison.Ordinal));
        advanced.Close();

        // The library still has the text, and still names its collection.
        Assert.Contains(bfm, await new EditionRepository().GetCollectionsAsync());
        Assert.Equal("Medieval French (BFM)", SetupDataSourceCatalog.DescribeCollection(bfm));
        await Screens.Settle(4);
        Assert.Contains(main.LibraryWorks, w => w.Title == "Lais");

        // Kept for later: the step still builds, with the importer behind it.
        var withheld = Assert.Single(SetupDataSourceCatalog.BuildWithheld(new EditionRepository()), IsBfm);
        Assert.Equal(SetupFetchMode.SelfManaged, withheld.FetchMode);
        Assert.NotNull(withheld.RunIngest);
        Assert.False(string.IsNullOrWhiteSpace(withheld.PlainLanguageDescription));
        Assert.True(await withheld.CheckComplete());

        main.Close();
    }

    /// <summary>One work of AM 677 4to, one line long, as a Menota import leaves it.</summary>
    private static async Task MenotaSourceAsync(string workUrn, string citationRef)
    {
        var authorId = await new AuthorRepository().UpsertAsync(new Models.Author
        {
            CtsUrn = "urn:menota:anonymous", Name = "Anonymous", Namespace = "menota", Language = "non"
        });
        var workId = await new WorkRepository().UpsertAsync(new Models.Work
        {
            AuthorId = authorId, CtsUrn = workUrn, Title = workUrn
        });
        var editionId = await new EditionRepository().UpsertAsync(new Models.Edition
        {
            WorkId = workId, CtsUrn = workUrn + ":am-677-4to", Kind = Models.EditionKind.Original, Language = "non",
            SourcePath = workUrn, Collection = "menota"
        });
        await new TextNodeRepository().BulkInsertAsync(new List<Models.TextNode>
        {
            new() { EditionId = editionId, CitationRef = citationRef, SortOrder = 10, Text = "Old Norse", NodeKind = Models.TextNodeKinds.Line }
        });
    }

    /// <summary>A file in the AI translations' own format, of one line.</summary>
    private static string TranslationJson(string workUrn, string citationRef, string text) =>
        System.Text.Json.JsonSerializer.Serialize(new
        {
            work_urn = workUrn,
            edition_urn = workUrn + AiTranslationsIngestService.EditionSuffix,
            source_edition = workUrn + ":am-677-4to",
            language = "eng",
            translator = "Claude (AI-generated)",
            header = new { title = workUrn },
            nodes = new[] { new { @ref = citationRef, text } }
        });

    /// <summary>
    /// Makes a bare repository's tip hold these files and nothing else,
    /// written straight into git's object store, so it can be cloned from its
    /// path and nothing is downloaded.
    /// </summary>
    private static void CommitTip(string repository, params (string Path, string Text)[] files)
    {
        if (!Directory.Exists(repository)) Git.Repository.Init(repository, isBare: true);
        using var repo = new Git.Repository(repository);

        var tree = new Git.TreeDefinition();
        foreach (var (path, text) in files)
        {
            tree.Add(path, repo.ObjectDatabase.CreateBlob(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(text))),
                Git.Mode.NonExecutableFile);
        }

        var signature = new Git.Signature("Test", "test@example.com", DateTimeOffset.UnixEpoch);
        var parents = repo.Head.Tip == null ? Array.Empty<Git.Commit>() : new[] { repo.Head.Tip };
        var commit = repo.ObjectDatabase.CreateCommit(
            signature, signature, "test", repo.ObjectDatabase.CreateTree(tree), parents, prettifyMessage: false);

        repo.Refs.Add("refs/heads/main", commit.Id, allowOverwrite: true);
        repo.Refs.UpdateTarget(repo.Refs.Head, "refs/heads/main");
    }

    private static void SetPath(GuidedSetupWindow window, string path)
    {
        var box = window.GetVisualDescendants().OfType<TextBox>().First(b => b.IsVisible && !b.IsReadOnly);
        box.Text = path;
    }

    /// <summary>
    /// Awaits work that may raise alerts, closing each one as it appears - the
    /// reader pressing OK.
    /// </summary>
    private static async Task<T> DismissingAlerts<T>(Window owner, Task<T> work)
    {
        while (!work.IsCompleted)
        {
            await Screens.Settle(2);
            foreach (var alert in owner.OwnedWindows.ToList()) alert.Close();
        }

        return await work;
    }

    private static async Task DismissingAlerts(Window owner, Task work) =>
        await DismissingAlerts(owner, work.ContinueWith(t => { t.GetAwaiter().GetResult(); return true; }, TaskScheduler.FromCurrentSynchronizationContext()));

    private static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(to, Path.GetRelativePath(from, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
    }

    /// <summary>
    /// A folder of the test's own - a made-up home for the iCloud checks, room
    /// for a library and its downloads - removed afterwards, with the home
    /// override and the library connection put back.
    ///
    /// The download folder is this one's too, and kept to this process, so
    /// nothing a test chooses reaches the reader's data-path.txt and nothing
    /// the reader has downloaded counts as installed. On a Mac or Linux the
    /// test app's scratch home already kept it out; on Windows it did not,
    /// and the Natural Earth step read Complete from the reader's own folder.
    /// </summary>
    /// <summary>
    /// Closes the window once the refresh it starts on opening has finished:
    /// that needs the library, which goes when the test ends. On a slow
    /// machine it was still running then, and failed the test on its way out.
    /// </summary>
    private static async Task CloseAsync(GuidedSetupWindow guided)
    {
        guided.Close();
        await guided.OpeningRefresh;
    }

    private sealed class Scratch : IDisposable
    {
        private readonly string? _previousLibrary = DbConnectionFactory.DatabasePath;

        public Scratch()
        {
            Root = Path.Combine(Path.GetTempPath(), "classicacodex-setup-tests", Guid.NewGuid().ToString("N"));
            Home = Path.Combine(Root, "home");
            Directory.CreateDirectory(Home);
            MacDataFolder.HomeOverride = Home;
            DataFolderSettings.KeepToThisSession(Path.Combine(Root, "data"));
        }

        public string Root { get; }

        public string Home { get; }

        public async Task FreshLibraryAsync()
        {
            DbConnectionFactory.Configure(Path.Combine(Root, "library.db"), remember: false);
            await SchemaInitializer.EnsureSchemaAsync();
        }

        /// <summary>A copy of the sample library, or null if none has been built.</summary>
        public string? SampleCopy()
        {
            if (Screens.SampleLibrary is not { } sample) return null;

            var copy = Path.Combine(Root, "sample.db");
            File.Copy(sample, copy);
            return copy;
        }

        public async Task<MainWindow> MainAsync()
        {
            var main = new MainWindow { Width = 1200, Height = 800 };
            main.Show();
            await Screens.Settle();
            return main;
        }

        public void Dispose()
        {
            MacDataFolder.HomeOverride = null;
            MacDataFolder.OnDevice = false;
            DataFolderSettings.StopKeepingToThisSession();

            // Left on the library in this folder, every later test's
            // MainWindow would try to open it from a deleted folder and put
            // up "Couldn't load the library".
            if (_previousLibrary != null) DbConnectionFactory.Configure(_previousLibrary, remember: false);
            else Screens.ForgetLibrary();

            try
            {
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();

                // Git's object files are written read-only; clear that first or the delete fails on Windows.
                foreach (var file in Directory.GetFiles(Root, "*", SearchOption.AllDirectories))
                    File.SetAttributes(file, FileAttributes.Normal);
                Directory.Delete(Root, recursive: true);
            }
            catch (IOException)
            {
                // A file still held open is the temporary folder's to clear.
            }
        }
    }
}
