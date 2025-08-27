using System.CommandLine;

namespace Packman.Util.Cli.Orders;

public static class OrdersCommand
{
    public static Command Create()
    {
        var command = new Command(
            "orders",
            "Work with large order datasets (items-only): stats and sampling"
        )
        {
            StatsCommand.Create(),
            SampleCommand.Create(),
        };

        return command;
    }
}
