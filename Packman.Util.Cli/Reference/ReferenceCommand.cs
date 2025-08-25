using System.CommandLine;

namespace Packman.Util.Cli.Reference;

public static class ReferenceCommand
{
    public static Command Create()
    {
        var inputFileArgument = new Argument<FileInfo>(
            "inputfile",
            "The path to the input file containing the reference test data."
        );

        var testCasesOption = new Option<string[]>(
            aliases: ["--test-case", "-t"],
            description: "The test case(s) to run",
            getDefaultValue: () => []
        );

        var detailOption = new Option<DetailLevel>(
            aliases: ["--detail", "-d"],
            description: "Detail level: summary (default), moderate, or full",
            getDefaultValue: () => DetailLevel.Summary
        );

        var compareAllOption = new Option<bool>(
            aliases: ["--compare-all"],
            description: "Compare all available algorithms and orientations",
            getDefaultValue: () => false
        );

        var timeoutOption = new Option<int>(
            aliases: ["--timeout"],
            description: "Timeout in seconds for each test case (0 = no timeout)",
            getDefaultValue: () => 0
        );

        var referenceCommand = new Command("reference", "Work with reference test data files")
        {
            inputFileArgument,
            testCasesOption,
            detailOption,
            compareAllOption,
            timeoutOption,
        };

        referenceCommand.SetHandler(
            ReferenceTestRunner.ExecuteAsync,
            inputFileArgument,
            testCasesOption,
            detailOption,
            compareAllOption,
            timeoutOption
        );

        return referenceCommand;
    }
}
