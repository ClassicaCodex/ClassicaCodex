using System.Text;
using ClassicaCodex.Core.Aristophanes;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Data.Repositories;

namespace ClassicaCodex.Ingestion.Aristophanes;

/// <summary>
/// English for the nine plays of Aristophanes that Perseus publishes in Greek
/// only: the prose translation the Athenian Society printed in London in 1912.
///
/// Perseus has English for two of the eleven, the Clouds in Hickie's
/// translation and the Birds in this one, so those two are left to it. For the
/// other nine - the Frogs, the Lysistrata and the Wasps among them - a library
/// had nothing to read beside the Greek but the few passages the AI
/// translations cite.
///
/// <b>Filed as another edition of the work Perseus made</b>, under its CTS
/// URN, so the two read side by side. A library without the Greek still gets
/// the English, and the Greek joins it when it arrives.
///
/// From Project Gutenberg's plain text, the only form it has the book in. See
/// AthenianSocietyLoader for how a play is read and AristophanesLines for
/// where the line numbers come from: the book has none.
/// </summary>
public class AristophanesIngestService
{
    public const string CollectionKey = "aristophanes-1912";

    private const string AuthorUrn = "urn:cts:greekLit:tlg0019";

    /// <summary>The TLG's number for a play, the Gutenberg ebook of the volume it is in, its heading there, and its title here.</summary>
    public static readonly (string Number, int Ebook, string Heading, string Title)[] Plays =
    {
        ("001", 8688, "THE ACHARNIANS", "Acharnians"),
        ("002", 8688, "THE KNIGHTS", "Knights"),
        ("004", 8689, "THE WASPS", "Wasps"),
        ("005", 8688, "PEACE", "Peace"),
        ("007", 8688, "LYSISTRATA", "Lysistrata"),
        ("008", 8689, "THE THESMOPHORIAZUSAE", "Thesmophoriazusae"),
        ("009", 8689, "THE FROGS", "Frogs"),
        ("010", 8689, "THE ECCLESIAZUSAE", "Ecclesiazusae"),
        ("011", 8689, "PLUTUS", "Wealth")
    };

    private readonly AuthorRepository _authorRepo = new();
    private readonly WorkRepository _workRepo = new();
    private readonly EditionRepository _editionRepo = new();
    private readonly TextNodeRepository _textNodeRepo = new();
    private readonly EditionHeaderRepository _headerRepo = new();
    private readonly FileDownloadService _downloader = new();

    private readonly IReadOnlyList<(string Number, int Ebook, string Heading, string Title)> _plays;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<AristophanesLine>> _lines;

    public AristophanesIngestService() : this(Plays, AristophanesLines.Plays)
    {
    }

    /// <summary>For the tests, which have a few lines of a play and not the book.</summary>
    internal AristophanesIngestService(
        IReadOnlyList<(string Number, int Ebook, string Heading, string Title)> plays,
        IReadOnlyDictionary<string, IReadOnlyList<AristophanesLine>> lines)
    {
        _plays = plays;
        _lines = lines;
    }

    public int PassagesInstalled { get; private set; }

    /// <summary>The edition of one play, as its passages are cited: "urn:cts:greekLit:tlg0019.tlg009.athenian-society-eng1".</summary>
    public static string EditionUrn(string number) => $"{AuthorUrn}.tlg{number}.athenian-society-eng1";

    public async Task<IngestOutcome> IngestAsync(
        string root, IProgress<string> progress, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(root);

        var volumes = new Dictionary<int, string>();
        foreach (var ebook in _plays.Select(p => p.Ebook).Distinct().Order())
        {
            progress.Report($"Aristophanes: volume {volumes.Count + 1} of 2 of The Eleven Comedies from Project Gutenberg...");
            volumes[ebook] = await FetchAsync(root, ebook, cancellationToken);
        }

        // Every play is read before any is installed, so that a text that has
        // changed leaves the library as it was.
        progress.Report("Aristophanes: reading the plays...");
        var texts = _plays
            .Select(p => (Play: p, Nodes: AthenianSocietyLoader.Read(volumes[p.Ebook], p.Heading, _lines[p.Number])))
            .ToList();

        var authorId = await _authorRepo.UpsertAsync(new Author
        {
            CtsUrn = AuthorUrn,
            Name = "Aristophanes",
            Namespace = "greekLit"
        }, cancellationToken);

        foreach (var (play, nodes) in texts)
        {
            progress.Report($"Aristophanes: {play.Title}...");
            await InstallAsync(authorId, play.Number, play.Ebook, play.Title, nodes, cancellationToken);
        }

        progress.Report($"Aristophanes: {texts.Count} plays in English, {PassagesInstalled:N0} passages.");
        return IngestOutcome.Clean;
    }

    private async Task<string> FetchAsync(string root, int ebook, CancellationToken ct)
    {
        var path = Path.Combine(root, $"{ebook}-8.txt");
        if (!File.Exists(path))
        {
            await _downloader.DownloadAsync(GutenbergHtml.MirrorTextUrl(ebook), path, new Progress<string>(_ => { }), ct);
        }

        return await File.ReadAllTextAsync(path, Encoding.Latin1, ct);
    }

    private async Task InstallAsync(
        int authorId, string number, int ebook, string title,
        List<(string Citation, string Text, string Kind)> nodes, CancellationToken ct)
    {
        var urn = EditionUrn(number);

        var workId = await _workRepo.UpsertAsync(
            new Work { AuthorId = authorId, CtsUrn = $"{AuthorUrn}.tlg{number}", Title = title }, ct);

        var editionId = await _editionRepo.UpsertAsync(new Edition
        {
            WorkId = workId,
            CtsUrn = urn,
            Kind = EditionKind.Translation,
            Language = "eng",
            Translator = "The Athenian Society (1912)",
            SourcePath = urn,
            Collection = CollectionKey
        }, ct);

        await _editionRepo.ClearTextNodesAsync(editionId, ct);
        await _textNodeRepo.BulkInsertAsync(nodes.Select((node, i) => new TextNode
        {
            EditionId = editionId,
            CitationRef = $"{urn}.{node.Citation}",
            SortOrder = i,
            Text = node.Text,
            NodeKind = node.Kind
        }).ToList(), ct);

        await _headerRepo.SaveAsync(editionId, new EditionHeader
        {
            Title = $"{title}, translated for the Athenian Society",
            Author = "Aristophanes",
            Publisher = "The Athenian Society",
            PublicationPlace = "London",
            PublicationDate = "1912",
            SourceDescription = $"The Eleven Comedies, {(ebook == 8688 ? "first" : "second")} of two volumes; the translator is not "
                + $"named. Transcribed by the Online Distributed Proofreading Team for Project Gutenberg (ebook {ebook}). The "
                + "introductions and footnotes are not included.",
            EditionStatement = "The translation is prose and the book has no line numbers. Each passage is cited here by the line of "
                + "the Perseus Greek it starts at: matched by a program, and where that was unsure, and inside the long speeches, "
                + "placed by an AI (Claude) reading the English against the Greek. No classicist has checked the numbers.",
            Availability = "Public domain (published in 1912, translator not named)."
        }, ct);

        PassagesInstalled += nodes.Count(n => n.Kind == TextNodeKinds.Line);
    }
}
