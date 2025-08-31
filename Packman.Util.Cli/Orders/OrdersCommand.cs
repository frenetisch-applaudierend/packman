using System.CommandLine;
using Packman.Util.Cli.Orders.Sample;
using Packman.Util.Cli.Orders.Statistics;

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
            StatisticsCommand.Create(),
            SampleCommand.Create(),
        };

        return command;
    }
}
