using System.CommandLine;
using Microsoft.Data.Sqlite;
using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Commands;

public class AddCommand : Command
{
    public AddCommand(Func<SqliteConnection>? connectionFactory = null)
        : base("add", "Add a new task")
    {
        connectionFactory ??= () => DbInitializer.CreateAndInitialize();

        var titleArg = new Argument<string>("title") { Description = "Task title" };
        var priorityOpt = new Option<string>("--priority")
        {
            Description = "Priority: low, medium, high",
            DefaultValueFactory = _ => "medium"
        };

        Add(titleArg);
        Add(priorityOpt);

        this.SetAction((ParseResult result) =>
        {
            var output = result.InvocationConfiguration.Output;
            var error = result.InvocationConfiguration.Error;
            try
            {
                var title = result.GetValue(titleArg);
                var priority = result.GetValue(priorityOpt)!;

                var err = InputValidator.ValidateTitle(title)
                       ?? InputValidator.ValidatePriority(priority);
                if (err != null) { error.WriteLine(err); return 1; }

                using var conn = connectionFactory();
                var id = new TaskRepository(conn).Add(title!, priority);
                output.WriteLine($"Task added with ID {id}.");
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
