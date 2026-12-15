using Android.Content;
using Android.Provider;
using ClassicaCodex.Mac;

namespace ClassicaCodex.Droid;

/// <summary>
/// What <c>open</c> does on a Mac. A web page goes to the browser. A file or
/// folder is shown by the Files app, which sees this app's folder through
/// <see cref="LibraryFolderProvider"/>.
/// </summary>
internal static class DeviceShell
{
    public static bool Open(string pathOrUrl)
    {
        try
        {
            var intent = Path.IsPathRooted(pathOrUrl) ? InFiles(pathOrUrl) : new Intent(Intent.ActionView, Android.Net.Uri.Parse(pathOrUrl));

            // From our own screen, so that Back returns here. Started apart,
            // the Files app would come forward at whatever it last showed.
            if (MainActivity.Current is { } screen)
            {
                screen.StartActivity(intent);
                return true;
            }

            intent.AddFlags(ActivityFlags.NewTask);
            Android.App.Application.Context.StartActivity(intent);
            return true;
        }
        catch (Exception ex) when (ex is ActivityNotFoundException or Java.Lang.SecurityException)
        {
            CrashLog.Write(ex, $"opening {pathOrUrl}");
            return false;
        }
    }

    /// <summary>The folder itself where the Files app will take one, or the top of this app's.</summary>
    private static Intent InFiles(string path)
    {
        var context = Android.App.Application.Context;
        var id = LibraryFolderProvider.IdFor(context, path);

        var intent = new Intent(Intent.ActionView);
        intent.SetDataAndType(
            id == null
                ? DocumentsContract.BuildRootUri(LibraryFolderProvider.Authority, LibraryFolderProvider.RootId)
                : DocumentsContract.BuildDocumentUri(LibraryFolderProvider.Authority, id),
            id == null ? DocumentsContract.Root.MimeTypeItem : DocumentsContract.Document.MimeTypeDir);
        intent.AddFlags(ActivityFlags.GrantReadUriPermission | ActivityFlags.GrantWriteUriPermission);
        return intent;
    }
}
