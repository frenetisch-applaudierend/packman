using System.CommandLine;
using Packman;
using Packman.Testing;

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
    ExecuteAsync,
    inputFileArgument,
    testCasesOption,
    printItemsOption,
    printAllResultsOption
);

await rootCommand.InvokeAsync(args);

static async Task ExecuteAsync(
    FileInfo inputFile,
    string[] testCases,
    bool printItems,
    bool printAllResults
)
{
    if (!inputFile.Exists)
    {
        Console.Error.WriteLine($"Input file '{inputFile.FullName}' does not exist.");
        return;
    }

    // Here you would typically read the input file and process it.
    // For demonstration, we will just print the file name.
    Console.WriteLine($"Reading test data from {inputFile.FullName}");

    await using var stream = inputFile.OpenRead();
    var inputsById = Serialization
        .DeserializeTestCases(stream)
        .ToDictionary(testCase => testCase.Id, testCase => testCase.Input);

    if (testCases.Length == 0)
    {
        Console.Error.WriteLine("No test cases provided.");
        return;
    }

    foreach (var testCaseId in testCases)
    {
        if (!inputsById.TryGetValue(testCaseId, out var input))
        {
            Console.Error.WriteLine($"Test case '{testCaseId}' not found in the input file.");
            continue;
        }

        Console.WriteLine($"Running test case '{testCaseId}' with Packman");
        if (printAllResults)
        {
            var results = Packer
                .PackAll(input.Positions, input.Container)
                .OrderBy(result => result.PackedItems.Count);

            foreach (var result in results)
            {
                PrintResult(result, printItems);
            }
        }
        else
        {
            var result = Packer.PackOptimal(input.Positions, input.Container);
            PrintResult(result, printItems);
        }

        Console.WriteLine($"Running test case '{testCaseId}' with 3DContainerPacking");
        var legacyResult = LegacyPacker.Pack(input.Positions, input.Container);
        PrintResult(legacyResult, printItems);
    }
}

static void PrintResult(PackingResult<TestItem, TestContainer> result, bool showPositions)
{
    var containerOrientation = result.ContainerOrientation == default
        ? $"{EstimateContainerOrientation(result)} (estimated)"
        : result.ContainerOrientation.ToString();

    Console.WriteLine(
        $"Packed {result.PackedItems.Count} items into container with orientation {containerOrientation}"
    );

    var orderedItems = result
        .PackedItems.OrderBy(item => item.Location.Y)
        .ThenBy(item => item.Location.Z)
        .ThenBy(item => item.Location.X)
        .ToList();

    Console.WriteLine($"Initial layer height: {orderedItems[0].Orientation.Height}");

    if (showPositions)
    {
        foreach (var (index, packedItem) in orderedItems.Index())
        {
            Console.WriteLine(
                $"- [{index + 1}] Packed Item {packedItem.Item.Id} at location {packedItem.Location} with orientation {packedItem.Orientation}"
            );
        }
    }

    Console.WriteLine();
}

static Dimensions EstimateContainerOrientation(PackingResult<TestItem, TestContainer> result)
{
    var maxXDimension = result.PackedItems.Select(item => item.Location.X + item.Orientation.Width).Max();
    var maxYDimension = result.PackedItems.Select(item => item.Location.Y + item.Orientation.Height).Max();
    var maxZDimension = result.PackedItems.Select(item => item.Location.Z + item.Orientation.Depth).Max();

    return new Dimensions(
        Width: maxXDimension,
        Height: maxXDimension,
        Depth: maxZDimension
    );
}