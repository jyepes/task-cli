using System.CommandLine;

namespace TaskCli.Tests.Helpers;

public sealed class InvocationCapture
{
    public readonly StringWriter Out = new();
    public readonly StringWriter Error = new();

    public InvocationConfiguration Config => new()
    {
        Output = Out,
        Error = Error
    };

    public static async Task<(int Code, string Out, string Err)> RunAsync(
        RootCommand root, string[] args)
    {
        var cap = new InvocationCapture();
        var code = await root.Parse(args).InvokeAsync(cap.Config);
        return (code, cap.Out.ToString(), cap.Error.ToString());
    }
}
