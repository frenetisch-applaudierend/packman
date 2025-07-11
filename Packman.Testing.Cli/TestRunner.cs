using Packman;
using Packman.Testing;

namespace Packman.Testing.Cli;

public static class TestRunner
{
    public static async Task ExecuteAsync(
        FileInfo inputFile,
        string[] testCases,
        DetailLevel detailLevel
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

        var currentTestNumber = 0;
        var totalTestCases = testCases.Length;
        var stats = new TestStatistics();

        foreach (var testCaseId in testCases)
        {
            if (!inputsById.TryGetValue(testCaseId, out var input))
            {
                Console.Error.WriteLine($"Test case '{testCaseId}' not found in the input file.");
                continue;
            }

            currentTestNumber += 1;
            RunTestCase(testCaseId, input, detailLevel, currentTestNumber, totalTestCases, stats);
        }

        if (detailLevel == DetailLevel.Summary)
        {
            PrintSummaryStatistics(stats);
        }
    }

    private static void RunTestCase(
        string testCaseId,
        TestCaseInput input,
        DetailLevel detailLevel,
        int currentTestNumber,
        int totalTestCases,
        TestStatistics stats
    )
    {
        if (detailLevel == DetailLevel.Summary)
        {
            var packmanResult = Packer.PackOptimal(input.Positions, input.Container);
            var legacyResult = LegacyPacker.Pack(input.Positions, input.Container);
            PrintSummaryResult(
                testCaseId,
                packmanResult,
                legacyResult,
                currentTestNumber,
                totalTestCases,
                stats
            );
        }
        else
        {
            Console.WriteLine($"Running test case '{testCaseId}' with Packman");
            if (detailLevel == DetailLevel.Full)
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
                    PrintResult(result, detailLevel);
                }
            }
            else
            {
                var result = Packer.PackOptimal(input.Positions, input.Container);
                PrintResult(result, detailLevel);
            }

            Console.WriteLine($"Running test case '{testCaseId}' with 3DContainerPacking");
            var legacyResult = LegacyPacker.Pack(input.Positions, input.Container);
            PrintResult(legacyResult, detailLevel);
        }
    }

    private static void PrintSummaryResult(
        string testCaseId,
        PackingResult<TestItem, TestContainer> packmanResult,
        PackingResult<TestItem, TestContainer> legacyResult,
        int currentTestNumber,
        int totalTestCases,
        TestStatistics stats
    )
    {
        var packmanCount = packmanResult.PackedItems.Count;
        var legacyCount = legacyResult.PackedItems.Count;

        // Update statistics
        stats.PackmanTotal += packmanCount;
        stats.LegacyTotal += legacyCount;

        string indicator;
        if (packmanCount > legacyCount)
        {
            indicator = "\u001b[32m↑\u001b[0m"; // Green arrow up
            stats.PackmanBetter += 1;
        }
        else if (packmanCount < legacyCount)
        {
            indicator = "\u001b[31m↓\u001b[0m"; // Red arrow down
            stats.PackmanWorse += 1;
        }
        else
        {
            indicator = "\u001b[90m=\u001b[0m"; // Grey equal sign
            stats.PackmanSame += 1;
        }

        Console.WriteLine(
            $"[{currentTestNumber}/{totalTestCases}] {testCaseId, -15} Packman {packmanCount, 3}, Legacy {legacyCount, 3} {indicator}"
        );
    }

    private static void PrintSummaryStatistics(TestStatistics stats)
    {
        var totalTests = stats.PackmanBetter + stats.PackmanWorse + stats.PackmanSame;
        var totalItems = stats.PackmanTotal + stats.LegacyTotal;

        Console.WriteLine();
        Console.WriteLine("=== SUMMARY ===");
        Console.WriteLine(
            $"Test Results: {stats.PackmanBetter} better, {stats.PackmanWorse} worse, {stats.PackmanSame} same"
        );

        if (stats.LegacyTotal > 0)
        {
            var packmanPercentage = (stats.PackmanTotal * 100.0) / stats.LegacyTotal;
            Console.WriteLine($"Items Packed (Packman vs Legacy): {packmanPercentage:F1}%");
        }
    }

    private static void PrintResult(
        PackingResult<TestItem, TestContainer> result,
        DetailLevel detailLevel
    )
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

        if (detailLevel != DetailLevel.Summary)
        {
            Console.WriteLine($"Initial layer height: {orderedItems[0].Orientation.Height}");
        }

        if (detailLevel == DetailLevel.Detail)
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

    private static Dimensions EstimateContainerOrientation(
        PackingResult<TestItem, TestContainer> result
    )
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
