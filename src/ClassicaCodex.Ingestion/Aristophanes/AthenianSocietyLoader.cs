using System.Text;
using System.Text.RegularExpressions;
using ClassicaCodex.Core.Aristophanes;
using ClassicaCodex.Core.Models;

namespace ClassicaCodex.Ingestion.Aristophanes;

/// <summary>
/// Reads one play out of a volume of The Eleven Comedies (The Athenian
/// Society, London, 1912) in Project Gutenberg's plain text.
///
/// A play is paragraphs between blank lines, from the heading after its
/// "SCENE:" to "FINIS OF". A paragraph opens with the speaker's name in
/// capitals; one that does not goes on with the speech before it. Stage
/// directions are in brackets and italics, (_thus_), and the numbers of the
/// footnotes in square brackets.
///
/// What comes out has the shape Perseus gives its own English of the Birds,
/// which is this same translation: a speaker, then the speech under the number
/// of the Greek line it starts at, a long one in several passages. The numbers
/// come from <see cref="AristophanesLines"/>, and they are only right for the
/// text they were made from, so a text that is cut up differently is refused.
/// </summary>
public static class AthenianSocietyLoader
{
    private const string Capital = @"[A-Z\xC0-\xDE]";
    private const string Capitals = @"[A-Z\xC0-\xDE'\-]";

    private static readonly Regex Note = new(@"\s?\[(?:\d+|\*+|\w)\]", RegexOptions.Compiled);

    private static readonly Regex Direction = new(@"\(_[^()]*\)|\[_[^\[\]]*\]?", RegexOptions.Compiled);
    private static readonly Regex Opening = new(@"\G\s*(\(_[^()]*\)|\[_[^\[\]]*\]?)\s*(?:\.(?!\.))?\s*", RegexOptions.Compiled);
    private static readonly Regex Closing = new(@"\s*(\(_[^()]*\)|\[_[^\[\]]*\]?)\s*(\.?)\s*\z", RegexOptions.Compiled);

    /// <summary>A paragraph that is nothing but a direction: the scene changes, a chorus is lost.</summary>
    private static readonly Regex DirectionAlone = new(@"\A\s*\[?_[^_]*_\]?\s*\z", RegexOptions.Compiled);

    /// <summary>CHORUS. or DICAEOPOLIS (_alone_). or CARIO. (_To himself._)</summary>
    private static readonly Regex Name = new(
        $@"\A((?:{Capital}{Capitals}*|OF|AND|THE|A)(?:[ ,]+(?:{Capital}{Capitals}*))*)"
        + @"(\s*\((?:[^()]|\([^()]*\))*\))?\.(\s*\((?:_[^()]*)\)\.?)?\s+", RegexOptions.Compiled);

    /// <summary>The same where the book left out the full stop, or the speech starts on the next line.</summary>
    private static readonly Regex BareName = new(
        $@"\A((?:{Capital}{Capitals}+)(?: (?:or|OF|{Capital}{Capitals}+))*)(\s*\(_[^)]*\))?\.?(?:\s+|\z)", RegexOptions.Compiled);

    private static readonly Regex NotedName = new($@"\A((?:{Capitals}+ ?)+)(\.?)\[\d+\]", RegexOptions.Compiled);

    private sealed class Paragraph
    {
        /// <summary>Null for a paragraph that goes on with the speech before it.</summary>
        public string? Speaker { get; init; }

        public List<string> Directions { get; init; } = new();
        public string Text { get; set; } = string.Empty;

        /// <summary>A direction on a line of its own, which is not one of the numbered paragraphs.</summary>
        public bool IsDirection { get; init; }
    }

    /// <summary>The play's speakers, stage directions and passages in order, each passage cited by its line of the Greek.</summary>
    /// <exception cref="InvalidDataException">The text is not the one the line numbers were made for.</exception>
    public static List<(string Citation, string Text, string Kind)> Read(
        string volume, string heading, IReadOnlyList<AristophanesLine> lines)
    {
        var (scene, body) = Play(volume.Replace("\r\n", "\n"), heading);
        var nodes = new List<(string Citation, string Text, string Kind)>();
        var (speakers, directions) = (0, 0);

        void Speaker(string name) => nodes.Add(($"speaker{++speakers}", name, TextNodeKinds.Speaker));
        void Stage(string direction) => nodes.Add(($"stage{++directions}", Bare(direction), TextNodeKinds.Stage));

        Stage(scene);

        var at = 0;
        var number = -1;
        foreach (var paragraph in Paragraphs(body))
        {
            if (paragraph.IsDirection)
            {
                Stage(paragraph.Text);
                continue;
            }

            number++;
            if (paragraph.Speaker != null) Speaker(DisplayName(paragraph.Speaker));
            foreach (var direction in paragraph.Directions) Stage(direction);

            var start = at;
            while (at < lines.Count && lines[at].Paragraph == number) at++;

            foreach (var (text, citation) in Passages(paragraph.Text, lines, start, at, heading, number))
            {
                var (before, spoken, after) = Directed(text);
                foreach (var direction in before) Stage(direction);
                if (spoken.Length > 0) nodes.Add((citation, spoken, TextNodeKinds.Line));
                foreach (var direction in after) Stage(direction);
            }
        }

        if (at != lines.Count) throw Changed(heading, number + 1);
        return nodes;
    }

