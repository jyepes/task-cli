using System.CommandLine;
using Microsoft.Data.Sqlite;
using TaskCli.Db;
using TaskCli.Utils;

namespace TaskCli.Commands;

public class DeleteCommand : Command
{
    public DeleteCommand(
        Func<SqliteConnection>? connectionFactory = null,
        Func<string, bool>? confirmPrompt = null)
        : base("delete", "Delete a task")
    {
        connectionFactory ??= () => DbInitializer.CreateAndInitialize();
        confirmPrompt ??= message =>
        {
            Console.Write(message);
            var input = Console.ReadLine();
            return string.Equals(input, "y", StringComparison.OrdinalIgnoreCase);
        };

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

                if (task.Status == "in-progress")
                {
                    var confirmed = confirmPrompt(
                        $"Task \"{task.Title}\" is in-progress. Delete? [y/N]: ");
                    if (!confirmed)
                    {
                        output.WriteLine("Delete cancelled.");
                        return 0;
                    }
                }

                repo.Delete(id);
                output.WriteLine($"Task {id} deleted.");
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
