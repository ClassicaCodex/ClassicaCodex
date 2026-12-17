using Avalonia.Headless.XUnit;
using Avalonia.Media;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Mac.Platform;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Which passages are given a font of their own and drawn from the right.
///
/// Two things once had whole Greek editions drawn from the right in an Arabic
/// font. One is U+FEFF, the byte-order mark, which shows nothing and which some
/// editions carry inside their text: it is the last codepoint of the block the
/// Arabic presentation forms are in, and the Arabic range ran to the end of the
/// block. The other is that a single letter decided for everything around it.
/// </summary>
public class ScriptFontTests
{
    /// <summary>Written as a number: in the source it could not be seen.</summary>
    private const string Mark = "﻿";

    /// <summary>How Aelian's Varia Historia begins.</summary>
    private const string Greek = "δεινοὶ κατὰ κοιλίαν εἰσὶν οἱ πολύποδες";

    private static TextNode Line(string text) => new() { Text = text };

    /// <summary>Android knows its "serif" only when it stands alone.</summary>
    [Fact]
    public void A_face_named_twice_is_listed_once()
    {
        static FontFamily Face(string names) => new(names);

        Assert.Equal(Face("serif"), ScriptFonts.Join(Face("serif"), Face("serif")));
        Assert.Equal(Face("Palatino, Georgia, serif"), ScriptFonts.Join(Face("Palatino"), Face("Palatino, Georgia, serif")));
        Assert.Equal(Face("Hebrew, Georgia, serif, Palatino"), ScriptFonts.Compose(ScriptFonts.Join(Face("Georgia, serif"), Face("Palatino, serif")), "Hebrew"));
        Assert.Equal(Face("avares://App/Fonts#Own, serif"), ScriptFonts.Compose(Face("serif"), "avares://App/Fonts#Own"));
    }

    [Theory]
    [InlineData(Mark + Greek)]
    [InlineData("δεινοὶ κατὰ κοιλίαν " + Mark + "εἰσὶν οἱ πολύποδες")]
    [InlineData(Greek + Mark)]
    [InlineData(Mark)]
    public void A_byte_order_mark_does_not_make_Greek_Arabic(string text)
    {
        Assert.False(ScriptFonts.IsRightToLeft(text));
        Assert.Null(ScriptFonts.FamilyFor(text));

        // As the reader asks, with every passage of the edition.
        var edition = new[] { Line(Greek), Line(text), Line(Greek) };
        Assert.False(ScriptFonts.IsRightToLeft(edition));
        Assert.Null(ScriptFonts.FamilyFor(edition));
    }

    /// <summary>
    /// The letters either side of what was cut away: ordinary ones, the first
    /// and last assigned presentation forms, and a text with the mark before it.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("بسم الله")]
    [InlineData("ﹰ")]
    [InlineData("ﻼ")]
    [InlineData(Mark + "بسم الله")]
    public void Arabic_is_still_drawn_from_the_right_in_its_own_font(string text)
    {
        Assert.True(ScriptFonts.IsRightToLeft(text));
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line(text) }));
        Assert.NotNull(ScriptFonts.FamilyFor(text));
    }

    /// <summary>
    /// A few letters of another script do not turn the text around them: the
    /// Arabic letter some Greek editions have where a numeral should have a
    /// line over it, and a Hebrew word quoted in a translation.
    /// </summary>
    [Theory]
    [InlineData("μέχρι εὐθυνῶν, ἐγγυητὰς δ\u0772 ἐκ τοῦ αὐτοῦ τέλους")]
    [InlineData("\u0772ζῷον λογικὸν θνητόν")]
    [InlineData("יום the day of which it is written, and the evening before it")]
    public void One_letter_does_not_turn_the_text_around_it(string text)
    {
        Assert.False(ScriptFonts.IsRightToLeft(text));
        Assert.Null(ScriptFonts.FamilyFor(text));

        var edition = new[] { Line(text), Line(Greek), Line(Greek) };
        Assert.False(ScriptFonts.IsRightToLeft(edition));
        Assert.Null(ScriptFonts.FamilyFor(edition));
    }

    /// <summary>
    /// Nor does a little Greek turn Hebrew or Arabic. The Hebrew is pointed, so
    /// it has more marks than letters, and only its letters are to be counted.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("LXX: בְּרֵאשִׁית בָּרָא אֱלֹהִים")]
    [InlineData("ποιητική كتاب أرسطوطالس فى الشعراء")]
    public void A_few_Greek_or_Latin_letters_do_not_turn_Hebrew_or_Arabic(string text)
    {
        Assert.True(ScriptFonts.IsRightToLeft(text));
        Assert.True(ScriptFonts.IsRightToLeft(new[] { Line("LXX"), Line(text) }));
        Assert.NotNull(ScriptFonts.FamilyFor(text));
    }

    /// <summary>
    /// Cuneiform and hieroglyphs are the other way about. They are read from
    /// the left like the text around them, and what they need is a font that
    /// has them, so one sign is enough: the German translations of Egyptian
    /// texts have the brackets of the royal names in hieroglyphs.
    /// </summary>
    [AvaloniaFact]
    public void One_hieroglyph_in_a_translation_still_finds_its_font()
    {
        const string text = "Der König von Ober- und Unterägypten \U00013379Cheperkare\U0001337A, er lebe ewig";

        Assert.False(ScriptFonts.IsRightToLeft(text));
        Assert.NotNull(ScriptFonts.FamilyFor(text));
        Assert.NotNull(ScriptFonts.FamilyFor(new[] { Line("Stele"), Line(text) }));
    }
}