    private static (string Scene, string Body) Play(string volume, string heading)
    {
        var end = volume.IndexOf($"FINIS OF \"{heading}\"", StringComparison.Ordinal);
        var scene = end < 0 ? -1 : volume.LastIndexOf("\nSCENE", end, StringComparison.Ordinal);
        var start = scene < 0 ? -1 : volume.IndexOf($"\n{heading}\n", scene, end - scene, StringComparison.Ordinal);
        if (start < 0) throw new InvalidDataException($"The play {heading} is not in this volume.");

        var setting = volume[(scene + 1)..start];
        var blank = setting.IndexOf("\n\n", StringComparison.Ordinal);
        return (blank < 0 ? setting : setting[..blank], volume[(start + heading.Length + 2)..end]);
    }

    private static List<Paragraph> Paragraphs(string body)
    {
        var paragraphs = new List<Paragraph>();

        foreach (var piece in Regex.Split(body, @"\n\s*\n"))
        {
            var text = piece.Trim('\n');

            // Under the heading of two of the plays: THE ECCLESIAZUSAE / or / Women In Council.
            if (text.Trim() is "" or "or" or "The Women's Festival" or "Women In Council"
                || text.All(c => c == '*' || char.IsWhiteSpace(c))
                || text.StartsWith("[* Transcriber", StringComparison.Ordinal)) continue;

            if (DirectionAlone.IsMatch(text))
            {
                paragraphs.Add(new Paragraph { IsDirection = true, Text = text });
                continue;
            }

            text = NotedName.Replace(text, "$1$2");
            var name = Name.Match(text);
            if (!name.Success) name = BareName.Match(text);

            if (name.Success && name.Groups[1].Length > 2)
            {
                paragraphs.Add(new Paragraph
                {
                    Speaker = name.Groups[1].Value,
                    Directions = name.Groups.Cast<Group>().Skip(2).Where(g => g.Success).Select(g => g.Value).ToList(),
                    Text = text[name.Length..]
                });
            }
            else if (paragraphs.LastOrDefault() is { Speaker: not null } last && string.IsNullOrWhiteSpace(last.Text))
            {
                last.Text = text;
            }
            else
            {
                paragraphs.Add(new Paragraph { Text = text });
            }
        }

        return paragraphs;
    }

    /// <summary>The paragraph cut where the table says a passage starts, footnote numbers out and directions still in.</summary>
    private static IEnumerable<(string Text, string Citation)> Passages(
        string paragraph, IReadOnlyList<AristophanesLine> lines, int from, int to, string heading, int number)
    {
        var text = Note.Replace(paragraph, "");
        var spoken = Regex.Matches(Direction.Replace(text, d => new string(' ', d.Length)), @"\S+");

        if (from == to || lines[from].Word != 0 || (spoken.Count == 0) != (lines[from].FirstWord.Length == 0))
            throw Changed(heading, number);

        for (var i = from; i < to; i++)
        {
            var line = lines[i];
            if (spoken.Count > 0 && (line.Word >= spoken.Count || spoken[line.Word].Value != line.FirstWord))
                throw Changed(heading, number);

            var start = i == from ? 0 : spoken[line.Word].Index;
            var end = i + 1 == to ? text.Length
                : lines[i + 1].Word < spoken.Count ? spoken[lines[i + 1].Word].Index
                : throw Changed(heading, number);
            yield return (text[start..end], line.Citation);
        }
    }

    /// <summary>
    /// What is spoken, and the directions before and after it. One in the
    /// middle stays where it is, in its brackets: it has no line of its own.
    /// </summary>
    private static (List<string> Before, string Spoken, List<string> After) Directed(string text)
    {
        var (before, after) = (new List<string>(), new List<string>());

        while (Opening.Match(text) is { Success: true } opening)
        {
            before.Add(opening.Groups[1].Value);
            text = text[opening.Length..];
        }

        while (Closing.Match(text) is { Success: true } closing)
        {
            after.Insert(0, closing.Groups[1].Value);
            var stop = closing.Groups[2].Value;
            text = text[..closing.Index];
            if (stop.Length > 0 && text.Length > 0 && !".!?".Contains(text[^1])) text += stop;
        }

        return (before, Plain(Direction.Replace(text, d => $"({Bare(d.Value)})")), after);
    }

    /// <summary>On one line, without the marks of plain-text italics, and with real dashes.</summary>
    private static string Plain(string text) =>
        Regex.Replace(text.Replace("_", "").Replace("--", "—"), @"\s+", " ").Trim();

    /// <summary>A direction without its brackets.</summary>
    private static string Bare(string direction) =>
        Plain(Direction.Match(direction) is { Success: true } marked ? marked.Value : direction).Trim('(', ')', '[', ']');

    /// <summary>
    /// The speaker as Perseus writes one: "Sausage-Seller", "Chorus of Old
    /// Men". Three names the book misprints are put right, because the reader
    /// would take them for other characters.
    /// </summary>
    internal static string DisplayName(string printed)
    {
        var name = Regex.Replace(printed, @"\A(?:A|AN|THE) ", "").Replace("--", "-")
            .Replace(" or ", " OF ").Replace("CAIRO", "CARIO").Replace("INKEEPER", "INNKEEPER").ToLowerInvariant();

        var display = new StringBuilder(name.Length);
        for (var i = 0; i < name.Length; i++)
            display.Append(i == 0 || name[i - 1] is ' ' or '-' ? char.ToUpperInvariant(name[i]) : name[i]);

        return display.ToString().Replace(" Of ", " of ").Replace(" And ", " and ").Replace(" To ", " to ");
    }

    private static InvalidDataException Changed(string heading, int paragraph) => new(
        $"{heading}, paragraph {paragraph + 1}: the text is not the one its line numbers were made for. "
        + "Project Gutenberg may have revised it.");
}
