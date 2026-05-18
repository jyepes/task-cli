using TaskCli.Db;

namespace TaskCli.Utils;

public static class TableRenderer
{
    private static readonly string[] ListHeaders = ["ID", "Title", "Status", "Priority", "Created"];

    public static void RenderList(IEnumerable<TaskRecord> records, TextWriter? output = null)
    {
        output ??= Console.Out;
        var rows = records.Select(r => new[]
        {
            r.Id.ToString(),
            r.Title,
            r.Status,
            r.Priority,
            r.CreatedAt.ToString("yyyy-MM-dd HH:mm")
        }).ToList();

        int[] widths = ListHeaders
            .Select((h, i) => Math.Max(h.Length, rows.Count > 0 ? rows.Max(row => row[i].Length) : 0))
            .ToArray();

        PrintRow(ListHeaders, widths, null, output);
        PrintSeparator(widths, output);
        foreach (var row in rows)
            PrintRowColored(row, widths, output);
    }

    public static void RenderDetail(TaskRecord r, TextWriter? output = null)
    {
        output ??= Console.Out;
        output.WriteLine($"ID:        {r.Id}");
        output.WriteLine($"Title:     {r.Title}");
        ColorOutput.WriteLine($"Status:    {r.Status}", ColorOutput.ForStatus(r.Status), output);
        ColorOutput.WriteLine($"Priority:  {r.Priority}", ColorOutput.ForPriority(r.Priority), output);
        output.WriteLine($"Created:   {r.CreatedAt:yyyy-MM-dd HH:mm:ss} UTC");
        output.WriteLine($"Updated:   {r.UpdatedAt:yyyy-MM-dd HH:mm:ss} UTC");
    }

    private static void PrintRow(string[] cells, int[] widths, ConsoleColor?[]? colors, TextWriter output)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            var cell = cells[i].PadRight(widths[i]);
            if (colors?[i] is ConsoleColor c)
                ColorOutput.Write(cell, c, output);
            else
                output.Write(cell);
            if (i < cells.Length - 1) output.Write("  ");
        }
        output.WriteLine();
    }

    private static void PrintRowColored(string[] cells, int[] widths, TextWriter output)
    {
        var colors = new ConsoleColor?[cells.Length];
        colors[2] = ColorOutput.ForStatus(cells[2]);
        colors[3] = ColorOutput.ForPriority(cells[3]);
        PrintRow(cells, widths, colors, output);
    }

    private static void PrintSeparator(int[] widths, TextWriter output)
    {
        for (int i = 0; i < widths.Length; i++)
        {
            output.Write(new string('─', widths[i]));
            if (i < widths.Length - 1) output.Write("  ");
        }
        output.WriteLine();
    }
}
