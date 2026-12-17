using System.Reflection;

namespace ClassicaCodex.Core.Aristophanes;

/// <summary>
/// Where one passage of the 1912 English starts, in that text and in the Greek.
/// </summary>
/// <param name="Paragraph">Which paragraph of the play's speeches, from 0.</param>
/// <param name="Word">
/// Which word of the paragraph, from 0, not counting its stage directions.
/// More than 0 where a long speech goes on into another passage.
/// </param>
/// <param name="FirstWord">
/// That word as it is printed, which is how a text that has changed since the
/// table was made is noticed. Empty for a paragraph with nothing spoken in it.
/// </param>
/// <param name="Citation">
/// The line of the Perseus Greek: "52", "69b" for the second part of a verse
/// two speakers share, "2.342" in an ode that Perseus numbers apart.
/// </param>
public sealed record AristophanesLine(int Paragraph, int Word, string FirstWord, string Citation);

/// <summary>
/// The Greek line at which each speech of the Athenian Society's Aristophanes
/// (1912) begins, for the nine plays the library has no other English of.
///
/// The translation is prose and the book has no line numbers, so without this
/// it could be read but not read beside the Greek. The table was made once, by
/// tools/AristophanesLines, and says nothing of the text but the first word of
/// each passage: the translation itself is downloaded from Project Gutenberg.
/// </summary>
public static class AristophanesLines
{
    private const string ResourceName = "ClassicaCodex.Core.Aristophanes.AristophanesLines.tsv";

    private static readonly Lazy<IReadOnlyDictionary<string, IReadOnlyList<AristophanesLine>>> LazyPlays = new(Load);

    /// <summary>The passages of each play in order, by its number in the TLG's Aristophanes: "009" is the Frogs.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<AristophanesLine>> Plays => LazyPlays.Value;

    private static IReadOnlyDictionary<string, IReadOnlyList<AristophanesLine>> Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"{ResourceName} is not in the assembly.");
        using var reader = new StreamReader(stream);

        var plays = new Dictionary<string, List<AristophanesLine>>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } row)
        {
            if (row.Length == 0) continue;

            var parts = row.Split('\t');
            if (!plays.TryGetValue(parts[0], out var lines)) plays[parts[0]] = lines = new List<AristophanesLine>();
            lines.Add(new AristophanesLine(int.Parse(parts[1]), int.Parse(parts[2]), parts[3], parts[4]));
        }

        return plays.ToDictionary(p => p.Key, p => (IReadOnlyList<AristophanesLine>)p.Value, StringComparer.Ordinal);
    }
}
