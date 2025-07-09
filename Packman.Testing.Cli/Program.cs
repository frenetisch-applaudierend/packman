using System.CommandLine;
using Packman.Testing.Cli;

var inputFileArgument = new Argument<FileInfo>(
    "inputfile",
    "The path to the input file containing the package list."
);

var testCasesOption = new Option<string[]>(
    aliases: ["--test-case", "-t"],
    description: "The test case(s) to run",
    getDefaultValue: () => []
);

var printItemsOption = new Option<bool>(
    aliases: ["--print-items", "-p"],
    description: "Print the packed items' positions and orientations.",
    getDefaultValue: () => true
);

var printAllResultsOption = new Option<bool>(
    aliases: ["--print-all", "-a"],
    description: "Print all results, including suboptimal choices.",
    getDefaultValue: () => false
);

var rootCommand = new RootCommand
{
    inputFileArgument,
    testCasesOption,
    printItemsOption,
    printAllResultsOption,
};

rootCommand.SetHandler(
    TestRunner.ExecuteAsync,
    inputFileArgument,
    testCasesOption,
    printItemsOption,
    printAllResultsOption
);

await rootCommand.InvokeAsync(args);
