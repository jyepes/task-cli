using System.CommandLine;
using TaskCli.Commands;

var rootCommand = new RootCommand("task-cli — personal task manager");

rootCommand.Add(new AddCommand());
rootCommand.Add(new ListCommand());
rootCommand.Add(new ShowCommand());
rootCommand.Add(new UpdateCommand());
rootCommand.Add(new StartCommand());
rootCommand.Add(new DoneCommand());
rootCommand.Add(new DeleteCommand());

try
{
    return await rootCommand.Parse(args).InvokeAsync();
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
