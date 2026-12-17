using Avalonia.Controls;

namespace ClassicaCodex.Mac.Common;

/// <summary>
/// The way to report something an AI wrote, for a device that offers one.
/// Google Play asks for it of an app that can write with AI. The desktop
/// builds set nothing here, and show nothing for it.
/// </summary>
internal static class AiReporting
{
    /// <summary>Given the window it was read in, where in the app it was, and the words themselves.</summary>
    public static Action<Window, string, string>? Report { get; set; }
}
