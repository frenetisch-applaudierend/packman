using System.CommandLine;

var inputFileArgument = new Argument<FileInfo>(
    "inputfile",
    "The path to the input file containing the package list."
);

var rootCommand = new RootCommand { inputFileArgument };
rootCommand.SetHandler(ExecuteAsync, inputFileArgument);
await rootCommand.InvokeAsync(args);

static async Task ExecuteAsync(FileInfo inputFile)
{
    if (!inputFile.Exists)
    {
        Console.Error.WriteLine($"Input file '{inputFile.FullName}' does not exist.");
        return;
    }

    // Here you would typically read the input file and process it.
    // For demonstration, we will just print the file name.
    Console.WriteLine($"Processing input file: {inputFile.FullName}");

    await Task.Yield(); // Simulate async work
}
