using System.Text;
using System.Text.RegularExpressions;
using ClassicaCodex.Core.Aristophanes;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Data.Repositories;
using ClassicaCodex.Ingestion;
using ClassicaCodex.Ingestion.Aristophanes;
using Xunit;

namespace ClassicaCodex.Data.Tests;

/// <summary>
/// The Athenian Society's Aristophanes: reading a play out of Project
/// Gutenberg's plain text, giving its speeches the numbers of the Greek lines
/// they start at, and filing it beside the Greek.
///
/// The sample is cut from the real second volume and first, a few speeches put
/// together so that each thing the book does is in it once: a footnote number
/// on a speaker's name and in a speech, directions before, inside and after
/// what is said, a name with no full stop, a name on a line of its own, a
/// paragraph that goes on with the speech before, a misprinted name, a
/// direction on its own line and a chorus that is lost.
/// </summary>
[Collection("Database")]
public class AristophanesTests
{
    private const string Volume = """
        The Project Gutenberg EBook of The Eleven Comedies

        THE FROGS
        Introduction
        Text And Notes

        THE FROGS

        INTRODUCTION

        The Frogs was produced in 405 B.C.

        DRAMATIS PERSONAE

        DIONYSUS.
        XANTHIAS, his Servant.

        SCENE: In front of the temple of Heracles, and on the banks of Acheron in
        the Infernal Regions.

               *       *       *       *       *

        THE FROGS

        or

        Women In Council


        XANTHIAS.[390] Now am I to make one of those jokes that have the knack of
        always making the spectators laugh?

        DIONYSUS (_aside_). Aye, certainly, any one you like, excepting "I am worn
        out."[391] Take care you don't say that--for it gets on my nerves.

        THE SAUSAGE--SELLER. (_To Cleon._) Do _you_ want it? (_Shows a basket_.) Here! and this into
        the bargain (_strikes him_).

        _The scene changes and heaven is presented._

        CLEON Because you love me passionately, Demos.

        CAIRO

        ... lost his little bottle.

        CHORUS. [_Missing._]

        SON or CLEONYMUS. "But I saved my life." [_Exit._

        Far away in the regions of darkness there is a country.

        FINIS OF "THE FROGS"

               *       *       *       *       *

        Footnotes:

        [390] A servant.
        """;

    private static readonly AristophanesLine[] Lines =
    {
        new(0, 0, "Now", "1"),
        new(1, 0, "Aye,", "3"),
        new(1, 11, "Take", "4"),
        new(2, 0, "Do", "5"),
        new(3, 0, "Because", "5b"),
        new(4, 0, "...", "6"),
        new(5, 0, "", "-"),
        new(6, 0, "\"But", "2.342"),
        new(7, 0, "Far", "2.342b")
    };

    private static readonly (string Number, int Ebook, string Heading, string Title)[] Frogs =
        { ("009", 8689, "THE FROGS", "Frogs") };

    private static List<(string Citation, string Text, string Kind)> Read(string? volume = null, AristophanesLine[]? lines = null) =>
        AthenianSocietyLoader.Read(volume ?? Volume, "THE FROGS", lines ?? Lines);

    [Fact]
    public void SpeakersDirectionsAndSpeechesComeInTheOrderOfThePlay() => Assert.Equal(
        new[]
        {
            "stage1 SCENE: In front of the temple of Heracles, and on the banks of Acheron in the Infernal Regions.",
            "speaker1 Xanthias",
            "1 Now am I to make one of those jokes that have the knack of always making the spectators laugh?",
            "speaker2 Dionysus",
            "stage2 aside",
            "3 Aye, certainly, any one you like, excepting \"I am worn out.\"",
            "4 Take care you don't say that—for it gets on my nerves.",
            "speaker3 Sausage-Seller",
            "stage3 To Cleon.",
            "5 Do you want it? (Shows a basket.) Here! and this into the bargain.",
            "stage4 strikes him",
            "stage5 The scene changes and heaven is presented.",
            "speaker4 Cleon",
            "5b Because you love me passionately, Demos.",
            "speaker5 Cario",
            "6 ... lost his little bottle.",
            "speaker6 Chorus",
            "stage6 Missing.",
            "speaker7 Son of Cleonymus",
            "2.342 \"But I saved my life.\"",
            "stage7 Exit.",
            "2.342b Far away in the regions of darkness there is a country."
        },
        Read().Select(n => $"{n.Citation} {n.Text}"));

