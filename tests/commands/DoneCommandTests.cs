using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Db;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class DoneCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root() => new RootCommand { new DoneCommand(_db.Factory) };

    private long SeedOne(string status = "pending")
    {
        using var conn = _db.OpenConnection();
        DbInitializer.ApplySchema(conn);
        var repo = new TaskRepository(conn);
        var id = repo.Add("Test task", "medium");
        if (status != "pending") repo.UpdateStatus(id, status);
        return id;
    }

    private string? GetStatus(long id)
    {
        using var conn = _db.OpenConnection();
        return new TaskRepository(conn).GetById(id)?.Status;
    }

    [Fact]
    public async Task Done_PendingTask_MarksAsDone()
    {
        SeedOne("pending");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["done", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 marked as done.", stdout);
        Assert.Equal("done", GetStatus(1));
    }

    [Fact]
    public async Task Done_InProgressTask_MarksAsDone()
    {
        SeedOne("in-progress");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["done", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 marked as done.", stdout);
        Assert.Equal("done", GetStatus(1));
    }

    [Fact]
    public async Task Done_AlreadyDone_IsIdempotent()
    {
        SeedOne("done");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["done", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 is already done.", stdout);
    }

    [Fact]
    public async Task Done_NonExistentId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["done", "999"]);
        Assert.Equal(1, code);
        Assert.Contains("not found", stderr);
    }

    [Fact]
    public async Task Done_UpdatedAtIsRefreshed()
    {
        SeedOne("pending");
        using var conn = _db.OpenConnection();
        var before = new TaskRepository(conn).GetById(1)!.UpdatedAt;
        System.Threading.Thread.Sleep(1100);
        await InvocationCapture.RunAsync(Root(), ["done", "1"]);
        using var conn2 = _db.OpenConnection();
        var after = new TaskRepository(conn2).GetById(1)!.UpdatedAt;
        Assert.True(after > before);
    }
}
