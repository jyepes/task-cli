using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Db;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class StartCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root() => new RootCommand { new StartCommand(_db.Factory) };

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
    public async Task Start_PendingTask_TransitionsToInProgress()
    {
        SeedOne("pending");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["start", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 is now in-progress.", stdout);
        Assert.Equal("in-progress", GetStatus(1));
    }

    [Fact]
    public async Task Start_AlreadyInProgress_IsIdempotent()
    {
        SeedOne("in-progress");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["start", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 is already in-progress.", stdout);
    }

    [Fact]
    public async Task Start_DoneTask_ReturnsExit1()
    {
        SeedOne("done");
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["start", "1"]);
        Assert.Equal(1, code);
        Assert.Contains("Cannot start a completed task.", stderr);
    }

    [Fact]
    public async Task Start_NonExistentId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["start", "999"]);
        Assert.Equal(1, code);
        Assert.Contains("not found", stderr);
    }

    [Fact]
    public async Task Start_UpdatedAtIsRefreshed()
    {
        SeedOne("pending");
        using var conn = _db.OpenConnection();
        var before = new TaskRepository(conn).GetById(1)!.UpdatedAt;
        System.Threading.Thread.Sleep(1100);
        await InvocationCapture.RunAsync(Root(), ["start", "1"]);
        using var conn2 = _db.OpenConnection();
        var after = new TaskRepository(conn2).GetById(1)!.UpdatedAt;
        Assert.True(after > before);
    }
}
