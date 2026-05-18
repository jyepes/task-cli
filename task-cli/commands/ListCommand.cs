using System.CommandLine;
using Microsoft.Data.Sqlite;
using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Commands;

public class ListCommand : Command
{
    public ListCommand(Func<SqliteConnection>? connectionFactory = null)
        : base("list", "List tasks with optional filters")
    {
        connectionFactory ??= () => DbInitializer.CreateAndInitialize();

        var statusOpt = new Option<string?>("--status")
        { Description = "Filter by status: pending, in-progress, done" };
        var priorityOpt = new Option<string?>("--priority")
        { Description = "Filter by priority: low, medium, high" };

        Add(statusOpt);
        Add(priorityOpt);

        this.SetAction((ParseResult result) =>
        {
            var output = result.InvocationConfiguration.Output;
            var error = result.InvocationConfiguration.Error;
            try
            {
                var status = result.GetValue(statusOpt);
                var priority = result.GetValue(priorityOpt);

                var err = InputValidator.ValidateStatus(status)
                       ?? InputValidator.ValidatePriority(priority);
                if (err != null) { error.WriteLine(err); return 1; }

                using var conn = connectionFactory();
                var tasks = new TaskRepository(conn).List(status, priority).ToList();

                if (tasks.Count == 0) { output.WriteLine("No tasks found."); return 0; }

                TableRenderer.RenderList(tasks, output);
                return 0;
            }
            catch (Exception ex)
            {
                error.WriteLine(ex.Message);
                return 1;
            }
        });
    }
}
