using Microsoft.Data.Sqlite;

namespace TaskCli.Db;

public class TaskRepository
{
    private readonly SqliteConnection _conn;

    public TaskRepository(SqliteConnection conn) => _conn = conn;

    public long Add(string title, string priority)
    {
        var now = UtcNow();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO tasks (title, status, priority, created_at, updated_at)
            VALUES (@title, 'pending', @priority, @now, @now);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("@title", title);
        cmd.Parameters.AddWithValue("@priority", priority);
        cmd.Parameters.AddWithValue("@now", now);
        return (long)cmd.ExecuteScalar()!;
    }

    public TaskRecord? GetById(long id)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText =
            "SELECT id, title, status, priority, created_at, updated_at FROM tasks WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapRow(reader) : null;
    }

    public IEnumerable<TaskRecord> List(string? status = null, string? priority = null)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = """
            SELECT id, title, status, priority, created_at, updated_at FROM tasks
            WHERE (@status IS NULL OR status = @status)
              AND (@priority IS NULL OR priority = @priority)
            ORDER BY
              CASE priority WHEN 'high' THEN 1 WHEN 'medium' THEN 2 WHEN 'low' THEN 3 END ASC,
              created_at ASC
            """;
        cmd.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@priority", (object?)priority ?? DBNull.Value);
        using var reader = cmd.ExecuteReader();
        var results = new List<TaskRecord>();
        while (reader.Read())
            results.Add(MapRow(reader));
        return results;
    }

    public bool UpdateTitlePriority(long id, string? title, string? priority)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = """
            UPDATE tasks
            SET title    = COALESCE(@title, title),
                priority = COALESCE(@priority, priority),
                updated_at = @now
            WHERE id = @id
            """;
        cmd.Parameters.AddWithValue("@title", (object?)title ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@priority", (object?)priority ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@now", UtcNow());
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdateStatus(long id, string status)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText =
            "UPDATE tasks SET status = @status, updated_at = @now WHERE id = @id";
        cmd.Parameters.AddWithValue("@status", status);
        cmd.Parameters.AddWithValue("@now", UtcNow());
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(long id)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "DELETE FROM tasks WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    private static string UtcNow() =>
        DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

    private static TaskRecord MapRow(SqliteDataReader r) => new(
        r.GetInt64(0),
        r.GetString(1),
        r.GetString(2),
        r.GetString(3),
        DateTime.Parse(r.GetString(4)),
        DateTime.Parse(r.GetString(5))
    );
}
