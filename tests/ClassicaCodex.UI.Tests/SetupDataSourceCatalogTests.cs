using ClassicaCodex.Data.Repositories;
using ClassicaCodex.Ingestion.AiTranslations;
using ClassicaCodex.Ingestion.Aristophanes;
using ClassicaCodex.UI;
using Xunit;

namespace ClassicaCodex.UI.Tests;

/// <summary>
/// Invariants every setup step has to satisfy, checked over the whole
/// catalogue rather than over the one just added.
///
/// A setup step that is missing a piece does not fail loudly. It renders with
/// a blank description, or a button that does nothing, or a "already
/// installed" tick that is never earned - and it does that only on the screen
/// a new reader sees once, which is the screen a developer with a full
/// library never opens again.
///
/// Building the catalogue touches no database. Build captures the
/// repositories inside lambdas and calls none of them, so the checks below
/// examine the shape of every step without a library present.
/// </summary>
public class SetupDataSourceCatalogTests
{
    private static List<SetupDataSource> Build() => SetupDataSourceCatalog.Build(
        new AuthorRepository(), new LemmaRepository(), new DefinitionRepository(),
        new ArtifactRepository(), new EditionRepository());

    [Fact]
    public void EverySourceIsUsable()
    {
        Assert.All(Build(), source =>
        {
            Assert.False(string.IsNullOrWhiteSpace(source.Title));

            // GuidedSetupForm shows this instead of a repo URL, so a step
            // without one is a step with nothing on screen explaining it.
            Assert.False(string.IsNullOrWhiteSpace(source.PlainLanguageDescription),
                $"{source.Title} has no plain-language description");

            Assert.NotNull(source.RunIngest);
            Assert.NotNull(source.CheckComplete);
            Assert.False(string.IsNullOrWhiteSpace(source.DefaultDestination),
                $"{source.Title} has nowhere to put its files");
        });
    }

    /// <summary>
    /// A source that fetches one file has to say which file. DirectDownload
    /// with no name has nowhere to save to.
    /// </summary>
    [Fact]
    public void EveryDirectDownloadNamesItsFile()
    {
        Assert.All(
            Build().Where(s => s.FetchMode == SetupFetchMode.DirectDownload),
            source => Assert.False(string.IsNullOrWhiteSpace(source.DownloadFileName),
                $"{source.Title} downloads one file and does not name it"));
    }

    /// <summary>
    /// Every collection key must have a display name.
    ///
    /// DescribeCollection falls through to returning the raw key, so a
    /// missing one does not throw - the library just labels a collection
    /// "oracc" instead of "Cuneiform (Oracc)", in the tree, in search filters
    /// and in exports, and nobody notices until a screenshot.
    /// </summary>
    [Fact]
    public void EveryCollectionKeyHasADisplayName()
    {
        var keys = typeof(SetupDataSourceCatalog.CollectionKeys)
            .GetFields()
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToList();

        Assert.NotEmpty(keys);

        Assert.All(keys, key => Assert.NotEqual(
            key, SetupDataSourceCatalog.DescribeCollection(key)));
    }

    /// <summary>
    /// The cuneiform step specifically, because it is the first collection
    /// whose texts are not in an alphabet and the first that fetches several
    /// archives rather than one.
    /// </summary>
    [Fact]
    public void TheCuneiformStepIsPresentAndSelfFetching()
    {
        var oracc = Assert.Single(Build(), s => s.Title.Contains("Oracc"));

        // SelfManaged, because the wizard's own fetch step handles one file
        // and this needs eight archives extracted and imported in turn.
        Assert.Equal(SetupFetchMode.SelfManaged, oracc.FetchMode);

        // The reader is told which texts have a translation and which have
        // none before they download, not after they open a text and find only
        // Akkadian.
        Assert.Contains("translation", oracc.PlainLanguageDescription);

        Assert.Equal("Cuneiform (Oracc)",
            SetupDataSourceCatalog.DescribeCollection(SetupDataSourceCatalog.CollectionKeys.Oracc));
    }

