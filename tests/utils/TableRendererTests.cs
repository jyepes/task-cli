using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Tests.Utils;

public class TableRendererTests
{
    private static TaskRecord Make(long id = 1, string title = "Test", string status = "pending",
        string priority = "medium") =>
        new(id, title, status, priority,
            new DateTime(2026, 5, 18, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 5, 18, 10, 0, 0, DateTimeKind.Utc));

    [Fact]
    public void RenderList_PrintsHeaderAndSeparator()
    {
        using var sw = new StringWriter();
        TableRenderer.RenderList([Make()], sw);
        var output = sw.ToString();
        Assert.Contains("ID", output);
        Assert.Contains("Title", output);
        Assert.Contains("Status", output);
        Assert.Contains("Priority", output);
        Assert.Contains("Created", output);
        Assert.Contains("─", output);
    }

    [Fact]
    public void RenderList_PrintsTaskValues()
    {
        using var sw = new StringWriter();
        TableRenderer.RenderList([Make(1, "Buy milk", "pending", "high")], sw);
        var output = sw.ToString();
        Assert.Contains("Buy milk", output);
        Assert.Contains("pending", output);
        Assert.Contains("high", output);
    }

    [Fact]
    public void RenderList_EmptyEnumerable_PrintsOnlyHeader()
    {
        using var sw = new StringWriter();
        TableRenderer.RenderList([], sw);
        var output = sw.ToString();
        Assert.Contains("ID", output);
        Assert.Contains("─", output);
    }

    [Fact]
    public void RenderDetail_PrintsAllSixLabels()
    {
        using var sw = new StringWriter();
        TableRenderer.RenderDetail(Make(1, "My task", "in-progress", "high"), sw);
        var output = sw.ToString();
        Assert.Contains("ID:", output);
        Assert.Contains("Title:", output);
        Assert.Contains("Status:", output);
        Assert.Contains("Priority:", output);
        Assert.Contains("Created:", output);
        Assert.Contains("Updated:", output);
    }

    [Fact]
    public void RenderDetail_PrintsCorrectValues()
    {
        using var sw = new StringWriter();
        TableRenderer.RenderDetail(Make(42, "Important task", "done", "low"), sw);
        var output = sw.ToString();
        Assert.Contains("42", output);
        Assert.Contains("Important task", output);
        Assert.Contains("done", output);
        Assert.Contains("low", output);
    }
}
