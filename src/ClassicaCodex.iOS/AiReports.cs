using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ClassicaCodex.Core;
using ClassicaCodex.Mac.Common;

namespace ClassicaCodex.iOS;

/// <summary>
/// Lets the reader report what an AI wrote. A page that has had an answer from
/// Gemini gets a Report button, put there by <see cref="PageHost"/>, so that a tool
/// added later has one without being told to.
///
/// The app has no server, and its privacy policy says nothing reaches the
/// studio. So a report is an email, opened for the reader to send or not.
/// </summary>
public static class AiReports
{
    /// <summary>The address on the app's support and privacy pages.</summary>
    internal const string Address = "admin@skirnirstudios.com";

    private static readonly string[] Reasons =
    {
        "Offensive or hateful",
        "Sexual",
        "Violent or dangerous",
        "False or misleading",
        "Something else"
    };

    /// <summary>Opens an email to an address, with a subject and text. False when there is nothing to open it in.</summary>
    private static Func<string, string, string, bool>? _write;

    public static void Install(Func<string, string, string, bool> write)
    {
        _write = write;
        AiReporting.Report = (window, where, answer) => _ = AskAsync(window, where, answer);

        // The page is the one that was up when the question was asked, because
        // the reader may be somewhere else by the time the answer comes.
        GeminiTranslationService.Asking = () =>
        {
            var page = PageHost.Current.Top;
            return answer => Dispatcher.UIThread.Post(() => page?.TakeAiAnswer(answer));
        };
    }

    /// <summary>The button for a page's bar, or for the foot of a card. It shows once there is something to report.</summary>
    internal static Button ButtonFor(PageWindow page)
    {
        var button = new Button
        {
            Content = "Report",
            MinHeight = 44,
            MinWidth = 80,
            Padding = new Thickness(12, 0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent,
            IsVisible = page.AiAnswer != null
        };
        Avalonia.Automation.AutomationProperties.SetName(button, "Report AI text");
        page.AiAnswered += (_, _) => button.IsVisible = true;
        button.Click += (_, _) => AiReporting.Report?.Invoke(page, page.Title ?? string.Empty, page.AiAnswer!);
        return button;
    }

    internal static async Task AskAsync(PageWindow owner, string where, string answer)
    {
        var sheet = new PageWindow { Title = "Report", Width = 520, SizeToContent = SizeToContent.Height };
        var words = AiReportText.Readable(answer);

        var reason = new ComboBox { ItemsSource = Reasons, SelectedIndex = 0, HorizontalAlignment = HorizontalAlignment.Stretch };
        var written = new Border
        {
            Classes = { "panel" },
            Padding = new Thickness(12, 8),
            Child = new ScrollViewer
            {
                MaxHeight = 150,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = new SelectableTextBlock { Text = words, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 12, 0) }
            }
        };
        var note = new TextBox
        {
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            MinHeight = 72,
            MaxHeight = 140,
            PlaceholderText = "Optional"
        };

        var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
        cancel.Click += (_, _) => sheet.Close();
        var send = new Button { Content = "Write Email", Classes = { "accent" }, MinWidth = 120, HorizontalContentAlignment = HorizontalAlignment.Center };
        send.Click += async (_, _) =>
        {
            var message = AiReportText.Message(Reasons[Math.Max(0, reason.SelectedIndex)], note.Text, where, words);
            if (_write?.Invoke(Address, "Classica Codex: report of AI text", message) == true)
            {
                sheet.Close();
                return;
            }

            await ClipboardText.SetAsync(sheet, message);
            await Alert.Info(sheet, "No email app",
                $"There is no email app to open on this device. Your report has been copied, so you can send it to {Address} another way.");
        };

        var layout = new StackPanel { Margin = new Thickness(22, 20, 22, 18), Spacing = 8 };
        layout.Children.Add(new TextBlock { Text = "Report AI text", Classes = { "h2" }, TextWrapping = TextWrapping.Wrap });
        layout.Children.Add(new TextBlock
        {
            Text = "This opens an email to Skirnir Studios, who make Classica Codex, with what is below in it. Nothing is sent until you send the email.",
            Classes = { "muted" },
            TextWrapping = TextWrapping.Wrap
        });
        layout.Children.Add(Label("What is wrong with it?"));
        layout.Children.Add(reason);
        layout.Children.Add(Label("What the AI wrote"));
        layout.Children.Add(written);
        layout.Children.Add(Label("Anything to add?"));
        layout.Children.Add(note);
        layout.Children.Add(new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 10, 0, 0),
            Children = { cancel, send }
        });
        sheet.Content = layout;

        await sheet.ShowDialog(owner);
    }

    private static TextBlock Label(string text) => new() { Text = text, Margin = new Thickness(0, 8, 0, 0) };
}
