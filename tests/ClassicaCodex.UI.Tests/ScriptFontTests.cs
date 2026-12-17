using ClassicaCodex.Core.Models;
using Xunit;

namespace ClassicaCodex.UI.Tests;

/// <summary>
/// Choosing a font that can draw the text.
///
/// <b>The surrogate pair is the whole point.</b> Every cuneiform codepoint is
/// above U+FFFF, so in a C# string each sign is two chars, both of them in the
/// D800-DFFF range. A detector written as a loop over chars compares those
/// halves against 0x12000, finds nothing, and reports a tablet as needing no
/// special font - which is exactly the state that shipped in 3.13.0 and showed
/// an Oracc tablet as rows of small circles.
/// </summary>
public class ScriptFontTests
{
    /// <summary>Four signs from the start of the block: A, BA, GA, cuneiform numeric one.</summary>
    private const string Cuneiform = "\U00012000\U00012040\U00012100\U00012415";

    private static TextNode Line(string text) => new() { Text = text };

    [Fact]
    public void CuneiformIsFoundEvenThoughEverySignIsASurrogatePair()
    {
        // If this ever stops holding, the test is no longer testing what it
        // was written for.
        Assert.True(Cuneiform.Length > Cuneiform.EnumerateRunes().Count(),
            "The sample is expected to be surrogate pairs - two chars per sign.");

        Assert.True(ScriptFonts.ContainsCuneiform(Cuneiform));
    }

    [Theory]
    [InlineData("in 2 day in")]                       // the English gloss pane
    [InlineData("a-na ṣi-bu-ti-šu")]                  // the transliteration edition
    [InlineData("μῆνιν ἄειδε θεά")]                   // Greek
    [InlineData("tẽ dñicalis t̾re nr̃e")]              // a medieval Latin line
    [InlineData("")]
    public void EverythingElseNeedsNoSpecialFont(string text)
    {
        Assert.False(ScriptFonts.ContainsCuneiform(text));
    }

    /// <summary>
    /// The two Oracc editions of one work are both akk/Original and differ
    /// only in script, so this is the distinction the whole fix rests on.
    /// </summary>
    [Fact]
    public void TheTwoOraccEditionsOfOneWorkAreToldApart()
    {
        var cuneiform = new[] { Line(Cuneiform), Line(Cuneiform) };
        var transliteration = new[] { Line("a-na ṣi-bu-ti-šu"), Line("ša₂ KUR-e") };

        Assert.True(ScriptFonts.NeedsCuneiform(cuneiform));
        Assert.False(ScriptFonts.NeedsCuneiform(transliteration));
    }

    /// <summary>
    /// One cuneiform line anywhere in the examined span is enough - an edition
    /// whose first lines are broken away and empty still gets its font.
    /// </summary>
    [Fact]
    public void AnEditionThatStartsWithEmptyLinesIsStillCuneiform()
    {
        var nodes = new[] { Line(""), Line(""), Line(Cuneiform) };

        Assert.True(ScriptFonts.NeedsCuneiform(nodes));
    }

    /// <summary>
    /// The scan stops. Migne is 286,531 lines and reading all of them to
    /// conclude it is Latin would be a pause on every work opened, so a
    /// cuneiform line far past the cap is deliberately not found.
    /// </summary>
    [Fact]
    public void TheScanStopsRatherThanReadingAWholeCorpus()
    {
        var nodes = Enumerable.Range(0, 4000)
            .Select(_ => Line(new string('a', 100)))
            .Append(Line(Cuneiform))
            .ToList();

        Assert.False(ScriptFonts.NeedsCuneiform(nodes));
    }

    /// <summary>
    /// A family nobody has resolves to null rather than to a font name that
    /// would then fail to construct.
    /// </summary>
    [Fact]
    public void AnUninstalledFamilyResolvesToNothing()
    {
        Assert.Null(ScriptFonts.FirstInstalled(new[] { "No Such Font 8831" }));
    }

    /// <summary>
    /// And on a machine that has one, it is chosen. Segoe UI Historic ships
    /// with Windows 10 and 11 and carries the cuneiform block, which is why
    /// the fix needs nothing installed; the assertion is conditional because
    /// the test must not fail on a Windows that does not have it.
    /// </summary>
    [Fact]
    public void CuneiformResolvesToAnInstalledFontWhereThereIsOne()
    {
        var chosen = ScriptFonts.FamilyFor(new[] { Line(Cuneiform) });
        var segoe = ScriptFonts.FirstInstalled(new[] { "Segoe UI Historic" });

        if (segoe == null) return;

        Assert.Equal("Segoe UI Historic", chosen);
    }

    [Fact]
    public void TextThatNeedsNothingSpecialAsksForNoFont()
    {
        Assert.Null(ScriptFonts.FamilyFor(new[] { Line("μῆνιν ἄειδε θεά") }));
    }

