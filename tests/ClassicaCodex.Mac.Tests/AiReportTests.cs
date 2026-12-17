using ClassicaCodex.iOS;
using Xunit;

namespace ClassicaCodex.Mac.Tests;

/// <summary>What a report of something an AI wrote says, as Android sends it.</summary>
public class AiReportTests
{
    [Theory]
    [InlineData("  Sing, goddess, the anger of Achilles.\n", "Sing, goddess, the anger of Achilles.")]
    [InlineData("[He] sang of {sic} the [\"anger\"] of Achilles.", "[He] sang of {sic} the [\"anger\"] of Achilles.")]
    [InlineData("[1]", "[1]")]
    [InlineData("", "")]
    public void A_translation_is_reported_as_it_was_written(string answer, string reported) =>
        Assert.Equal(reported, AiReportText.Readable(answer));

    [Theory]
    [InlineData("{0}")]
    [InlineData("```json\n{0}\n```")]
    public void An_answer_sent_as_data_is_reported_as_its_words(string shape)
    {
        var answer = shape.Replace("{0}",
            "{\"suggestions\":[{\"angle\":\"Grief\",\"score\":3,\"question\":\"Why does he weep?\"},{\"angle\":\" \",\"question\":\"Who hears him?\"}]}");

        Assert.Equal("Grief\n\nWhy does he weep?\n\nWho hears him?", AiReportText.Readable(answer));
    }

    [Fact]
    public void A_report_says_what_is_wrong_where_and_in_what_words()
    {
        var message = AiReportText.Message("Offensive or hateful", "  The last line.  ", "Translate", "Words.").ReplaceLineEndings("\n");

        Assert.Equal("Reason: Offensive or hateful\nWhere: Translate\n\nThe last line.\n\nWhat the AI wrote:\n\nWords.\n", message);
    }

    [Fact]
    public void A_very_long_answer_is_cut()
    {
        var message = AiReportText.Message("Sexual", null, "Translate", new string('a', 20000));

        Assert.True(message.Length < 8200);
        Assert.Contains("a…", message);
    }
}
