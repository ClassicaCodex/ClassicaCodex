using Avalonia.Headless.XUnit;
using ClassicaCodex.Core.Models;
using ClassicaCodex.Mac.Platform;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// Which passages are given a font of their own and drawn from the right.
///
/// The mark these are about is U+FEFF, the byte-order mark: it shows nothing,
/// it begins many files, and some Greek editions carry one inside their text.
/// It is also the last codepoint of the block the Arabic presentation forms
/// are in, and while the Arabic range ran to the end of the block, one of them
/// had a whole Greek edition drawn from the right in an Arabic font.
/// </summary>
public class ScriptFontTests
{
    /// <summary>Written as a number: in the source it could not be seen.</summary>
    private const string Mark = "﻿";

    /// <summary>How Aelian's Varia Historia begins.</summary>
    private const string Greek = "δεινοὶ κατὰ κοιλίαν εἰσὶν οἱ πολύποδες";

    private static TextNode Line(string text) => new() { Text = text };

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
}
