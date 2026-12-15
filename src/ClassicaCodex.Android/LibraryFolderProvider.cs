using Android.App;
using Android.Content;
using Android.Database;
using Android.OS;
using Android.Provider;
using Android.Webkit;

namespace ClassicaCodex.Droid;

/// <summary>
/// Shows the app's Documents folder in Android's Files app, as a place called
/// Classica Codex, the way the Files app on an iPad shows it. An app's own
/// storage is otherwise closed to the reader, who could not reach an export or
/// take a copy of the library.
///
/// A document's id is its path below that folder, and nothing outside the
/// folder has one. Only the system's own file picker may ask: that is what the
/// permission on it says.
/// </summary>
[ContentProvider(
    new[] { Authority },
    Name = "com.skirnirstudios.classicacodex.LibraryFolderProvider",
    Exported = true,
    GrantUriPermissions = true,
    Permission = "android.permission.MANAGE_DOCUMENTS")]
[IntentFilter(new[] { "android.content.action.DOCUMENTS_PROVIDER" })]
public sealed class LibraryFolderProvider : DocumentsProvider
{
    internal const string Authority = "com.skirnirstudios.classicacodex.documents";
    internal const string RootId = "library";
    private const string Top = "/";

    private static readonly string[] RootColumns =
    {
        DocumentsContract.Root.ColumnRootId, DocumentsContract.Root.ColumnFlags, DocumentsContract.Root.ColumnIcon,
        DocumentsContract.Root.ColumnTitle, DocumentsContract.Root.ColumnDocumentId, DocumentsContract.Root.ColumnAvailableBytes
    };

    private static readonly string[] DocumentColumns =
    {
        DocumentsContract.Document.ColumnDocumentId, DocumentsContract.Document.ColumnMimeType,
        DocumentsContract.Document.ColumnDisplayName, DocumentsContract.Document.ColumnLastModified,
        DocumentsContract.Document.ColumnFlags, DocumentsContract.Document.ColumnSize
    };

    private string Folder => Path.GetFullPath(DeviceFolders.Documents(Context!));

    public override bool OnCreate() => true;

    /// <summary>The id of a file or folder of the app's, or null for anything else.</summary>
    internal static string? IdFor(Context context, string path)
    {
        var folder = Path.GetFullPath(DeviceFolders.Documents(context));
        var full = Path.GetFullPath(path);
        if (full == folder) return Top;
        return full.StartsWith(folder + "/", StringComparison.Ordinal) ? full[folder.Length..] : null;
    }

    /// <summary>The path an id stands for. An id with .. in it can name a file outside, and is refused.</summary>
    private string PathOf(string? id)
    {
        var path = Path.GetFullPath(Folder + (id == Top ? string.Empty : id));
        if (path != Folder && !path.StartsWith(Folder + "/", StringComparison.Ordinal))
            throw new Java.IO.FileNotFoundException(id);
        return path;
    }

    private string IdOf(string path) => path == Folder ? Top : path[Folder.Length..];

    public override ICursor QueryRoots(string[]? projection)
    {
        Directory.CreateDirectory(Folder);

        var roots = new MatrixCursor(projection ?? RootColumns);
        var row = roots.NewRow()!;
        row.Add(DocumentsContract.Root.ColumnRootId, RootId);
        row.Add(DocumentsContract.Root.ColumnDocumentId, Top);
        row.Add(DocumentsContract.Root.ColumnTitle, "Classica Codex");
        row.Add(DocumentsContract.Root.ColumnIcon, Context!.ApplicationInfo!.Icon);
        row.Add(DocumentsContract.Root.ColumnFlags,
            (int)(DocumentRootFlags.LocalOnly | DocumentRootFlags.SupportsCreate | DocumentRootFlags.SupportsIsChild));
        row.Add(DocumentsContract.Root.ColumnAvailableBytes, Context.FilesDir!.UsableSpace);
        return roots;
    }

    public override ICursor QueryDocument(string? documentId, string[]? projection)
    {
        var found = new MatrixCursor(projection ?? DocumentColumns);
        AddRow(found, PathOf(documentId));
        return found;
    }

