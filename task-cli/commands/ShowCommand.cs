using System.CommandLine;
using Microsoft.Data.Sqlite;
using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Commands;

public class ShowCommand : Command
{
    public ShowCommand(Func<SqliteConnection>? connectionFactory = null)
        : base("show", "Show full detail of a task")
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
                var task = new TaskRepository(conn).GetById(id);
                if (task == null) { error.WriteLine($"Task {id} not found."); return 1; }

                TableRenderer.RenderDetail(task, output);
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
