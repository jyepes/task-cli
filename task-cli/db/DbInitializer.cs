using Microsoft.Data.Sqlite;

namespace TaskCli.Db;

public static class DbInitializer
{
    public static string DefaultDbPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".task-cli",
            "tasks.db");

    public static SqliteConnection CreateAndInitialize(string? dbPath = null)
    {
        dbPath ??= DefaultDbPath;
        var dir = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();
        ApplySchema(conn);
        return conn;
    }

    public static void ApplySchema(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS tasks (
                id          INTEGER PRIMARY KEY AUTOINCREMENT,
                title       TEXT    NOT NULL CHECK(title != ''),
                status      TEXT    NOT NULL DEFAULT 'pending'
                            CHECK(status IN ('pending', 'in-progress', 'done')),
                priority    TEXT    NOT NULL DEFAULT 'medium'
                            CHECK(priority IN ('low', 'medium', 'high')),
                created_at  TEXT    NOT NULL,
                updated_at  TEXT    NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }
}