    public override ICursor QueryChildDocuments(string? parentDocumentId, string[]? projection, string? sortOrder)
    {
        var found = new MatrixCursor(projection ?? DocumentColumns);
        foreach (var path in Directory.EnumerateFileSystemEntries(PathOf(parentDocumentId)))
        {
            if (!Path.GetFileName(path).StartsWith('.')) AddRow(found, path);
        }

        return found;
    }

    private void AddRow(MatrixCursor cursor, string path)
    {
        var isFolder = Directory.Exists(path);
        if (!isFolder && !File.Exists(path)) throw new Java.IO.FileNotFoundException(IdOf(path));

        var flags = isFolder ? DocumentContractFlags.DirSupportsCreate : DocumentContractFlags.SupportsWrite;
        if (path != Folder) flags |= DocumentContractFlags.SupportsDelete | DocumentContractFlags.SupportsRename;

        var row = cursor.NewRow()!;
        row.Add(DocumentsContract.Document.ColumnDocumentId, IdOf(path));
        row.Add(DocumentsContract.Document.ColumnMimeType, TypeOf(path, isFolder));
        row.Add(DocumentsContract.Document.ColumnDisplayName, path == Folder ? "Classica Codex" : Path.GetFileName(path));
        row.Add(DocumentsContract.Document.ColumnLastModified,
            new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero).ToUnixTimeMilliseconds());
        row.Add(DocumentsContract.Document.ColumnFlags, (int)flags);
        row.Add(DocumentsContract.Document.ColumnSize, isFolder ? null : new FileInfo(path).Length);
    }

    private static string TypeOf(string path, bool isFolder) =>
        isFolder
            ? DocumentsContract.Document.MimeTypeDir
            : MimeTypeMap.Singleton!.GetMimeTypeFromExtension(Path.GetExtension(path).TrimStart('.').ToLowerInvariant())
              ?? "application/octet-stream";

    public override string GetDocumentType(string? documentId)
    {
        var path = PathOf(documentId);
        return TypeOf(path, Directory.Exists(path));
    }

    public override bool IsChildDocument(string? parentDocumentId, string? documentId)
    {
        var parent = PathOf(parentDocumentId);
        return PathOf(documentId).StartsWith(parent + "/", StringComparison.Ordinal);
    }

    /// <summary>
    /// The folders from the top down to a document. The Files app asks when it
    /// is sent straight to one, as after an export, and opens at Downloads
    /// instead if it gets no answer.
    /// </summary>
    public override DocumentsContract.Path FindDocumentPath(string? parentDocumentId, string? childDocumentId)
    {
        var top = parentDocumentId == null ? Folder : PathOf(parentDocumentId);
        var ids = new List<string>();
        for (var path = PathOf(childDocumentId); ; path = Path.GetDirectoryName(path)!)
        {
            ids.Insert(0, IdOf(path));
            if (path == top) break;
            if (path == Folder) throw new Java.IO.FileNotFoundException(childDocumentId);
        }

        return new DocumentsContract.Path(parentDocumentId == null ? RootId : null, ids);
    }

    public override ParcelFileDescriptor OpenDocument(string? documentId, string? mode, CancellationSignal? signal) =>
        ParcelFileDescriptor.Open(new Java.IO.File(PathOf(documentId)), ParcelFileDescriptor.ParseMode(mode))!;

    public override string CreateDocument(string? parentDocumentId, string? mimeType, string? displayName)
    {
        var folder = PathOf(parentDocumentId);
        var name = Path.GetFileName(displayName ?? "Untitled");
        var path = Path.Combine(folder, name);
        for (var n = 2; File.Exists(path) || Directory.Exists(path); n++)
            path = Path.Combine(folder, $"{Path.GetFileNameWithoutExtension(name)} {n}{Path.GetExtension(name)}");

        if (mimeType == DocumentsContract.Document.MimeTypeDir) Directory.CreateDirectory(path);
        else File.Create(path).Dispose();
        return IdOf(path);
    }

    public override string RenameDocument(string? documentId, string? displayName)
    {
        var path = PathOf(documentId);
        var target = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileName(displayName!));
        Directory.Move(path, target);
        return IdOf(target);
    }

    public override void DeleteDocument(string? documentId)
    {
        var path = PathOf(documentId);
        if (path == Folder) throw new Java.IO.FileNotFoundException(documentId);

        if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        else File.Delete(path);
    }
}
