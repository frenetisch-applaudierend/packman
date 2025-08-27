namespace Packman.Util.Cli.Orders;

internal static class OrdersSample
{
    public static Task RunAsync(
        FileInfo input,
        string output,
        int seed,
        int? count,
        double? fraction,
        string? stratify
    )
    {
        // TODO: Detect zip by file name/extension; implement streaming JSON array reader, reservoir/stratified sampling, emit JSON
        Console.Error.WriteLine(
            $"[stub] sample: input={input.FullName}, output={output}, seed={seed}, count={count}, fraction={fraction}, stratify={stratify}"
        );
        return Task.CompletedTask;
    }
}
