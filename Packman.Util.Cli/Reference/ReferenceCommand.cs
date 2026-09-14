using System.CommandLine;

namespace Packman.Util.Cli.Reference;

public static class ReferenceCommand
{
    public static Command Create()
    {
        var inputFileArgument = new Argument<FileInfo>("inputfile")
        {
            Description = "The path to the input file containing the reference test data.",
        };

        var testCasesOption = new Option<string[]>("--test-case", "-t")
        {
            Description = "The test case(s) to run",
            DefaultValueFactory = _ => [],
        };

        var detailOption = new Option<DetailLevel>("--detail", "-d")
        {
            Description = "Detail level: summary (default), moderate, or full",
            DefaultValueFactory = _ => DetailLevel.Summary,
        };

        var compareAllOption = new Option<bool>("--compare-all")
        {
            Description = "Compare all available algorithms and orientations",
        };

        var timeoutOption = new Option<int>("--timeout")
        {
            Description = "Timeout in seconds for each test case (0 = no timeout)",
        };

        var goalOption = new Option<PackingGoal>("--goal", "-g")
        {
            Description = "What the packing search favours",
            DefaultValueFactory = _ => PackingOptions.Default.Goal,
        };

        var referenceCommand = new Command("reference", "Work with reference test data files")
        {
            inputFileArgument,
            testCasesOption,
            detailOption,
            compareAllOption,
            timeoutOption,
            goalOption,
        };

        referenceCommand.SetAction(
            (parseResult, cancellationToken) =>
                ReferenceTestRunner.ExecuteAsync(
                    parseResult.GetValue(inputFileArgument)!,
                    parseResult.GetValue(testCasesOption)!,
                    parseResult.GetValue(detailOption),
                    parseResult.GetValue(compareAllOption),
                    parseResult.GetValue(timeoutOption),
                    new PackingOptions { Goal = parseResult.GetValue(goalOption) }
                )
        );

        return referenceCommand;
    }
}
