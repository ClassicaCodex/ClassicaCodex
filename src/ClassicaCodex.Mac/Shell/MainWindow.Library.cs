using ClassicaCodex.Data;
using ClassicaCodex.Mac.Common;
using ClassicaCodex.Mac.Features.Setup;
using ClassicaCodex.Mac.Platform;

namespace ClassicaCodex.Mac.Shell;

/// <summary>
/// Choosing the library file: opening one already built - on this Mac, or
/// copied from the PC - or starting an empty one and running setup into it.
/// </summary>
public partial class MainWindow
{
    /// <summary>Asks for a library file and switches to it.</summary>
    public async Task OpenLibraryAsync()
    {
        var path = await Files.OpenAsync(this, "Open a Classica Codex Library", Files.Library);
        if (path == null) return;

        await SwitchLibraryAsync(path, isNew: false);
    }

    /// <summary>Asks where a new, empty library should go, creates it, and offers setup.</summary>
    public async Task CreateLibraryAsync()
    {
        // No panel on an iPad. There is only the one place it would work, and
        // iOS's panel makes the file it is naming, which the check below then
        // takes for a library already there.
        var path = MacDataFolder.OnDevice
            ? MacDataFolder.DeviceLibrary
            : await Files.SaveLibraryAsync(this, "Create a New Library", "classicacodex.db", startIn: null, showOverwritePrompt: true);
        if (path == null) return;

        // The iPad's one library is there but didn't open at launch. Its own
        // message for that said to choose Open Library, which an iPad doesn't
        // have, so it gets another try and, failing that, a way past it.
        if (MacDataFolder.OnDevice && File.Exists(path))
        {
            await LaunchLibrary.OpenDeviceAsync(path);
            if (LaunchLibrary.Failed is { } failed)
            {
                LaunchLibrary.Clear();
                await RecoverDeviceLibraryAsync(failed.Path, failed.Error);
            }
            else
            {
                await ShowOpenedLibraryAsync();
            }

            return;
        }

        if (File.Exists(path))
        {
            await Alert.Warn(this, "That file already exists",
                "Choose Open Library to use a library that is already there - a new one is never written over an existing file.");
            return;
        }

        if (await SwitchLibraryAsync(path, isNew: true)) SetupFeature.Open(this);
    }

    /// <summary>
    /// Points the app at a library file, brings its schema up to date - the
    /// same migrations the Windows app runs, so a library copied from the PC
    /// opens here as it is - and reloads everything that shows it.
    /// </summary>
    public async Task<bool> SwitchLibraryAsync(string path, bool isNew)
    {
        var previous = DbConnectionFactory.DatabasePath;

        try
        {
            DbConnectionFactory.Configure(path);
            await SchemaInitializer.EnsureSchemaAsync();
        }
        catch (Exception ex)
        {
            if (previous != null) DbConnectionFactory.Configure(previous);
            await Alert.Error(this, isNew ? "Couldn't create the library" : "Couldn't open the library",
                $"{ex.Message}\n\nThe file was {path}.");
            return false;
        }

        await ShowOpenedLibraryAsync();
        return true;
    }

    /// <summary>Everything that shows the library, reloaded from the one now open.</summary>
    private async Task ShowOpenedLibraryAsync()
    {
        _openWork = null;
        _history.Clear();
        _historyIndex = -1;
        RefreshHistoryButtons();
        UpdateRunningHead();

        await Sidebar.LoadAsync();
        await _welcome.RefreshAsync();
        ShowContent(_welcome);
    }

    /// <summary>
    /// When the iPad's library won't open: try again, or set it aside and
    /// start a new one. Nothing is deleted. The old file keeps its bookmarks
    /// and notes, and stays where the Files app can reach it, to be shared or
    /// tried again later. True if that library opened after all.
    /// </summary>
    internal async Task<bool> RecoverDeviceLibraryAsync(string path, Exception error)
    {
        while (true)
        {
            var choice = await Alert.Show(this, "Couldn't open your library",
                SystemWords.ForThisDevice($"Your library couldn't be opened:\n\n{error.Message}\n\n"
                + "If this iPad is short of space, free some and choose Try Again.\n\n"
                + "Otherwise Classica Codex can set this library aside and start a new one. The old one isn't "
                + "deleted: it stays in the Files app, under On My iPad > Classica Codex. Its bookmarks and notes "
                + "stay in it, and won't be in the new library."),
                AlertKind.Warning, "Not Now", "Set It Aside", "Try Again");

            if (choice == 2)
            {
                await LaunchLibrary.OpenDeviceAsync(path);
                if (LaunchLibrary.Failed is not { } failed)
                {
                    await ShowOpenedLibraryAsync();
                    return true;
                }

                LaunchLibrary.Clear();
                error = failed.Error;
                continue;
            }

            if (choice != 1) return false;

            try
            {
                SetAside(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                await Alert.Error(this, "Couldn't set the library aside", ex.Message);
                return false;
            }

            // False even once it is made: a new library has no place to
            // reopen, and the place remembered is in the old one.
            await CreateLibraryAsync();
            return false;
        }
    }

    /// <summary>
    /// Renames the library, and the two files SQLite keeps beside it, to a
    /// dated name in the same folder, and returns the new name. The WAL file can hold changes not yet
    /// in the main file, so the three move together or the library loses them.
    /// </summary>
    internal static string SetAside(string path)
    {
        var folder = Path.GetDirectoryName(path)!;
        var stem = $"{Path.GetFileNameWithoutExtension(path)} (couldn't open {DateTime.Now:yyyy-MM-dd HH.mm})";
        var target = Path.Combine(folder, stem + Path.GetExtension(path));
        for (var n = 2; File.Exists(target); n++)
            target = Path.Combine(folder, $"{stem} {n}{Path.GetExtension(path)}");

        foreach (var sidecar in new[] { "-wal", "-shm" })
        {
            if (File.Exists(path + sidecar)) File.Move(path + sidecar, target + sidecar);
        }

        File.Move(path, target);
        return target;
    }
}
