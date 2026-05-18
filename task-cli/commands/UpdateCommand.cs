using System.CommandLine;
using Microsoft.Data.Sqlite;
using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Commands;

public class UpdateCommand : Command
{
    public UpdateCommand(Func<SqliteConnection>? connectionFactory = null)
        : base("update", "Update the title and/or priority of a task")
    {
        connectionFactory ??= () => DbInitializer.CreateAndInitialize();

        var idArg = new Argument<string>("id") { Description = "Task ID" };
        var titleOpt = new Option<string?>("--title") { Description = "New title" };
        var priorityOpt = new Option<string?>("--priority") { Description = "New priority: low, medium, high" };

        Add(idArg);
        Add(titleOpt);
        Add(priorityOpt);

        this.SetAction((ParseResult result) =>
        {
            var output = result.InvocationConfiguration.Output;
            var error = result.InvocationConfiguration.Error;
            try
            {
                var (id, idErr) = InputValidator.ValidateId(result.GetValue(idArg));
                if (idErr != null) { error.WriteLine(idErr); return 1; }

                var title = result.GetValue(titleOpt);
                var priority = result.GetValue(priorityOpt);

                var err = InputValidator.ValidateUpdateArgs(title, priority)
                       ?? (title != null ? InputValidator.ValidateTitle(title) : null)
                       ?? InputValidator.ValidatePriority(priority);
                if (err != null) { error.WriteLine(err); return 1; }

                using var conn = connectionFactory();
                var repo = new TaskRepository(conn);
                if (repo.GetById(id) == null) { error.WriteLine($"Task {id} not found."); return 1; }
                repo.UpdateTitlePriority(id, title, priority);
                output.WriteLine($"Task {id} updated.");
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
