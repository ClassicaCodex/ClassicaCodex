using ClassicaCodex.Data;
using Microsoft.Data.Sqlite;
using Xunit;

namespace ClassicaCodex.Data.Tests;

/// <summary>
/// The Help tells readers to copy classicacodex.db as their backup. A copy
/// made while the app is open has to hold everything, not only what SQLite
/// had got round to folding in from the -wal file beside it.
/// </summary>
[Collection("Database")]
public sealed class LibraryFileCopyTests : IDisposable
{
    private readonly TimeSpan _quiet = DbConnectionFactory.Quiet;

    public void Dispose() => DbConnectionFactory.Quiet = _quiet;

    [Fact]
    public async Task A_copy_of_the_one_file_has_what_was_just_written()
    {
        using var db = await TempDatabase.CreateAsync();
        await RunAsync("CREATE TABLE Note (Text TEXT)");
        for (var i = 0; i < 20; i++) await RunAsync("INSERT INTO Note VALUES ('kept')");

        await FoldedInAsync(db.Path);

        var copy = db.Path + ".copy";
        File.Copy(db.Path, copy);
        Assert.Equal(20, CountIn(copy));
    }

    [Fact]
    public async Task Leaving_the_app_does_not_wait_for_the_library_to_go_quiet()
    {
        DbConnectionFactory.Quiet = TimeSpan.FromMinutes(5);
        using var db = await TempDatabase.CreateAsync();
        await RunAsync("CREATE TABLE Note (Text TEXT)");
        await RunAsync("INSERT INTO Note VALUES ('kept')");
        Assert.True(File.Exists(db.Path + "-wal"));

        DbConnectionFactory.CloseFile();

        Assert.False(File.Exists(db.Path + "-wal"));
    }

    [Fact]
    public async Task A_connection_in_use_is_not_closed_under_the_reader()
    {
        using var db = await TempDatabase.CreateAsync();
        await using (var conn = await DbConnectionFactory.OpenConnectionAsync())
        {
            await using var write = conn.CreateCommand();
            write.CommandText = "BEGIN; CREATE TABLE Note (Text TEXT); INSERT INTO Note VALUES ('kept');";
            await write.ExecuteNonQueryAsync();

            DbConnectionFactory.CloseFile();

            write.CommandText = "INSERT INTO Note VALUES ('kept'); COMMIT;";
            await write.ExecuteNonQueryAsync();
        }

        await FoldedInAsync(db.Path);
        Assert.Equal(2, CountIn(db.Path));
    }

    /// <summary>Setup writes while the reader reads, and the file is being closed between any two of them.</summary>
    [Fact]
    public async Task Closing_the_file_never_gets_in_the_way_of_the_next_use_of_it()
    {
        DbConnectionFactory.Quiet = TimeSpan.FromMilliseconds(1);
        using var db = await TempDatabase.CreateAsync();
        await RunAsync("CREATE TABLE Note (Text TEXT)");

        await Task.WhenAll(Enumerable.Range(0, 4).Select(worker => Task.Run(async () =>
        {
            for (var i = 0; i < 100; i++)
            {
                await RunAsync(worker == 0 ? "SELECT COUNT(*) FROM Note" : "INSERT INTO Note VALUES ('kept')");
                if (i % 5 == worker) await Task.Delay(3);
            }
        })));

        await FoldedInAsync(db.Path);
        Assert.Equal(300, CountIn(db.Path));
    }

    private static async Task RunAsync(string sql)
    {
        await using var conn = await DbConnectionFactory.OpenConnectionAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task FoldedInAsync(string path)
    {
        var deadline = DateTime.UtcNow.AddSeconds(20);
        while (File.Exists(path + "-wal"))
        {
            Assert.True(DateTime.UtcNow < deadline, "The library was never closed, so its newest changes are still in the -wal file.");
            await Task.Delay(20);
        }
    }

    private static long CountIn(string path)
    {
        using var conn = new SqliteConnection($"Data Source={path};Pooling=False");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Note";
        return (long)cmd.ExecuteScalar()!;
    }
}
