using System.Drawing.Text;
using System.Text;
using ClassicaCodex.Core.Models;

namespace ClassicaCodex.UI;

/// <summary>
/// Picks a font that can actually draw a passage.
///
/// <b>This exists because cuneiform came out as circles.</b> The reader draws
/// every edition in its reading font - Palatino Linotype for sources, Georgia
/// for translations - and neither has a glyph above U+FFFF. Cuneiform is at
/// U+12000 and up, so Windows substituted, and an Oracc tablet appeared as
/// rows of small rings: convincing enough to look like a rendering choice
/// rather than a missing font, and wrong on every line.
///
/// Nothing else was wrong. The text, the word index and search were all
/// correct the whole time; only the drawing was.
///
/// <b>Why the text decides and not the language.</b> Oracc publishes each work
/// twice, as a transliteration and as cuneiform, and both are recorded as
/// <c>akk</c> and <c>Original</c> - the language is identical and the script is
/// not. Asking the language which font to use would therefore give the same
/// answer for both and be wrong for one of them. Asking the characters cannot.
/// The Pyramid Texts arrive the same way, in hieroglyphs and in
/// transliteration, both <c>egy</c> and both Original.
/// </summary>
internal static class ScriptFonts
{
    /// <summary>
    /// A script that needs a font of its own, the codepoints that identify it,
    /// and the fonts that can draw it, best first.
    /// </summary>
    private sealed record Script(
        string Name, (int First, int Last)[] Ranges, string[] Families, bool RightToLeft = false)
    {
        public bool Contains(int codepoint)
        {
            foreach (var (first, last) in Ranges)
            {
                if (codepoint >= first && codepoint <= last) return true;
            }

            return false;
        }
    }

    /// <summary>
    /// The cuneiform range: the signs themselves, their numbers and
    /// punctuation, and the Early Dynastic additions.
    ///
    /// Segoe UI Historic ships with Windows 10 and 11, so on a normal machine
    /// the first entry is the answer and nothing has to be installed. The rest
    /// are what somebody who works with these texts is likely to have already.
    /// An installation with none of them keeps the reading font and the circles
    /// - which is no worse than before, and better than an exception.
    /// </summary>
    private static readonly Script Cuneiform = new(
        "cuneiform",
        new[] { (0x12000, 0x1254F) },
        new[] { "Segoe UI Historic", "Noto Sans Cuneiform", "Akkadian", "CuneiformComposite", "Santakku" });

    /// <summary>
    /// Egyptian hieroglyphs: the original block, the format controls that mark
    /// quadrat layout, and Extended-A.
    ///
    /// <b>Segoe UI Historic does not cover all of this, and cannot be made
    /// to.</b> It carries 1,071 of the 1,072 signs in the original block and
    /// none of the 4,000 in Extended-A, which Unicode added in 15.1 and no
    /// font shipped with Windows has caught up with. In the Pyramid Texts that
    /// is 1.35% of the signs - but they are scattered, so one passage in five
    /// shows a box where a sign should be. The later families here are what
    /// someone who works with these texts may have installed; none of them is
    /// required, and none is shipped, because this application redistributes no
    /// fonts.
    /// </summary>
    private static readonly Script EgyptianHieroglyphs = new(
        "Egyptian hieroglyphs",
        new[] { (0x13000, 0x1345F), (0x13460, 0x143FF) },
        new[] { "Segoe UI Historic", "Noto Sans Egyptian Hieroglyphs", "NewGardiner", "Aegyptus", "JSeshFont" });

    /// <summary>
    /// Hebrew: the letters, the vowel points and the cantillation marks, and
    /// the presentation forms some editions use for letters with dagesh.
    ///
    /// <b>The reading font cannot draw a single letter of it.</b> Palatino
    /// Linotype and Georgia have no Hebrew at all, so Windows would substitute
    /// a font per run and place the points against glyphs they were not
    /// designed for. Times New Roman ships with every Windows and carries all
    /// 27 letters, all 13 points and all 30 cantillation marks, measured from
    /// the font itself; the families before it are the ones made for pointed
    /// and accented text, for whoever has installed one.
    ///
    /// Written right to left, which is the other thing the reader has to know
    /// about it - see SyncListView.
    /// </summary>
    private static readonly Script Hebrew = new(
        "Hebrew",
        new[] { (0x0591, 0x05F4), (0xFB1D, 0xFB4F) },
        new[] { "SBL Hebrew", "Ezra SIL", "Taamey Frank CLM", "Times New Roman" },
        RightToLeft: true);