    [Fact]
    public void WhatIsNotSpokenIsMarkedSo()
    {
        var kinds = Read().ToDictionary(n => n.Citation, n => n.Kind);

        Assert.Equal(TextNodeKinds.Stage, kinds["stage1"]);
        Assert.Equal(TextNodeKinds.Speaker, kinds["speaker1"]);
        Assert.Equal(TextNodeKinds.Line, kinds["2.342"]);
    }

    /// <summary>
    /// The numbers are only right for the text they were made from. A speech
    /// added, dropped or reworded in a later revision would put every one after
    /// it beside the wrong Greek, with nothing on screen to show for it.
    /// </summary>
    [Theory]
    [InlineData("CLEON Because you love me passionately, Demos.", "CLEON Because you love me.\n\nDEMOS. Passionately.")]
    [InlineData("CLEON Because you love me passionately, Demos.\n\n", "")]
    [InlineData("Far away in", "In")]
    [InlineData("Take care", "Do take care")]
    [InlineData("Far away in the regions of darkness there is a country.", "")]
    [InlineData("there is a country.", "there is a country.\n\nDIONYSUS. Is there?")]
    public void ATextThatHasChangedIsRefused(string from, string to)
    {
        var changed = Volume.Replace("\r\n", "\n").Replace(from, to);

        Assert.NotEqual(Volume.Replace("\r\n", "\n"), changed);
        Assert.Throws<InvalidDataException>(() => Read(changed));
    }

    [Fact]
    public void AVolumeWithoutThePlayIsRefused() =>
        Assert.Throws<InvalidDataException>(() => AthenianSocietyLoader.Read(Volume, "THE CLOUDS", Lines));

    [Fact]
    public void ThePlainTextIsAskedOfTheMirror() =>
        Assert.Equal("https://gutenberg.pglaf.org/8/6/8/8689/8689-8.txt", GutenbergHtml.MirrorTextUrl(8689));

    /// <summary>
    /// What ships: a row for every paragraph of nine plays in order, none
    /// missed and no reference used twice, so that a bookmark finds one passage.
    /// </summary>
    [Fact]
    public void TheShippedTableCoversTheNinePlays()
    {
        Assert.Equal(AristophanesIngestService.Plays.Select(p => p.Number), AristophanesLines.Plays.Keys.Order(StringComparer.Ordinal));

        Assert.All(AristophanesLines.Plays.Values, lines =>
        {
            Assert.Equal((0, 0), (lines[0].Paragraph, lines[0].Word));
            Assert.All(lines.Zip(lines.Skip(1)), pair => Assert.True(
                pair.Second.Paragraph == pair.First.Paragraph
                    ? pair.Second.Word > pair.First.Word
                    : pair.Second.Paragraph == pair.First.Paragraph + 1 && pair.Second.Word == 0,
                $"{pair.First} then {pair.Second}"));

            var spoken = lines.Where(l => l.FirstWord.Length > 0).Select(l => l.Citation).ToList();
            Assert.Equal(spoken.Count, spoken.Distinct().Count());
            Assert.All(spoken, citation => Assert.Matches(@"^(\d+[a-z]?\.)?\d+[a-z]*$", citation));
            Assert.All(lines.Where(l => l.FirstWord.Length == 0), l => Assert.Equal("-", l.Citation));
        });
    }

    /// <summary>The lines run forwards as the Greek's do, but for a line or two where the translator turned a speech round.</summary>
    [Fact]
    public void TheShippedLinesRunForwards() =>
        Assert.All(AristophanesLines.Plays, play =>
        {
            var numbers = play.Value.Where(l => l.FirstWord.Length > 0)
                .Select(l => int.Parse(Regex.Match(l.Citation, @"(\d+)[a-z]*$").Groups[1].Value)).ToList();
            var back = numbers.Zip(numbers.Skip(1)).Count(pair => pair.Second < pair.First);

            Assert.Equal(1, numbers[0]);
            Assert.InRange(back, 0, 3);
        });