    /// <summary>
    /// The AI translations step, because it is the one clone whose files are
    /// not XML. A clone that is told nothing writes out only XML, and this one
    /// would arrive as an empty folder and fail.
    /// </summary>
    [Fact]
    public void TheAiTranslationsStepClonesItsJsonAndSaysWhatItIs()
    {
        var url = AiTranslationsIngestService.RepositoryUrl;
        var step = Assert.Single(Build(), s => s.RepoUrl == url);

        Assert.Equal(SetupFetchMode.GitClone, step.FetchMode);
        Assert.Equal(new[] { ".json" }, step.ClonedFileExtensions);
        Assert.Contains(step.Links, l => l.Url == url);

        // Said before anyone installs it, not discovered in the reader.
        Assert.Contains("AI-generated", step.PlainLanguageDescription);
        Assert.Contains("no specialist", step.PlainLanguageDescription);
        Assert.Contains("CC BY-SA 4.0", step.PlainLanguageDescription);
        Assert.Contains("CC BY 4.0", step.PlainLanguageDescription);
        Assert.Contains("AI-generated", step.DisplayNote);

        // Every other clone still writes out its XML and nothing else.
        Assert.All(
            Build().Where(s => s.FetchMode == SetupFetchMode.GitClone && s.RepoUrl != url),
            s => Assert.Equal(new[] { ".xml" }, s.ClonedFileExtensions));
    }

    /// <summary>
    /// Nine plays, and where their line numbers came from said before anyone
    /// installs them.
    /// </summary>
    [Fact]
    public void TheAristophanesStepNamesItsPlaysAndSaysWhereTheLineNumbersCameFrom()
    {
        var step = Assert.Single(Build(), s => s.Title.StartsWith("Aristophanes", StringComparison.Ordinal));

        Assert.Equal(SetupFetchMode.SelfManaged, step.FetchMode);
        Assert.Equal(9, AristophanesIngestService.Plays.Length);
        Assert.All(AristophanesIngestService.Plays, p => Assert.Contains(p.Title, step.PlainLanguageDescription));
        Assert.Contains("by an AI", step.PlainLanguageDescription);
        Assert.Contains("No classicist", step.PlainLanguageDescription);
        Assert.Contains("Public domain", step.PlainLanguageDescription);
        Assert.Equal(2, step.Links.Count);
    }

    /// <summary>
    /// A re-run of the AI translations step leaves its folder of translations
    /// as the repository has it. Running it again is how corrections arrive,
    /// and a file withdrawn or renamed upstream that stayed behind would be
    /// installed again on every run, or fail on every run and keep the tick
    /// from ever being earned. Every other clone deletes nothing, as before.
    /// </summary>
    [Fact]
    public void TheAiTranslationsStepMirrorsItsTranslationsFolderAndNoOtherCloneMirrorsAnything()
    {
        var url = AiTranslationsIngestService.RepositoryUrl;
        var step = Assert.Single(Build(), s => s.RepoUrl == url);

        Assert.Equal(new[] { AiTranslationsIngestService.TranslationsFolder }, step.MirroredFolders);

        Assert.All(Build().Where(s => s.RepoUrl != url), s => Assert.Empty(s.MirroredFolders));
    }

    /// <summary>
    /// A mirrored folder is one the clone fills, inside the step's destination.
    /// The fetch refuses anything else, but only once the step is run; this
    /// says so for every step without running one. "" or ".." would tidy a
    /// whole folder Advanced Setup may have pointed at a reader's own files.
    /// </summary>
    [Fact]
    public void EveryMirroredFolderIsAFolderInsideAClonesDestination()
    {
        Assert.All(Build().Where(s => s.MirroredFolders.Count > 0), source =>
        {
            Assert.Equal(SetupFetchMode.GitClone, source.FetchMode);

            Assert.All(source.MirroredFolders, folder =>
            {
                Assert.False(string.IsNullOrWhiteSpace(folder), $"{source.Title} mirrors a folder with no name");
                Assert.False(Path.IsPathRooted(folder), $"{source.Title} mirrors {folder}, which is not inside its destination");
                Assert.DoesNotContain(folder.Split('/', '\\'), part => part is "." or "..");
            });
        });
    }
}
