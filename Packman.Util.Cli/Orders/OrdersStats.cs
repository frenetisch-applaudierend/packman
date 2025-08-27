namespace Packman.Util.Cli.Orders;

internal static class OrdersStats
{
    public static Task RunAsync(FileInfo input)
    {
        // TODO: Detect zip by file name/extension and stream JSON array orders; compute aggregates; emit JSON summary
        Console.Error.WriteLine($"[stub] stats: input={input.FullName}");
        return Task.CompletedTask;
    }
}
