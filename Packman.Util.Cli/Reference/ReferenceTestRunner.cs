using Packman;
using Packman.Testing;

namespace Packman.Util.Cli.Reference;

public static class ReferenceTestRunner
{
    /// <summary>
    /// Runs the reference test cases and returns the process exit code: 0 when every requested
    /// test case ran or timed out, 1 when the input file or a requested test case is missing.
    /// </summary>
    /// <param name="timeout">
    /// The time Packman may spend packing each test case, or null for no limit. A case that runs
    /// out of time is reported as a timeout and left out of the statistics.
    /// </param>
    /// <param name="cancellationToken">Cancels the whole run, e.g. on Ctrl+C.</param>
    public static async Task<int> ExecuteAsync(
        FileInfo inputFile,
        string[] testCases,
        DetailLevel detailLevel,
        bool compareAll,
        TimeSpan? timeout,
        PackingOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (!inputFile.Exists)
        {
            Console.Error.WriteLine($"Input file '{inputFile.FullName}' does not exist.");
            return 1;
        }

        Console.WriteLine($"Reading reference test data from {inputFile.FullName}");

        Dictionary<string, TestCaseInput> inputsById;
        await using (var stream = inputFile.OpenRead())
        {
            inputsById = Serialization
                .DeserializeTestCases(stream)
                .ToDictionary(testCase => testCase.Id, testCase => testCase.Input);
        }

        if (testCases.Length == 0)
        {
            testCases = inputsById.Keys.Order().ToArray();
        }

        // Check every requested test case before running any, so that a typo fails fast instead
        // of after a long run.
        var missingTestCases = testCases.Where(id => !inputsById.ContainsKey(id)).ToList();
        if (missingTestCases.Count > 0)
        {
            foreach (var testCaseId in missingTestCases)
            {
                Console.Error.WriteLine($"Test case '{testCaseId}' not found in the input file.");
            }
            return 1;
        }

        Console.WriteLine($"Packing with goal {options.Goal}");

        if (compareAll)
        {
            Console.WriteLine("Comparing all algorithms and orientations...");
        }

        if (timeout is { } limit)
        {
            Console.WriteLine($"Using timeout of {limit.TotalSeconds} seconds per test case");
        }

        var stats = new TestStatistics();

        foreach (var (index, testCaseId) in testCases.Index())
        {
            var currentTestNumber = index + 1;

            using var testCaseCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken
            );
            if (timeout is { } testCaseTimeout)
            {
                testCaseCancellation.CancelAfter(testCaseTimeout);
            }

            try
            {
                RunTestCase(
                    testCaseId,
                    inputsById[testCaseId],
                    detailLevel,
                    currentTestNumber,
                    testCases.Length,
                    stats,
                    compareAll,
                    options,
                    testCaseCancellation.Token
                );
            }
            // A cancellation of the whole run propagates; only the per-case timeout is caught.
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                stats.TimedOut += 1;
                Console.WriteLine(
                    $"[{currentTestNumber}/{testCases.Length}] {testCaseId, -15} TIMEOUT after {timeout?.TotalSeconds}s"
                );
            }
        }

        PrintSummaryStatistics(stats);
        return 0;
    }

    private static void RunTestCase(
        string testCaseId,
        TestCaseInput input,
        DetailLevel detailLevel,
        int currentTestNumber,
        int totalTestCases,
        TestStatistics stats,
        bool compareAll,
        PackingOptions options,
        CancellationToken cancellationToken
    )
    {
        // Measure Packman timing
        var packmanStopwatch = System.Diagnostics.Stopwatch.StartNew();
        // PackAll yields no results when no item fits in any orientation; PackOptimal then
        // still reports the nothing-packed result.
        IReadOnlyCollection<PackingResult<TestItem, TestContainer>> packmanResults = compareAll
            ? Packer.PackAll(input.Positions, input.Container, options, cancellationToken)
            : [];
        if (packmanResults.Count == 0)
        {
            packmanResults =
            [
                Packer.PackOptimal(
                    input.Positions,
                    input.Container,
                    options: options,
                    cancellationToken: cancellationToken
                ),
            ];
        }
        var bestPackmanResult = packmanResults
            .OrderByDescending(result => result.PackedItems.Count)
            .First();
        packmanStopwatch.Stop();

        // The legacy packer cannot be cancelled, so a case that ran out of time skips it rather
        // than running it to completion past the timeout.
        cancellationToken.ThrowIfCancellationRequested();

        // Measure Legacy timing
        var legacyStopwatch = System.Diagnostics.Stopwatch.StartNew();
        var legacyResult = LegacyPacker.Pack(input.Positions, input.Container);
        legacyStopwatch.Stop();

        PrintSummaryLine(
            testCaseId: testCaseId,
            packmanResult: bestPackmanResult,
            legacyResult: legacyResult,
            packmanTime: packmanStopwatch.Elapsed,
            legacyTime: legacyStopwatch.Elapsed,
            currentTestNumber: currentTestNumber,
            totalTestCases: totalTestCases,
            stats: stats
        );

        if (detailLevel == DetailLevel.Full)
        {
            Console.WriteLine($"\nResults of running '{testCaseId}' with Packman");
            foreach (
                var result in packmanResults
                    .OrderBy(r => r.ContainerOrientation.Width)
                    .ThenBy(r => r.ContainerOrientation.Height)
                    .ThenBy(r => r.ContainerOrientation.Depth)
                    .ThenBy(r => r.InitialLayerHeight())
            )
            {
                PrintResultDetails(result);
            }

            Console.WriteLine($"\nResult of running '{testCaseId}' with 3DContainerPacking");
            PrintResultDetails(legacyResult);
        }
        else if (detailLevel == DetailLevel.Moderate)
        {
            Console.WriteLine($"\nResult of running '{testCaseId}' with Packman");
            PrintResultDetails(bestPackmanResult);

            Console.WriteLine($"\nResult of running '{testCaseId}' with 3DContainerPacking");
            PrintResultDetails(legacyResult);
        }
    }

    private static void PrintSummaryLine(
        string testCaseId,
        PackingResult<TestItem, TestContainer> packmanResult,
        PackingResult<TestItem, TestContainer> legacyResult,
        TimeSpan packmanTime,
        TimeSpan legacyTime,
        int currentTestNumber,
        int totalTestCases,
        TestStatistics stats
    )
    {
        var packmanCount = packmanResult.PackedItems.Count;
        var legacyCount = legacyResult.PackedItems.Count;

        // Update packing statistics
        stats.PackmanTotal += packmanCount;
        stats.LegacyTotal += legacyCount;

        // Update timing statistics
        stats.PackmanTotalTime += packmanTime;
        stats.LegacyTotalTime += legacyTime;

        string packingIndicator;
        if (packmanCount > legacyCount)
        {
            packingIndicator = "\u001b[32m↑\u001b[0m"; // Green arrow up
            stats.PackmanBetter += 1;
        }
        else if (packmanCount < legacyCount)
        {
            packingIndicator = "\u001b[31m↓\u001b[0m"; // Red arrow down
            stats.PackmanWorse += 1;
        }
        else
        {
            packingIndicator = "\u001b[90m=\u001b[0m"; // Grey equal sign
            stats.PackmanSame += 1;
        }

        string timingIndicator;
        var timingThreshold = TimeSpan.FromMilliseconds(5); // Consider times within 5ms as "same"
        if (packmanTime < legacyTime - timingThreshold)
        {
            timingIndicator = "\u001b[32m+\u001b[0m"; // Green plus (faster)
            stats.PackmanFaster += 1;
        }
        else if (packmanTime > legacyTime + timingThreshold)
        {
            timingIndicator = "\u001b[31m-\u001b[0m"; // Red minus (slower)
            stats.PackmanSlower += 1;
        }
        else
        {
            timingIndicator = "\u001b[90m≈\u001b[0m"; // Grey approximately equal
            stats.PackmanSameSpeed += 1;
        }

        Console.WriteLine(
            $"[{currentTestNumber}/{totalTestCases}] {testCaseId, -15} Items: {packmanCount, 3} vs {legacyCount, 3} {packingIndicator} | Time: {packmanTime.TotalMilliseconds, 6:F1}ms vs {legacyTime.TotalMilliseconds, 6:F1}ms {timingIndicator}"
        );
    }

    private static void PrintSummaryStatistics(TestStatistics stats)
    {
        Console.WriteLine();
        Console.WriteLine("=== SUMMARY ===");

        // Packing efficiency summary
        Console.WriteLine(
            $"Packing Results: {stats.PackmanBetter} better, {stats.PackmanWorse} worse, {stats.PackmanSame} same"
        );

        if (stats.TimedOut > 0)
        {
            Console.WriteLine($"Timed Out: {stats.TimedOut} (not counted above)");
        }

        if (stats.LegacyTotal > 0)
        {
            var packmanPercentage = stats.PackmanTotal * 100.0 / stats.LegacyTotal;
            Console.WriteLine($"Items Packed (Packman vs Legacy): {packmanPercentage:F1}%");
        }

        Console.WriteLine();

        // Timing performance summary
        Console.WriteLine(
            $"Timing Results: {stats.PackmanFaster} faster, {stats.PackmanSlower} slower, {stats.PackmanSameSpeed} similar"
        );

        var packmanTotalMs = stats.PackmanTotalTime.TotalMilliseconds;
        var legacyTotalMs = stats.LegacyTotalTime.TotalMilliseconds;

        Console.WriteLine(
            $"Total Time - Packman: {packmanTotalMs:F1}ms, Legacy: {legacyTotalMs:F1}ms"
        );

        if (legacyTotalMs > 0)
        {
            var speedImprovement = ((legacyTotalMs - packmanTotalMs) / legacyTotalMs) * 100;
            if (speedImprovement > 0)
            {
                Console.WriteLine(
                    $"Performance Improvement: \u001b[32m{speedImprovement:F1}% faster\u001b[0m"
                );
            }
            else if (speedImprovement < 0)
            {
                Console.WriteLine(
                    $"Performance Change: \u001b[31m{Math.Abs(speedImprovement):F1}% slower\u001b[0m"
                );
            }
            else
            {
                Console.WriteLine("Performance Change: Same speed");
            }
        }

        // Calculate average times per test case
        var totalTests = stats.PackmanBetter + stats.PackmanWorse + stats.PackmanSame;
        if (totalTests > 0)
        {
            var avgPackmanMs = packmanTotalMs / totalTests;
            var avgLegacyMs = legacyTotalMs / totalTests;
            Console.WriteLine(
                $"Average Time per Test - Packman: {avgPackmanMs:F1}ms, Legacy: {avgLegacyMs:F1}ms"
            );
        }
    }

    private static void PrintResultDetails(PackingResult<TestItem, TestContainer> result)
    {
        var containerOrientation =
            result.ContainerOrientation != default ? result.ContainerOrientation.ToDisplayString()
            : result.PackedItems.Count > 0
                ? $"{EstimateContainerOrientation(result).ToDisplayString()} (estimated)"
            : "unknown";

        Console.WriteLine(
            $"Packed {result.PackedItems.Count} items into container with orientation {containerOrientation}"
        );

        var orderedItems = result
            .PackedItems.OrderBy(item => item.Location.Y)
            .ThenBy(item => item.Location.Z)
            .ThenBy(item => item.Location.X)
            .ToList();

        if (result.InitialLayerHeight() is { } initialLayerHeight)
        {
            Console.WriteLine($"Initial layer height: {initialLayerHeight}");
        }

        foreach (var (index, packedItem) in orderedItems.Select((item, index) => (index, item)))
        {
            Console.WriteLine(
                $"- [{index + 1}] Packed Item {packedItem.Item.Id} at location {packedItem.Location.ToDisplayString()} with orientation {packedItem.Orientation.ToDisplayString()}"
            );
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
    /// <summary>
    /// The height of the item packed at the container's origin, or null when nothing is packed there.
    /// </summary>
    public static Length? InitialLayerHeight(this PackingResult<TestItem, TestContainer> result)
    {
        return result
            .PackedItems.Where(item => item.Location == Location.Zero)
            .Select(item => (Length?)item.Orientation.Height)
            .SingleOrDefault();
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