    /// <summary>The opening signs of Pyr. 23.16a, from the pyramid of Unas.</summary>
    private const string Hieroglyphs = "\U00013268\U00013049 \U0001300B\U00013081";

    /// <summary>A sign from Extended-A, which Unicode added in 15.1.</summary>
    private const string ExtendedHieroglyph = "\U0001401F";

    /// <summary>
    /// The Pyramid Texts arrive the same way the Oracc tablets do - the same
    /// work in two scripts, both recorded as egy and Original - so the font
    /// has to be chosen from the characters here too.
    /// </summary>
    [Fact]
    public void TheTwoReadingsOfAPyramidAreToldApart()
    {
        var signs = new[] { Line(Hieroglyphs), Line(Hieroglyphs) };
        var transliteration = new[] { Line("Wśr(.w) ꞽč n ⸗k mśč̣č̣.w Wnꞽś"), Line("č̣(ṭ) mṭw") };

        Assert.True(ScriptFonts.NeedsEgyptian(signs));
        Assert.False(ScriptFonts.NeedsEgyptian(transliteration));
    }

    /// <summary>
    /// Both scripts are looked for in one pass over the text, so neither can
    /// be mistaken for the other - they are adjacent planes and a range
    /// written one codepoint wide at either end would silently swap the font
    /// on an entire collection.
    /// </summary>
    [Fact]
    public void CuneiformAndHieroglyphsAreNotConfusedForEachOther()
    {
        Assert.True(ScriptFonts.ContainsCuneiform(Cuneiform));
        Assert.False(ScriptFonts.ContainsEgyptian(Cuneiform));

        Assert.True(ScriptFonts.ContainsEgyptian(Hieroglyphs));
        Assert.False(ScriptFonts.ContainsCuneiform(Hieroglyphs));
    }

    /// <summary>
    /// A sign from the newer block still asks for the hieroglyph font. No font
    /// on Windows can draw it today, so the reader gets an empty box either
    /// way - but the rest of the line is drawn correctly, which it would not
    /// be if an unrecognised sign left the whole passage in the reading font.
    /// </summary>
    [Fact]
    public void ASignFromTheNewerBlockStillAsksForTheHieroglyphFont()
    {
        Assert.True(ScriptFonts.ContainsEgyptian(ExtendedHieroglyph));
    }

    [Fact]
    public void HieroglyphsResolveToAnInstalledFontWhereThereIsOne()
    {
        var chosen = ScriptFonts.FamilyFor(new[] { Line(Hieroglyphs) });
        var segoe = ScriptFonts.FirstInstalled(new[] { "Segoe UI Historic" });

        if (segoe == null) return;

        Assert.Equal("Segoe UI Historic", chosen);
    }

    /// <summary>Isaiah 6.2, pointed and accented, as the Leningrad Codex has it.</summary>
    private const string Hebrew = "שְׂרָפִ֨ים עֹמְדִ֤ים ׀ מִמַּ֨עַל֙ ל֔וֹ";

