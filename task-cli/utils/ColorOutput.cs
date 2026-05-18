namespace TaskCli.Utils;

public static class ColorOutput
{
    public static void Write(string text, ConsoleColor color, TextWriter? output = null)
    {
        output ??= Console.Out;
        Console.ForegroundColor = color;
        output.Write(text);
        Console.ResetColor();
    }

    public static void WriteLine(string text, ConsoleColor color, TextWriter? output = null)
    {
        output ??= Console.Out;
        Console.ForegroundColor = color;
        output.WriteLine(text);
        Console.ResetColor();
    }

    public static ConsoleColor ForStatus(string status) => status switch
    {
        "in-progress" => ConsoleColor.Yellow,
        "done" => ConsoleColor.Green,
        _ => Console.ForegroundColor
    };

    public static ConsoleColor ForPriority(string priority) => priority switch
    {
        "high" => ConsoleColor.Red,
        "medium" => ConsoleColor.Cyan,
        _ => Console.ForegroundColor
    };
}
