using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Db;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class DeleteCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root(Func<string, bool>? confirmPrompt = null) =>
        new RootCommand { new DeleteCommand(_db.Factory, confirmPrompt) };

    private long SeedOne(string status = "pending")
    {
        using var conn = _db.OpenConnection();
        DbInitializer.ApplySchema(conn);
        var repo = new TaskRepository(conn);
        var id = repo.Add("Test task", "medium");
        if (status != "pending") repo.UpdateStatus(id, status);
        return id;
    }

    private bool Exists(long id)
    {
        using var conn = _db.OpenConnection();
        return new TaskRepository(conn).GetById(id) != null;
    }

    [Fact]
    public async Task Delete_PendingTask_DeletesWithoutPrompt()
    {
        SeedOne("pending");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["delete", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 deleted.", stdout);
        Assert.False(Exists(1));
    }

    [Fact]
    public async Task Delete_DoneTask_DeletesWithoutPrompt()
    {
        SeedOne("done");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["delete", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 deleted.", stdout);
        Assert.False(Exists(1));
    }

    [Fact]
    public async Task Delete_InProgressWithConfirmTrue_Deletes()
    {
        SeedOne("in-progress");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(_ => true), ["delete", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Task 1 deleted.", stdout);
        Assert.False(Exists(1));
    }

    [Fact]
    public async Task Delete_InProgressWithConfirmFalse_Cancels()
    {
        SeedOne("in-progress");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(_ => false), ["delete", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("Delete cancelled.", stdout);
        Assert.True(Exists(1));
    }

    [Fact]
    public async Task Delete_InProgress_PromptContainsTitle()
    {
        SeedOne("in-progress");
        string? capturedPrompt = null;
        await InvocationCapture.RunAsync(Root(msg => { capturedPrompt = msg; return false; }), ["delete", "1"]);
        Assert.NotNull(capturedPrompt);
        Assert.Contains("Test task", capturedPrompt);
        Assert.Contains("in-progress", capturedPrompt);
    }

    [Fact]
    public async Task Delete_NonExistentId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["delete", "999"]);
        Assert.Equal(1, code);
        Assert.Contains("not found", stderr);
    }

    [Fact]
    public async Task Delete_InvalidId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["delete", "abc"]);
        Assert.Equal(1, code);
        Assert.Contains("ID must be a positive integer.", stderr);
    }
}
