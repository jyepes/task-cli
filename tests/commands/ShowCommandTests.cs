using System.CommandLine;
using TaskCli.Commands;
using TaskCli.Db;
using TaskCli.Tests.Helpers;

namespace TaskCli.Tests.Commands;

public class ShowCommandTests : IDisposable
{
    private readonly DbHelper _db = new();

    public void Dispose() => _db.Dispose();

    private RootCommand Root() => new RootCommand { new ShowCommand(_db.Factory) };

    private long SeedOne(string title = "Test task", string priority = "medium")
    {
        using var conn = _db.OpenConnection();
        DbInitializer.ApplySchema(conn);
        return new TaskRepository(conn).Add(title, priority);
    }

    [Fact]
    public async Task Show_ExistingId_PrintsAllFields()
    {
        SeedOne("Buy milk", "high");
        var (code, stdout, _) = await InvocationCapture.RunAsync(Root(), ["show", "1"]);
        Assert.Equal(0, code);
        Assert.Contains("ID:", stdout);
        Assert.Contains("Title:", stdout);
        Assert.Contains("Buy milk", stdout);
        Assert.Contains("Status:", stdout);
        Assert.Contains("Priority:", stdout);
        Assert.Contains("Created:", stdout);
        Assert.Contains("Updated:", stdout);
    }

    [Fact]
    public async Task Show_NonExistentId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["show", "999"]);
        Assert.Equal(1, code);
        Assert.Contains("not found", stderr);
    }

    [Fact]
    public async Task Show_NonIntegerId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["show", "abc"]);
        Assert.Equal(1, code);
        Assert.Contains("ID must be a positive integer.", stderr);
    }

    [Fact]
    public async Task Show_ZeroId_ReturnsExit1()
    {
        var (code, _, stderr) = await InvocationCapture.RunAsync(Root(), ["show", "0"]);
        Assert.Equal(1, code);
        Assert.Contains("ID must be a positive integer.", stderr);
    }
}
