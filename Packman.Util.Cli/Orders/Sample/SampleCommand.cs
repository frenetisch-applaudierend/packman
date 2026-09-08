using System.CommandLine;

namespace Packman.Util.Cli.Orders.Sample;

public static class SampleCommand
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

        var countOption = new Option<int?>("--count")
        {
            Description = "Exact number of orders to sample (mutually exclusive with --fraction)",
        };

        var fractionOption = new Option<double?>("--fraction")
        {
            Description = "Fraction (0..1] of orders to sample (mutually exclusive with --count)",
        };

        var seedOption = new Option<int>("--seed")
        {
            Description = "Random seed for deterministic sampling",
            DefaultValueFactory = _ => 1337,
        };

        var stratifyOption = new Option<string?>("--stratify-by")
        {
            Description = "Optional stratification: items|item-volume",
        };

        var statsOption = new Option<FileInfo?>("--stats")
        {
            Description = "Path to stats file (JSON) to guide sampling distribution",
        };

        var command = new Command("sample", "Extract a representative subset of orders")
        {
            inputOption,
            outputOption,
            countOption,
            fractionOption,
            seedOption,
            stratifyOption,
            statsOption,
        };

        command.SetAction(
            (parseResult, cancellationToken) =>
                SampleCommandHandler.RunAsync(
                    parseResult.GetValue(inputOption)!,
                    parseResult.GetValue(outputOption)!,
                    parseResult.GetValue(seedOption),
                    parseResult.GetValue(countOption),
                    parseResult.GetValue(fractionOption),
                    parseResult.GetValue(stratifyOption),
                    parseResult.GetValue(statsOption)
                )
        );

        return command;
    }
}
