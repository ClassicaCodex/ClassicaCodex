using System.Data;
using Microsoft.Data.Sqlite;

namespace ClassicaCodex.Data;

/// <summary>
/// Holds the active database file path for the app session. The UI sets
/// this once (Settings dialog) before anything touches the database.
///
/// SQLite means "the database" is just a file on disk - no server, no
/// instance name, no authentication to configure. That's the whole point of
/// this migration: a person installing this app picks a folder (or accepts
/// the default) instead of standing up SQL Server first.
/// </summary>
public static class DbConnectionFactory
{
    private static string? _databasePath;

    public static bool IsConfigured => !string.IsNullOrWhiteSpace(_databasePath);

    public static string? DatabasePath => _databasePath;

    /// <param name="databasePath">Full path to the SQLite file to open from now on.</param>
    /// <param name="remember">
    /// Whether to write this path to the preference file, so the next launch
    /// reopens it. True for anything the user chose. False for a database
    /// opened programmatically and thrown away - a test's temp file, say -
    /// where persisting it would leave the app pointing at somewhere that no
    /// longer exists the next time it started.
    /// </param>
    public static void Configure(string databasePath, bool remember = true)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
            throw new ArgumentException("Database path cannot be empty.", nameof(databasePath));

        var directory = Path.GetDirectoryName(Path.GetFullPath(databasePath));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        _databasePath = databasePath;
        if (remember) SavePathPreference(databasePath);
    }

    /// <summary>
    /// Points at no database, as on a first run, for a library that was
    /// configured and then could not be opened. The remembered path is left
    /// as it is: the file is still the reader's library, and the next launch
    /// should try it again.
    /// </summary>
    public static void Forget() => _databasePath = null;

    /// <summary>Where a database lands if the user never picks anywhere else.</summary>
    public static string DefaultDatabasePath => Path.Combine(PreferencesFolder.Root, "classicacodex.db");

    /// <summary>The last database path used, or the default if none was ever saved.</summary>
    public static string PreferredDatabasePath
    {
        get
        {
            try
            {
                if (File.Exists(PathPreferenceFile))
                {
                    var saved = File.ReadAllText(PathPreferenceFile).Trim();
                    if (saved.Length > 0) return saved;
                }
            }
            catch
            {
                // Unreadable preference - fall through to the default.
            }

            return DefaultDatabasePath;
        }
    }

    /// <summary>
    /// Configures from the remembered path, but only if that database
    /// actually exists on disk. Returns false when there's nothing to open,
    /// which is the signal to ask the user where it should live - so the
    /// prompt only appears on a genuinely first run (or after the file has
    /// been moved or deleted), rather than every single launch.
    /// </summary>
    public static bool TryConfigureFromPreferred()
    {
        var path = PreferredDatabasePath;

        try
        {
            if (!File.Exists(path)) return false;
            Configure(path);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string PathPreferenceFile => Path.Combine(PreferencesFolder.Root, "database-path.txt");

    private static void SavePathPreference(string databasePath)
    {
        try
        {
            var directory = Path.GetDirectoryName(PathPreferenceFile);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(PathPreferenceFile, databasePath);
        }
        catch
        {
            // Losing the preference just means the location prompt appears
            // again next launch - not worth failing a connection over.
        }
    }

    public static SqliteConnection CreateConnection()
    {
        if (!IsConfigured)
            throw new InvalidOperationException(
                "No database file has been configured. Set it from the Settings dialog first.");

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = _databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,

            // WAL lets reads and the one writer proceed without blocking
            // each other - the right mode for a single-user desktop app
            // where background searches shouldn't stall on an ingest.
            Cache = SqliteCacheMode.Default
        };

        var conn = new SqliteConnection(builder.ConnectionString);
        conn.StateChange += (_, change) =>
        {
            if (change.CurrentState == ConnectionState.Closed) QuietTimer.Change(Quiet, Timeout.InfiniteTimeSpan);
        };
        return conn;
    }

    /// <summary>How long after the last use of the library its file is closed.</summary>
    internal static TimeSpan Quiet { get; set; } = TimeSpan.FromSeconds(1);

    private static readonly Timer QuietTimer = new(_ => CloseFile());

    /// <summary>
    /// Closes the library's file, so that it is whole. In WAL mode the newest
    /// changes are in a second file, classicacodex.db-wal, and SQLite only
    /// folds them in and deletes that file when the last connection closes. A
    /// closed connection is not closed at all: it waits in a pool, for
    /// minutes. The Help tells readers to copy the one file as their backup,
    /// and until this was here a copy had none of what they had just written.
    /// A backup put over it could be damaged by the second file, too.
    ///
    /// It happens by itself once the library has been quiet for a second,
    /// which is before anyone can reach a file manager, and works with the app
    /// still on screen beside one. A connection in use is left alone and
    /// closes when it is done.
    /// </summary>
    public static void CloseFile() => SqliteConnection.ClearAllPools();

    /// <summary>
    /// Forces SQLite to fold the WAL file back into the main database file.
    /// SQLite checkpoints automatically under normal conditions, but a
    /// session with many large sequential writes (repeated full-corpus
    /// reingests, bulk tag operations) can grow the WAL file substantially
    /// in between; calling this explicitly before a big operation avoids
    /// starting it against an already-bloated WAL.
    /// </summary>
    public static async Task CheckpointAsync(CancellationToken cancellationToken = default)
    {
        await using var conn = await OpenConnectionAsync(cancellationToken);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
        cmd.CommandTimeout = 300;
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Opens a connection and hands it back ready to use. Caller owns disposal.
    ///
    /// Five PRAGMAs are set on every connection because SQLite defaults them
    /// off/unset per-connection rather than persisting them with the file:
    ///
    ///  - foreign_keys (off by default - without this, every FK constraint in
    ///    the schema is silently decorative).
    ///  - journal_mode=WAL (better concurrent read/write behavior; cheap to
    ///    re-assert even though it only truly needs setting once per
    ///    database file).
    ///  - synchronous=NORMAL - SQLite's own documentation recommends this
    ///    pairing specifically: WAL mode already gives NORMAL the same
    ///    durability guarantee FULL gives in the default rollback-journal
    ///    mode, so this isn't a safety tradeoff, just skipping an fsync on
    ///    every transaction commit instead of only at WAL checkpoints. Bulk
    ///    write operations (WordIndexService's rebuild, any future full
    ///    corpus reingest) are the ones that feel this the most.
    ///  - temp_store=MEMORY - keeps SQLite's temporary b-trees (built for any
    ///    large ORDER BY, GROUP BY, or CREATE INDEX) in memory instead of
    ///    spilling to disk temp files. WordIndexRepository.CreateIndexAsync's
    ///    sort over the whole rebuilt index is exactly this case.
    ///  - cache_size=-64000 - SQLite's own default page cache is a
    ///    conservative 2MB, sized for a much smaller database than this one
    ///    has grown into across the Renaissance and First1KGreek additions.
    ///    64MB is a modest, safe step up for a single-user desktop app, not
    ///    a tuned-to-the-byte number - keeps more of an actively-read work's
    ///    pages resident instead of round-tripping to disk on every query.
    /// </summary>
    public static async Task<SqliteConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var conn = CreateConnection();

        try
        {
            await conn.OpenAsync(cancellationToken);

            await using (var pragmaCmd = conn.CreateCommand())
            {
                pragmaCmd.CommandText =
                    "PRAGMA foreign_keys = ON; " +
                    "PRAGMA journal_mode = WAL; " +
                    "PRAGMA synchronous = NORMAL; " +
                    "PRAGMA temp_store = MEMORY; " +
                    "PRAGMA cache_size = -64000;";
                await pragmaCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            return conn;
        }
        catch
        {
            // A file that is not a database opens, and fails at the first
            // statement. Left undisposed, the connection held the file open
            // until the garbage collector got to it, so the reader could not
            // move, replace or delete their damaged library while the app was
            // running. Cleared from the pool as well, since a disposed
            // connection otherwise waits there with the file still open.
            SqliteConnection.ClearPool(conn);
            await conn.DisposeAsync();
            throw;
        }
    }
}
