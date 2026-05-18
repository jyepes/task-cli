using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class AddCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root() => new RootCommand { new AddCommand(_db.Factory) };

    [Fact]
    public async Task Add_WithValidTitle_PrintsId()
    {
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["add", "Buy milk"]);
        Assert.Equal(0, code);
        Assert.Contains("Task added with ID", stdout);
    }

    [Fact]
    public async Task Add_WithHighPriority_Succeeds()
    {
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["add", "Urgent task", "--priority", "high"]);
        Assert.Equal(0, code);
        Assert.Contains("Task added with ID", stdout);
    }

    [Fact]
    public async Task Add_EmptyTitle_ReturnsExit1WithStderr()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["add", ""]);
        Assert.Equal(1, code);
        Assert.Contains("Title cannot be empty.", stderr);
    }

    [Fact]
    public async Task Add_InvalidPriority_ReturnsExit1WithStderr()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["add", "Task", "--priority", "urgente"]);
        Assert.Equal(1, code);
        Assert.Contains("Invalid priority 'urgente'", stderr);
    }

    [Fact]
    public async Task Add_DefaultPriorityIsMedium()
    {
        await InvocationCapture.RunAsync(Root(), ["add", "My task"]);
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT priority FROM tasks WHERE id = 1";
        Assert.Equal("medium", cmd.ExecuteScalar()?.ToString());
    }

    [Fact]
    public async Task Add_IdsAreIncremental()
    {
        var (_, out1, _) = await InvocationCapture.RunAsync(Root(), ["add", "Task 1"]);
        var (_, out2, _) = await InvocationCapture.RunAsync(Root(), ["add", "Task 2"]);
        Assert.Contains("Task added with ID 1.", out1);
        Assert.Contains("Task added with ID 2.", out2);
    }
}
