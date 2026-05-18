using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Db;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class UpdateCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root() => new RootCommand { new UpdateCommand(_db.Factory) };

    private long SeedOne(string title = "Original", string priority = "medium")
    {
        using var conn = _db.OpenConnection();
        DbInitializer.ApplySchema(conn);
        return new TaskRepository(conn).Add(title, priority);
    }

    private TaskRecord? GetTask(long id)
    {
        using var conn = _db.OpenConnection();
        return new TaskRepository(conn).GetById(id);
    }

    [Fact]
    public async Task Update_TitleOnly_ChangesTitle()
    {
        SeedOne();
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["update", "1", "--title", "New title"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 updated.", stdout);
        Assert.Equal("New title", GetTask(1)!.Title);
    }

    [Fact]
    public async Task Update_PriorityOnly_ChangesPriority()
    {
        SeedOne();
        await InvocationCapture.RunAsync(Root(), ["update", "1", "--priority", "low"]);
        Assert.Equal("low", GetTask(1)!.Priority);
    }

    [Fact]
    public async Task Update_BothOptions_ChangesAll()
    {
        SeedOne();
        await InvocationCapture.RunAsync(Root(), ["update", "1", "--title", "New", "--priority", "high"]);
        var task = GetTask(1)!;
        Assert.Equal("New", task.Title);
        Assert.Equal("high", task.Priority);
    }

    [Fact]
    public async Task Update_NoOptions_ReturnsExit1()
    {
        SeedOne();
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["update", "1"]);
        Assert.Equal(1, code);
        Assert.Contains("Specify at least --title or --priority", stderr);
    }

    [Fact]
    public async Task Update_EmptyTitle_ReturnsExit1()
    {
        SeedOne();
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["update", "1", "--title", ""]);
        Assert.Equal(1, code);
        Assert.Contains("Title cannot be empty.", stderr);
    }

    [Fact]
    public async Task Update_InvalidPriority_ReturnsExit1()
    {
        SeedOne();
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["update", "1", "--priority", "urgent"]);
        Assert.Equal(1, code);
        Assert.Contains("Invalid priority", stderr);
    }

    [Fact]
    public async Task Update_NonExistentId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["update", "999", "--title", "X"]);
        Assert.Equal(1, code);
        Assert.Contains("not found", stderr);
    }

    [Fact]
    public async Task Update_UpdatedAtIsRefreshed()
    {
        SeedOne();
        var before = GetTask(1)!.UpdatedAt;
        System.Threading.Thread.Sleep(1100);
        await InvocationCapture.RunAsync(Root(), ["update", "1", "--title", "New"]);
        var after = GetTask(1)!.UpdatedAt;
        Assert.True(after > before);
    }
}
