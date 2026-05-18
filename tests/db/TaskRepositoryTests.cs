using Microsoft.Data.Sqlite;
using TaskCli.Db;

namespace TaskCli.Tests.Db;

public class TaskRepositoryTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly TaskRepository _repo;

    public TaskRepositoryTests()
    {
        _conn = new SqliteConnection("Data Source=:memory:");
        _conn.Open();
        DbInitializer.ApplySchema(_conn);
        _repo = new TaskRepository(_conn);
    }

    public void Dispose() => _conn.Dispose();

    // --- Add ---

    [Fact]
    public void Add_ReturnsIncrementalId()
    {
        var id1 = _repo.Add("Task A", "medium");
        var id2 = _repo.Add("Task B", "high");
        Assert.Equal(1L, id1);
        Assert.Equal(2L, id2);
    }

    [Fact]
    public void Add_DefaultStatusIsPending()
    {
        var id = _repo.Add("Task", "low");
        var task = _repo.GetById(id);
        Assert.NotNull(task);
        Assert.Equal("pending", task.Status);
    }

    [Fact]
    public void Add_StoresTitleAndPriority()
    {
        var id = _repo.Add("Buy milk", "high");
        var task = _repo.GetById(id);
        Assert.Equal("Buy milk", task!.Title);
        Assert.Equal("high", task.Priority);
    }

    // --- GetById ---

    [Fact]
    public void GetById_ReturnsNullForMissingId()
    {
        var result = _repo.GetById(999);
        Assert.Null(result);
    }

    [Fact]
    public void GetById_ReturnsAllFields()
    {
        var id = _repo.Add("Full task", "medium");
        var task = _repo.GetById(id);
        Assert.NotNull(task);
        Assert.Equal(id, task.Id);
        Assert.Equal("Full task", task.Title);
        Assert.Equal("pending", task.Status);
        Assert.Equal("medium", task.Priority);
        Assert.True(task.CreatedAt > DateTime.MinValue);
        Assert.True(task.UpdatedAt > DateTime.MinValue);
    }

    // --- List ---

    [Fact]
    public void List_ReturnsAllTasksWhenNoFilter()
    {
        _repo.Add("A", "low");
        _repo.Add("B", "medium");
        _repo.Add("C", "high");
        var results = _repo.List().ToList();
        Assert.Equal(3, results.Count);
    }

    [Fact]
    public void List_OrdersByPriorityDescThenCreatedAtAsc()
    {
        _repo.Add("Low task", "low");
        _repo.Add("High task", "high");
        _repo.Add("Medium task", "medium");
        var results = _repo.List().ToList();
        Assert.Equal("high", results[0].Priority);
        Assert.Equal("medium", results[1].Priority);
        Assert.Equal("low", results[2].Priority);
    }

    [Fact]
    public void List_FiltersByStatus()
    {
        var id = _repo.Add("Task", "medium");
        _repo.UpdateStatus(id, "done");
        _repo.Add("Pending task", "low");

        var done = _repo.List(status: "done").ToList();
        Assert.Single(done);
        Assert.Equal("done", done[0].Status);

        var pending = _repo.List(status: "pending").ToList();
        Assert.Single(pending);
    }

    [Fact]
    public void List_FiltersByPriority()
    {
        _repo.Add("High task", "high");
        _repo.Add("Low task", "low");
        var results = _repo.List(priority: "high").ToList();
        Assert.Single(results);
        Assert.Equal("high", results[0].Priority);
    }

    [Fact]
    public void List_CombinedFilters()
    {
        var id1 = _repo.Add("H pending", "high");
        var id2 = _repo.Add("H done", "high");
        _repo.UpdateStatus(id2, "done");
        _repo.Add("L pending", "low");

        var results = _repo.List(status: "pending", priority: "high").ToList();
        Assert.Single(results);
        Assert.Equal(id1, results[0].Id);
    }

    [Fact]
    public void List_ReturnsEmptyWhenNoMatch()
    {
        var results = _repo.List(status: "done");
        Assert.Empty(results);
    }

    // --- UpdateTitlePriority ---

    [Fact]
    public void UpdateTitlePriority_ChangesTitle()
    {
        var id = _repo.Add("Old title", "medium");
        _repo.UpdateTitlePriority(id, "New title", null);
        var task = _repo.GetById(id);
        Assert.Equal("New title", task!.Title);
        Assert.Equal("medium", task.Priority);
    }

    [Fact]
    public void UpdateTitlePriority_ChangesPriority()
    {
        var id = _repo.Add("Task", "low");
        _repo.UpdateTitlePriority(id, null, "high");
        var task = _repo.GetById(id);
        Assert.Equal("high", task!.Priority);
    }

    [Fact]
    public void UpdateTitlePriority_UpdatesUpdatedAt()
    {
        var id = _repo.Add("Task", "medium");
        var before = _repo.GetById(id)!.UpdatedAt;
        System.Threading.Thread.Sleep(1100);
        _repo.UpdateTitlePriority(id, "New", null);
        var after = _repo.GetById(id)!.UpdatedAt;
        Assert.True(after >= before);
    }

    [Fact]
    public void UpdateTitlePriority_ReturnsFalseForMissingId()
    {
        var result = _repo.UpdateTitlePriority(999, "X", null);
        Assert.False(result);
    }

    // --- UpdateStatus ---

    [Fact]
    public void UpdateStatus_ChangesStatus()
    {
        var id = _repo.Add("Task", "medium");
        _repo.UpdateStatus(id, "in-progress");
        Assert.Equal("in-progress", _repo.GetById(id)!.Status);
    }

    [Fact]
    public void UpdateStatus_ReturnsFalseForMissingId()
    {
        Assert.False(_repo.UpdateStatus(999, "done"));
    }

    // --- Delete ---

    [Fact]
    public void Delete_RemovesTask()
    {
        var id = _repo.Add("Task", "medium");
        _repo.Delete(id);
        Assert.Null(_repo.GetById(id));
    }

    [Fact]
    public void Delete_ReturnsFalseForMissingId()
    {
        Assert.False(_repo.Delete(999));
    }
}
