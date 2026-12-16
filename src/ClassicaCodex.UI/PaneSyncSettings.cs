using ClassicaCodex.Data;

namespace ClassicaCodex.UI;

/// <summary>
/// Whether the two reader panes scroll and select together.
///
/// A switch, because a reader may want the two at different places. It was
/// first needed for another reason, which still holds in the classic app:
/// that one matches the panes by line index, which is right for verse, where
/// line 40 really does sit opposite line 40, and wrong for prose, where one
/// Greek sentence can become three English ones and the two sides drift
/// steadily apart. The Avalonia app matches them by citation instead: see
/// ReaderPageMatch there.
///
/// Stored as a plain file under %LocalAppData%, the same approach
/// ReadingPosition and SpeechSettings use, and read the same way: absent
/// means on, because a preference file that has never been written should
/// mean the default rather than "off".
/// </summary>
public static class PaneSyncSettings
{
    private static string EnabledFile => Path.Combine(PreferencesFolder.Root, "sync-reader-panes.txt");

    public static bool Enabled
    {
        get
        {
            try
            {
                return !File.Exists(EnabledFile)
                       || !File.ReadAllText(EnabledFile).Trim().Equals("off", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return true;
            }
        }
        set
        {
            try
            {
                var directory = Path.GetDirectoryName(EnabledFile);
                if (directory != null) Directory.CreateDirectory(directory);

                File.WriteAllText(EnabledFile, value ? "on" : "off");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Failing to persist is not worth interrupting reading over -
                // the setting still applies for this session.
            }
        }
    }
}
