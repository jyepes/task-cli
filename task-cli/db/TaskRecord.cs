namespace TaskCli.Db;

public sealed record TaskRecord(
    long Id,
    string Title,
    string Status,
    string Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
