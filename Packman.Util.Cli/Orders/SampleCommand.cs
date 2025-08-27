using System.CommandLine;

namespace Packman.Util.Cli.Orders;

public static class SampleCommand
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

        var outputOption = new Option<string>(
            name: "--output",
            description: "Output path or '-' for stdout",
            getDefaultValue: () => "-"
        );

        var countOption = new Option<int?>(
            name: "--count",
            description: "Exact number of orders to sample (mutually exclusive with --fraction)"
        );

        var fractionOption = new Option<double?>(
            name: "--fraction",
            description: "Fraction (0..1] of orders to sample (mutually exclusive with --count)"
        );

        var seedOption = new Option<int>(
            name: "--seed",
            description: "Random seed for deterministic sampling",
            getDefaultValue: () => 1337
        );

        var stratifyOption = new Option<string?>(
            name: "--stratify-by",
            description: "Optional stratification: items|item-volume"
        );

        var command = new Command("sample", "Extract a representative subset of orders")
        {
            inputOption,
            outputOption,
            countOption,
            fractionOption,
            seedOption,
            stratifyOption,
        };

        command.SetHandler(
            async (
                FileInfo input,
                string output,
                int seed,
                int? count,
                double? fraction,
                string? stratify
            ) =>
            {
                await OrdersSample.RunAsync(input, output, seed, count, fraction, stratify);
            },
            inputOption,
            outputOption,
            seedOption,
            countOption,
            fractionOption,
            stratifyOption
        );

        return command;
    }
}
