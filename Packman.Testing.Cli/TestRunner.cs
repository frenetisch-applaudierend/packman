using Packman;
using Packman.Testing;

namespace Packman.Testing.Cli;

public static class TestRunner
{
    public static async Task ExecuteAsync(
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

        Console.WriteLine($"Reading test data from {inputFile.FullName}");

        await using var stream = inputFile.OpenRead();
        var inputsById = Serialization
            .DeserializeTestCases(stream)
            .ToDictionary(testCase => testCase.Id, testCase => testCase.Input);

        if (testCases.Length == 0)
        {
            testCases = inputsById.Keys.Order().ToArray();
        }

        foreach (var testCaseId in testCases)
        {
            if (!inputsById.TryGetValue(testCaseId, out var input))
            {
                Console.Error.WriteLine($"Test case '{testCaseId}' not found in the input file.");
                continue;
            }

            RunTestCase(testCaseId, input, printItems, printAllResults);
        }
    }

    private static void RunTestCase(
        string testCaseId,
        TestCaseInput input,
        bool printItems,
        bool printAllResults
    )
    {
        Console.WriteLine($"Running test case '{testCaseId}' with Packman");
        if (printAllResults)
        {
            var results = Packer
                .PackAll(input.Positions, input.Container)
                .OrderBy(result => result.PackedItems.Count);

            foreach (
                var result in results
                    .OrderBy(r => r.ContainerOrientation.Width)
                    .ThenBy(r => r.ContainerOrientation.Height)
                    .ThenBy(r => r.ContainerOrientation.Depth)
                    .ThenBy(r => r.InitialLayerHeight())
            )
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

    private static void PrintResult(PackingResult<TestItem, TestContainer> result, bool showPositions)
    {
        var containerOrientation =
            result.ContainerOrientation == default
                ? $"{EstimateContainerOrientation(result).ToDisplayString()} (estimated)"
                : result.ContainerOrientation.ToDisplayString();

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
                    $"- [{index + 1}] Packed Item {packedItem.Item.Id} at location {packedItem.Location.ToDisplayString()} with orientation {packedItem.Orientation.ToDisplayString()}"
                );
            }
        }

        Console.WriteLine();
    }

    private static Dimensions EstimateContainerOrientation(PackingResult<TestItem, TestContainer> result)
    {
        var packedItems = result.PackedItems;

        return new Dimensions(
            Width: packedItems.Max(item => item.Location.X + item.Orientation.Width),
            Height: packedItems.Max(item => item.Location.Y + item.Orientation.Height),
            Depth: packedItems.Max(item => item.Location.Z + item.Orientation.Depth)
        );
    }
}

public static class ResultExtensions
{
    public static Length InitialLayerHeight(this PackingResult<TestItem, TestContainer> result)
    {
        return result.PackedItems.Single(item => item.Location == Location.Zero).Orientation.Height;
    }
}

public static class DisplayExtensions
{
    public static string ToDisplayString(this Dimensions dimensions)
    {
        return $"{dimensions.Width}x{dimensions.Height}x{dimensions.Depth}";
    }

    public static string ToDisplayString(this Location location)
    {
        return $"({location.X}, {location.Y}, {location.Z})";
    }
}