using System.CommandLine;
using Packman.Util.Cli.Orders;
using Packman.Util.Cli.ORLibrary;
using Packman.Util.Cli.Reference;

var rootCommand = new RootCommand("Packman CLI utilities for testing and analysis")
{
    ReferenceCommand.Create(),
    ORLibraryCommand.Create(),
    OrdersCommand.Create(),
};

return await rootCommand.Parse(args).InvokeAsync();