    /// <summary>
    /// Hebrew is the first script here on the Basic Multilingual Plane, so the
    /// fast rejection that skips every char below U+FFFF has to let it
    /// through - and still skip Greek, which sits on either side of it.
    /// </summary>
    [Fact]
    public void HebrewIsFoundAndIsTheOnlyScriptReadRightToLeft()
    {
        Assert.True(ScriptFonts.ContainsHebrew(Hebrew));
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line(Hebrew) }));

        Assert.False(ScriptFonts.IsRightToLeft(new[] { Line(Cuneiform) }));
        Assert.False(ScriptFonts.IsRightToLeft(new[] { Line("μῆνιν ἄειδε θεά") }));
        Assert.False(ScriptFonts.ContainsHebrew("Ἀγαμέμνων κούρην ἄμεινον"));
    }

    /// <summary>
    /// The JPS translation beside it is English, and stays in the reading
    /// font, left to right.
    /// </summary>
    [Fact]
    public void TheTranslationBesideTheHebrewIsNotRightToLeft() =>
        Assert.False(ScriptFonts.IsRightToLeft(new[] { Line("Above Him stood the seraphim; each one had six wings") }));

    [Fact]
    public void HebrewResolvesToAFontWithTheVowelPoints()
    {
        var chosen = ScriptFonts.FamilyFor(new[] { Line(Hebrew) });
        var times = ScriptFonts.FirstInstalled(new[] { "Times New Roman" });

        if (times == null) return;

        Assert.NotNull(chosen);
    }

    /// <summary>Sura 72.1, "Say: it has been revealed to me that a company of the jinn listened", in Tanzil's Uthmani text.</summary>
    private const string Arabic = "قُلْ أُوحِىَ إِلَىَّ أَنَّهُ ٱسْتَمَعَ نَفَرٌ مِّنَ ٱلْجِنِّ فَقَالُوٓا۟ إِنَّا سَمِعْنَا قُرْءَانًا عَجَبًا";

    /// <summary>
    /// Arabic is the second script read right to left, and the cheap
    /// rejection had to be widened to let it through: it sits above Hebrew
    /// and below Greek Extended, which must still be skipped.
    /// </summary>
    [Fact]
    public void ArabicIsFoundAndReadRightToLeft()
    {
        Assert.True(ScriptFonts.ContainsArabic(Arabic));
        Assert.False(ScriptFonts.ContainsHebrew(Arabic));
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line(Arabic) }));

        Assert.False(ScriptFonts.ContainsArabic(Hebrew));
        Assert.False(ScriptFonts.IsRightToLeft(new[] { Line("Ἀγαμέμνων κούρην ἄμεινον") }));
    }

    /// <summary>The Arabic Aristotle that was already in the library, as its edition begins.</summary>
    [Fact]
    public void TheArabicPoeticsIsRightToLeftToo() =>
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line("كتاب أرسطوطالس فى الشعراء") }));

    [Fact]
    public void ArabicResolvesToAFontWithTheQuransMarks()
    {
        var chosen = ScriptFonts.FamilyFor(new[] { Line(Arabic) });
        var times = ScriptFonts.FirstInstalled(new[] { "Times New Roman" });

        if (times == null) return;

        Assert.NotNull(chosen);
    }

    /// <summary>
    /// U+FEFF, the byte-order mark, shows nothing and turns up inside the text
    /// of some Greek editions. It is also the last codepoint of the block the
    /// Arabic presentation forms are in, and while the Arabic range ran to the
    /// end of the block, one of them had a whole Greek edition drawn from the
    /// right in an Arabic font.
    /// </summary>
    [Theory]
    [InlineData("\uFEFFδεινοὶ κατὰ κοιλίαν εἰσὶν οἱ πολύποδες")]
    [InlineData("δεινοὶ κατὰ κοιλίαν \uFEFFεἰσὶν οἱ πολύποδες")]
    [InlineData("\uFEFF")]
    public void AByteOrderMarkDoesNotMakeGreekArabic(string text)
    {
        Assert.False(ScriptFonts.ContainsArabic(text));

        var edition = new[] { Line("μῆνιν ἄειδε θεά"), Line(text) };
        Assert.False(ScriptFonts.IsRightToLeft(edition));
        Assert.Null(ScriptFonts.FamilyFor(edition));
    }

    /// <summary>The first and last assigned presentation forms, and a text with the mark before it.</summary>
    [Theory]
    [InlineData("\uFE70")]
    [InlineData("\uFEFC")]
    [InlineData("\uFEFFكتاب أرسطوطالس فى الشعراء")]
    public void ArabicBesideTheByteOrderMarkIsStillArabic(string text)
    {
        Assert.True(ScriptFonts.ContainsArabic(text));
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line(text) }));
    }

    /// <summary>
    /// A few letters of another script do not turn the text around them. Some
    /// Greek editions have the Arabic letter U+0772 where a numeral should have
    /// a line over it, and some translations quote a word of Hebrew; either
    /// had the whole edition drawn right to left.
    /// </summary>
    [Theory]
    [InlineData("μέχρι εὐθυνῶν, ἐγγυητὰς δ\u0772 ἐκ τοῦ αὐτοῦ τέλους")]
    [InlineData("\u0772ζῷον λογικὸν θνητόν")]
    [InlineData("יום the day of which it is written, and the evening before it")]
    public void OneLetterDoesNotTurnTheTextAroundIt(string text)
    {
        var edition = new[] { Line(text), Line("μῆνιν ἄειδε θεά") };

        Assert.False(ScriptFonts.IsRightToLeft(new[] { Line(text) }));
        Assert.False(ScriptFonts.IsRightToLeft(edition));
        Assert.Null(ScriptFonts.FamilyFor(edition));
    }

    /// <summary>
    /// Nor does a little Greek or Latin turn Hebrew or Arabic. The Hebrew is
    /// pointed, so it has more marks than letters, and only its letters are to
    /// be counted.
    /// </summary>
    [Theory]
    [InlineData("LXX: " + Hebrew)]
    [InlineData("ποιητική كتاب أرسطوطالس فى الشعراء")]
    public void AFewGreekOrLatinLettersDoNotTurnHebrewOrArabic(string text) =>
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line("LXX"), Line(text) }));

    /// <summary>
    /// Cuneiform and hieroglyphs are the other way about: what they need is a
    /// font that has them, so one sign is enough. The German translations of
    /// Egyptian texts have the brackets of the royal names in hieroglyphs.
    /// </summary>
    [Fact]
    public void OneHieroglyphInATranslationIsStillFound()
    {
        var translation = new[] { Line("Stele"), Line("Der König \U00013379Cheperkare\U0001337A, er lebe ewig") };

        Assert.True(ScriptFonts.NeedsEgyptian(translation));
        Assert.False(ScriptFonts.IsRightToLeft(translation));
    }
}
