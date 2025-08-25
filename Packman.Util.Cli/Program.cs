using System.CommandLine;
using Packman.Util.Cli.Reference;

var rootCommand = new RootCommand("Packman CLI utilities for testing and analysis")
{
    ReferenceCommand.Create(),
};

await rootCommand.InvokeAsync(args);