    /// <summary>
    /// Arabic: the letters and vowel signs, the supplement and the
    /// Extended-A block that carry the Quran's annotation marks, and the
    /// presentation forms.
    ///
    /// The case is Hebrew's over again. The reading fonts have no Arabic, and
    /// the Quran is written with more marks than any other Arabic text - the
    /// small high letters, the pause signs, the small waw and yeh - which a
    /// substituted font places badly or not at all. Times New Roman draws
    /// every character in the Tanzil text, checked one by one; the families
    /// before it were designed for the Quran's marks, for whoever has one.
    ///
    /// Also written right to left, and so is the translation of Aristotle's
    /// Poetics into Arabic that was already in the library: it was drawn left
    /// to right in Palatino until this existed.
    ///
    /// The last range stops at its last letter, not at the end of the block:
    /// the block ends with U+FEFF, the byte-order mark, which some Greek
    /// editions carry in their text. One of those was enough to have the whole
    /// edition drawn right to left.
    /// </summary>
    private static readonly Script Arabic = new(
        "Arabic",
        new[] { (0x0600, 0x06FF), (0x0750, 0x077F), (0x08A0, 0x08FF), (0xFB50, 0xFDFF), (0xFE70, 0xFEFC) },
        new[] { "Amiri Quran", "Scheherazade New", "Noto Naskh Arabic", "Times New Roman" },
        RightToLeft: true);

    private static readonly Script[] Scripts = { Cuneiform, EgyptianHieroglyphs, Hebrew, Arabic };

    /// <summary>
    /// How much of an edition is examined before concluding it needs no
    /// special font.
    ///
    /// An edition in one of these scripts is in it on every line, so its first
    /// pages settle the answer. Migne is 286,531 lines, and reading all of them
    /// to find out it is Latin would be a measurable pause on every work
    /// opened.
    ///
    /// The cost of the cap is a passage of cuneiform quoted inside a long work
    /// in another script, which would keep the reading font and the circles.
    /// No collection in this library is shaped that way; a per-row font would
    /// be the fix if one ever is, and it would mean making every row-height
    /// measurement font-specific too.
    /// </summary>
    private const int CharactersExamined = 20_000;

    /// <summary>
    /// The font family these passages need, or null to use the reading font.
    /// </summary>
    internal static string? FamilyFor(IReadOnlyList<TextNode> nodes)
    {
        var script = ScriptOf(nodes);
        return script == null ? null : FirstInstalled(script.Families);
    }

    internal static bool NeedsCuneiform(IReadOnlyList<TextNode> nodes) =>
        ReferenceEquals(ScriptOf(nodes), Cuneiform);

    internal static bool NeedsEgyptian(IReadOnlyList<TextNode> nodes) =>
        ReferenceEquals(ScriptOf(nodes), EgyptianHieroglyphs);

    internal static bool ContainsCuneiform(string text) =>
        ReferenceEquals(ScriptOf(text), Cuneiform);

    internal static bool ContainsEgyptian(string text) =>
        ReferenceEquals(ScriptOf(text), EgyptianHieroglyphs);

    /// <summary>Whether most of the letters in a string are Hebrew.</summary>
    internal static bool ContainsHebrew(string text) =>
        ReferenceEquals(ScriptOf(text), Hebrew);

    /// <summary>Whether most of the letters in a string are Arabic.</summary>
    internal static bool ContainsArabic(string text) =>
        ReferenceEquals(ScriptOf(text), Arabic);

