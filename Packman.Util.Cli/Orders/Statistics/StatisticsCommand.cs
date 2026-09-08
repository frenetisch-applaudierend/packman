using System.CommandLine;

namespace Packman.Util.Cli.Orders.Statistics;

public static class StatisticsCommand
{
    public static Command Create()
    {
        var inputOption = new Option<FileInfo>("--input")
        {
            Description = "Path to orders input file (zipped JSON or JSON)",
            Required = true,
        };

        var outputOption = new Option<string>("--output")
        {
            Description = "Output path or '-' for stdout",
            DefaultValueFactory = _ => "-",
        };

        var command = new Command("stats", "Compute dataset statistics over many orders")
        {
            inputOption,
            outputOption,
        };

        command.SetAction(
            (parseResult, cancellationToken) =>
                StatisticsCommandHandler.RunAsync(
                    parseResult.GetValue(inputOption)!,
                    parseResult.GetValue(outputOption)!
                )
        );

        return command;
    }
}
