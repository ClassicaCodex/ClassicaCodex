using System.Text;
using System.Text.Json;

namespace ClassicaCodex.iOS;

/// <summary>What goes into a report of something an AI wrote: see AiReports.</summary>
internal static class AiReportText
{
    /// <summary>More than any answer read on one page, and little enough for every mail app.</summary>
    private const int LongestAnswer = 8000;

    internal static string Message(string reason, string? note, string where, string words)
    {
        var message = new StringBuilder();
        message.Append("Reason: ").AppendLine(reason);
        message.Append("Where: ").AppendLine(where);
        if (!string.IsNullOrWhiteSpace(note)) message.AppendLine().AppendLine(note.Trim());
        message.AppendLine().AppendLine("What the AI wrote:").AppendLine();
        message.AppendLine(words.Length > LongestAnswer ? words[..LongestAnswer] + "…" : words);
        return message.ToString();
    }

    /// <summary>
    /// The words in an answer. Most tools ask for theirs as data, to lay out
    /// themselves, and what arrives is full of brackets and field names.
    /// </summary>
    internal static string Readable(string answer)
    {
        // Data comes alone, or between the marks Gemini puts round code. A
        // translation with a bracket somewhere in it is not data.
        var data = answer.Trim();
        if (data.StartsWith("```", StringComparison.Ordinal))
            data = data[(data.IndexOf('\n') + 1)..].TrimEnd('`', '\n', '\r', ' ');
        if (data.Length == 0 || data[0] is not ('{' or '[')) return answer.Trim();

        try
        {
            using var document = JsonDocument.Parse(data);
            var lines = new List<string>();
            Gather(document.RootElement, lines);
            return lines.Count > 0 ? string.Join("\n\n", lines) : answer.Trim();
        }
        catch (JsonException)
        {
            return answer.Trim();
        }
    }

    private static void Gather(JsonElement element, List<string> lines)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject()) Gather(property.Value, lines);
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray()) Gather(item, lines);
                break;
            case JsonValueKind.String when !string.IsNullOrWhiteSpace(element.GetString()):
                lines.Add(element.GetString()!.Trim());
                break;
        }
    }
}
