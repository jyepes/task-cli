namespace TaskCli.Utils;

public static class InputValidator
{
    private static readonly HashSet<string> ValidPriorities =
        new(StringComparer.OrdinalIgnoreCase) { "low", "medium", "high" };

    private static readonly HashSet<string> ValidStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "pending", "in-progress", "done" };

    public static string? ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "Title cannot be empty.";
        return null;
    }

    public static string? ValidatePriority(string? priority)
    {
        if (priority != null && !ValidPriorities.Contains(priority))
            return $"Invalid priority '{priority}'. Valid values: low, medium, high.";
        return null;
    }

    public static string? ValidateStatus(string? status)
    {
        if (status != null && !ValidStatuses.Contains(status))
            return $"Invalid status '{status}'. Valid values: pending, in-progress, done.";
        return null;
    }

    public static (long Id, string? Error) ValidateId(string? rawId)
    {
        if (long.TryParse(rawId, out var id) && id > 0)
            return (id, null);
        return (0, "ID must be a positive integer.");
    }

    public static string? ValidateUpdateArgs(string? title, string? priority)
    {
        if (title == null && priority == null)
            return "Specify at least --title or --priority to update.";
        return null;
    }
}
