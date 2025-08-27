using System.CommandLine;

namespace Packman.Util.Cli.Orders;

public static class StatsCommand
{
    public static Command Create()
    {
        var inputOption = new Option<FileInfo>(
            name: "--input",
            description: "Path to orders input file (zipped JSON or JSON)"
        )
        {
            IsRequired = true,
        };

        var command = new Command("stats", "Compute dataset statistics over many orders")
        {
            inputOption,
        };

        var outputOption = new Option<string>(
            name: "--output",
            description: "Output path or '-' for stdout",
            getDefaultValue: () => "-"
        );

        command.AddOption(outputOption);

        command.SetHandler(
            async (FileInfo input, string output) =>
            {
                await OrdersStats.RunAsync(input, output);
            },
            inputOption,
            outputOption
        );

        return command;
    }
}
