using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Db;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class ListCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root() => new RootCommand { new ListCommand(_db.Factory) };

    private void Seed(params (string title, string priority, string? status)[] items)
    {
        using var conn = _db.OpenConnection();
        DbInitializer.ApplySchema(conn);
        var repo = new TaskRepository(conn);
        foreach (var (title, priority, status) in items)
        {
            var id = repo.Add(title, priority);
            if (status != null && status != "pending")
                repo.UpdateStatus(id, status);
        }
    }

    [Fact]
    public async Task List_NoTasks_PrintsNoTasksFound()
    {
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["list"]);
        Assert.Equal(0, code);
        Assert.Contains("No tasks found.", stdout);
    }

    [Fact]
    public async Task List_WithTasks_ShowsTable()
    {
        Seed(("Buy milk", "medium", null), ("Fix bug", "high", null));
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["list"]);
        Assert.Equal(0, code);
        Assert.Contains("Buy milk", stdout);
        Assert.Contains("Fix bug", stdout);
    }

    [Fact]
    public async Task List_FilterByStatus_ShowsMatchingOnly()
    {
        Seed(("Pending task", "low", null), ("Done task", "medium", "done"));
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["list", "--status", "done"]);
        Assert.Equal(0, code);
        Assert.Contains("Done task", stdout);
        Assert.DoesNotContain("Pending task", stdout);
    }

    [Fact]
    public async Task List_FilterByPriority_ShowsMatchingOnly()
    {
        Seed(("High task", "high", null), ("Low task", "low", null));
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["list", "--priority", "high"]);
        Assert.Equal(0, code);
        Assert.Contains("High task", stdout);
        Assert.DoesNotContain("Low task", stdout);
    }

    [Fact]
    public async Task List_CombinedFilters_ShowsMatchingOnly()
    {
        Seed(("H pending", "high", null), ("H done", "high", "done"), ("L pending", "low", null));
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["list", "--status", "pending", "--priority", "high"]);
        Assert.Equal(0, code);
        Assert.Contains("H pending", stdout);
        Assert.DoesNotContain("H done", stdout);
        Assert.DoesNotContain("L pending", stdout);
    }

    [Fact]
    public async Task List_InvalidStatus_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["list", "--status", "active"]);
        Assert.Equal(1, code);
        Assert.Contains("Invalid status", stderr);
    }

    [Fact]
    public async Task List_InvalidPriority_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["list", "--priority", "urgente"]);
        Assert.Equal(1, code);
        Assert.Contains("Invalid priority", stderr);
    }

    [Fact]
    public async Task List_OrderedHighToLow()
    {
        Seed(("Low", "low", null), ("High", "high", null), ("Medium", "medium", null));
        var (_, stdout, _) = await InvocationCapture.RunAsync(Root(), ["list"]);
        var highIdx = stdout.IndexOf("High", StringComparison.Ordinal);
        var medIdx = stdout.IndexOf("Medium", StringComparison.Ordinal);
        var lowIdx = stdout.IndexOf("Low", StringComparison.Ordinal);
        Assert.True(highIdx < medIdx);
        Assert.True(medIdx < lowIdx);
    }
}
