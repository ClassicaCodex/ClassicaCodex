using Android.Content;

namespace ClassicaCodex.Droid;

/// <summary>
/// Where the app keeps its files: one Documents folder in its own storage,
/// laid out as the iPad's is, so that what the Help says about the one is true
/// of the other. <see cref="LibraryFolderProvider"/> shows it in the Files app.
///
/// .NET's home folder here is the one that holds it, and its My Documents is
/// this folder, so the shared code finds it without being told.
/// </summary>
internal static class DeviceFolders
{
    public static string Documents(Context context) => Path.Combine(context.FilesDir!.AbsolutePath, "Documents");
}