    /// <summary>
    /// Whether these passages are written right to left, and should be drawn
    /// from the right edge of the pane.
    /// </summary>
    internal static bool IsRightToLeft(IReadOnlyList<TextNode> nodes) =>
        ScriptOf(nodes)?.RightToLeft == true;

    private static Script? ScriptOf(IReadOnlyList<TextNode> nodes) => ScriptOf(nodes.Select(n => n.Text));

    private static Script? ScriptOf(string text) => ScriptOf(new[] { text });

    /// <summary>
    /// The script these texts are in, or null for one the reading font can
    /// already draw.
    ///
    /// <b>Hebrew or Arabic only if most of the letters are.</b> Either one
    /// turns the whole text to be read from the right, and an edition can have
    /// a letter of it and still be Greek: a word quoted, or the Arabic letter
    /// U+0772, which some Greek editions have where a numeral should have a
    /// line over it. When the first such letter decided, Eusebius was drawn
    /// right to left. Letters alone are counted, as pointed Hebrew has more
    /// marks than letters. It is never close: with every collection installed,
    /// no edition has between 5 and 95 letters in a hundred in these scripts.
    ///
    /// <b>One sign is enough for cuneiform or hieroglyphs.</b> They turn
    /// nothing, the reading font has none of them, and the German translations
    /// of Egyptian texts use a few to bracket the royal names.
    ///
    /// All the scripts are looked for in the same pass. Asking once per script
    /// would read Migne through twice to establish it is Latin both times.
    ///
    /// Over runes rather than chars: cuneiform and hieroglyphs are above
    /// U+FFFF and therefore arrive as surrogate pairs, and a loop over chars
    /// would compare two halves that are each in the D800 range and find
    /// nothing.
    /// </summary>
    private static Script? ScriptOf(IEnumerable<string?> texts)
    {
        int hebrew = 0, arabic = 0, others = 0, examined = 0;
        Script? signs = null;

        foreach (var text in texts)
        {
            if (string.IsNullOrEmpty(text)) continue;

            foreach (var rune in text.EnumerateRunes())
            {
                var script = ScriptOf(rune.Value);
                if (script is { RightToLeft: false }) signs ??= script;

                if (!Rune.IsLetter(rune)) continue;

                if (ReferenceEquals(script, Hebrew)) hebrew++;
                else if (ReferenceEquals(script, Arabic)) arabic++;
                else others++;
            }

            examined += text.Length;
            if (examined >= CharactersExamined) break;
        }

        if (hebrew + arabic > others) return hebrew >= arabic ? Hebrew : Arabic;
        return signs;
    }

    /// <summary>
    /// The script one character belongs to, or null.
    ///
    /// The cheap rejection is what keeps this off the critical path for the
    /// Greek and Latin that is most of the library: Latin is below the Hebrew
    /// block, and Greek - polytonic included, at U+1F00 - sits in the gap
    /// between Arabic and the Hebrew and Arabic presentation forms.
    /// </summary>
    private static Script? ScriptOf(int codepoint)
    {
        if (codepoint < 0x0591 || (codepoint > 0x08FF && codepoint < 0xFB1D) || (codepoint > 0xFEFC && codepoint <= 0xFFFF)) return null;

        foreach (var script in Scripts)
        {
            if (script.Contains(codepoint)) return script;
        }

        return null;
    }

    /// <summary>
    /// The first of these families this machine has, or null for none of them.
    ///
    /// The installed list is read once. It is read through a GDI+ collection
    /// that is cheap to ask and not cheap to build, and the answer does not
    /// change while the application is running.
    /// </summary>
    internal static string? FirstInstalled(IReadOnlyList<string> families)
    {
        foreach (var family in families)
        {
            if (Installed.Contains(family)) return family;
        }

        return null;
    }

    private static readonly Lazy<HashSet<string>> InstalledFamilies = new(() =>
    {
        try
        {
            using var collection = new InstalledFontCollection();
            return collection.Families
                .Select(f => f.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            // A machine that cannot enumerate its fonts keeps the reading
            // font, which is what it had before any of this.
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
    });

    private static HashSet<string> Installed => InstalledFamilies.Value;
}
