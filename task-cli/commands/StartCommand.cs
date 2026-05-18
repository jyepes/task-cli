using System.CommandLine;
using Microsoft.Data.Sqlite;
using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Commands;

public class StartCommand : Command
{
    public StartCommand(Func<SqliteConnection>? connectionFactory = null)
        : base("start", "Mark a task as in-progress")
    {
        connectionFactory ??= () => DbInitializer.CreateAndInitialize();

        var idArg = new Argument<string>("id") { Description = "Task ID" };
        Add(idArg);

        this.SetAction((ParseResult result) =>
        {
            var output = result.InvocationConfiguration.Output;
            var error = result.InvocationConfiguration.Error;
            try
            {
                var (id, idErr) = InputValidator.ValidateId(result.GetValue(idArg));
                if (idErr != null) { error.WriteLine(idErr); return 1; }

                using var conn = connectionFactory();
                var repo = new TaskRepository(conn);
                var task = repo.GetById(id);
                if (task == null) { error.WriteLine($"Task {id} not found."); return 1; }

                if (task.Status == "done")
                {
                    error.WriteLine("Cannot start a completed task.");
                    return 1;
                }
                if (task.Status == "in-progress")
                {
                    output.WriteLine($"Task {id} is already in-progress.");
                    return 0;
                }

                repo.UpdateStatus(id, "in-progress");
                output.WriteLine($"Task {id} is now in-progress.");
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
