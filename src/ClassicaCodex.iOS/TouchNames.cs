using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ClassicaCodex.iOS;

/// <summary>
/// Gives a screen reader something to say. It is told what a button or a row
/// holds, as that describes itself, and one that holds an icon and some words
/// describes itself as "Avalonia.Controls.StackPanel". This says the words
/// instead, or the tip where there is only an icon.
/// </summary>
internal static class TouchNames
{
    public static void Install() => ContentControl.ContentProperty.Changed.AddClassHandler<ContentControl>((control, e) =>
    {
        if (control is not (Button or ListBoxItem or ComboBoxItem)) return;

        // A row is used again for another item as a list scrolls, and its name was the last one's.
        if (control.GetValue(GivenProperty) is { } given)
        {
            if (AutomationProperties.GetName(control) == given) control.ClearValue(AutomationProperties.NameProperty);
            control.ClearValue(GivenProperty);
        }

        if (!SaysNothing(e.NewValue)) return;

        // What it holds is not built yet.
        var content = e.NewValue;
        Dispatcher.UIThread.Post(() =>
        {
            if (ReferenceEquals(control.Content, content) || Equals(control.Content, content)) SetName(control);
        }, DispatcherPriority.Background);
    });

    private static readonly AttachedProperty<string?> GivenProperty =
        AvaloniaProperty.RegisterAttached<ContentControl, string?>("GivenName", typeof(TouchNames));

    private static void SetName(ContentControl control)
    {
        // A name the window chose itself is better than one made here.
        if (!string.IsNullOrEmpty(AutomationProperties.GetName(control))) return;

        // Its own content where that is a control, which has its words before the button is ever shown.
        var words = (control.Content as Visual ?? control).GetSelfAndVisualDescendants().OfType<TextBlock>()
            .Where(block => block.IsVisible)
            .Select(block => (string.IsNullOrEmpty(block.Text) ? block.Inlines?.Text : block.Text)?.Trim())
            .Where(text => !string.IsNullOrEmpty(text))
            .ToList();
        var name = words.Count > 0 ? string.Join(", ", words) : WithoutShortcut(ToolTip.GetTip(control) as string);
        if (string.IsNullOrEmpty(name)) return;

        control.SetValue(GivenProperty, name);
        AutomationProperties.SetName(control, name);
    }

    /// <summary>A tip ends with the keys for it, as "Zoom in (Ctrl++)", which a screen reader would spell out.</summary>
    internal static string? WithoutShortcut(string? tip) =>
        tip == null ? null : System.Text.RegularExpressions.Regex.Replace(tip, @"\s*\((Ctrl|Alt|Shift|[⌘⇧⌥⌃])[^)]*\)$", string.Empty);

    /// <summary>Whether something describes itself only by its type, or as a list of its fields.</summary>
    internal static bool SaysNothing(object? content)
    {
        if (content is null or string) return false;

        var type = content.GetType();
        var said = content.ToString();
        return string.IsNullOrEmpty(said)
            || said == type.ToString()
            || said.StartsWith(type.Name + " {", StringComparison.Ordinal)
            || type.FullName?.StartsWith("System.ValueTuple", StringComparison.Ordinal) == true;
    }
}