    private static async Task<int> GreekAsync()
    {
        var authorId = await new AuthorRepository().UpsertAsync(new Author
        {
            CtsUrn = "urn:cts:greekLit:tlg0019", Name = "Aristophanes", Namespace = "greekLit"
        });
        var workId = await new WorkRepository().UpsertAsync(new Work
        {
            AuthorId = authorId, CtsUrn = "urn:cts:greekLit:tlg0019.tlg009", Title = "Ranae"
        });
        await new EditionRepository().UpsertAsync(new Edition
        {
            WorkId = workId, CtsUrn = "tlg0019.tlg009.perseus-grc2", Kind = EditionKind.Original, Language = "grc",
            SourcePath = "frogs.xml", Collection = "perseus-greek"
        });

        return workId;
    }

    /// <summary>A folder with the volume already in it, so nothing is downloaded.</summary>
    private static string Folder()
    {
        var root = Path.Combine(Path.GetTempPath(), "ccx-aristophanes-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, "8689-8.txt"), Volume, Encoding.Latin1);
        return root;
    }

    private static async Task<AristophanesIngestService> InstallAsync(string root)
    {
        var service = new AristophanesIngestService(
            Frogs, new Dictionary<string, IReadOnlyList<AristophanesLine>> { ["009"] = Lines });
        await service.IngestAsync(root, new Progress<string>(_ => { }));
        return service;
    }

    [Fact]
    public async Task ThePlayIsFiledBesideItsGreek()
    {
        using var db = await TempDatabase.CreateAsync();
        var workId = await GreekAsync();

        var service = await InstallAsync(Folder());
        Assert.Equal(8, service.PassagesInstalled);

        var work = Assert.Single((await new WorkRepository().GetAllGroupedByAuthorAsync()).Values.SelectMany(w => w));
        Assert.Equal("Ranae", work.Title);

        var editions = await new EditionRepository().GetByWorkAsync(workId);
        Assert.Equal(2, editions.Count);
        var english = Assert.Single(editions, e => e.Kind == EditionKind.Translation);
        Assert.Equal("urn:cts:greekLit:tlg0019.tlg009.athenian-society-eng1", english.CtsUrn);
        Assert.Equal("The Athenian Society (1912)", english.Translator);
        Assert.Equal(AristophanesIngestService.CollectionKey, english.Collection);

        var nodes = await new TextNodeRepository().GetByEditionAsync(english.EditionId);
        Assert.Equal(22, nodes.Count);
        var verse = Assert.Single(nodes, n => ClassicaCodex.Core.PassageCitation.Display(n.CitationRef) == "2.342");
        Assert.Equal("\"But I saved my life.\"", verse.Text);

        var header = await new EditionHeaderRepository().GetAsync(english.EditionId);
        Assert.Contains("No classicist has checked the numbers", header!.EditionStatement);
        Assert.Contains("footnotes are not included", header.SourceDescription);
    }

    [Fact]
    public async Task RunAgainItReplacesItselfAndWithoutTheGreekItStandsAlone()
    {
        using var db = await TempDatabase.CreateAsync();
        var root = Folder();

        await InstallAsync(root);
        await InstallAsync(root);

        var work = Assert.Single((await new WorkRepository().GetAllGroupedByAuthorAsync()).Values.SelectMany(w => w));
        Assert.Equal("Frogs", work.Title);
        var edition = Assert.Single(await new EditionRepository().GetByWorkAsync(work.WorkId));
        Assert.Equal(22, (await new TextNodeRepository().GetByEditionAsync(edition.EditionId)).Count);
    }

    /// <summary>A volume that cannot be read leaves what is installed as it was.</summary>
    [Fact]
    public async Task AChangedVolumeTouchesNothing()
    {
        using var db = await TempDatabase.CreateAsync();
        var root = Folder();
        await InstallAsync(root);

        File.WriteAllText(Path.Combine(root, "8689-8.txt"), Volume.Replace("Far away", "Near by"), Encoding.Latin1);
        await Assert.ThrowsAsync<InvalidDataException>(() => InstallAsync(root));

        var work = Assert.Single((await new WorkRepository().GetAllGroupedByAuthorAsync()).Values.SelectMany(w => w));
        var edition = Assert.Single(await new EditionRepository().GetByWorkAsync(work.WorkId));
        Assert.Equal(22, (await new TextNodeRepository().GetByEditionAsync(edition.EditionId)).Count);
    }
}
