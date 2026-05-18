using Microsoft.Data.Sqlite;
using TaskCli.Db;

namespace TaskCli.Tests.Helpers;

public sealed class DbHelper : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

    public Func<SqliteConnection> Factory => () =>
    {
        var conn = new SqliteConnection($"Data Source={_path}");
        conn.Open();
        DbInitializer.ApplySchema(conn);
        return conn;
    };

    public SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection($"Data Source={_path}");
        conn.Open();
        return conn;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_path))
            File.Delete(_path);
    }
}
