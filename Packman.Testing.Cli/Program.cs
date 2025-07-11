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

var detailOption = new Option<DetailLevel>(
    aliases: ["--detail", "-d"],
    description: "Detail level: summary (default), moderate, or full",
    getDefaultValue: () => DetailLevel.Summary
);

var rootCommand = new RootCommand { inputFileArgument, testCasesOption, detailOption };

rootCommand.SetHandler(TestRunner.ExecuteAsync, inputFileArgument, testCasesOption, detailOption);

await rootCommand.InvokeAsync(args);
