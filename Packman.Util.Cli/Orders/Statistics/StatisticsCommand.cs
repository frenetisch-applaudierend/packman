using System.CommandLine;

namespace Packman.Util.Cli.Orders.Statistics;

public static class StatisticsCommand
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

        command.SetHandler(StatisticsCommandHandler.RunAsync, inputOption, outputOption);

        return command;
    }
}
