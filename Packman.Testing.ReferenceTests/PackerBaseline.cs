using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

/// <summary>
/// The number of items <see cref="Packer.PackOptimal{TItem,TContainer}"/> packs on each corpus case
/// for each <see cref="PackingGoal"/>, as recorded in Data/PackerBaseline.json.
/// </summary>
/// <remarks>
/// <para>
/// The corpus expectations are a floor: Packman must pack at least as many items as the reference
/// implementation, but it packs more on many cases, and a change that gives that surplus back
/// stays above the floor.
/// Only <see cref="PackingGoal.Quality"/> is held to that floor at all. The baseline pins the
/// current count of every goal exactly, so any movement in packing density, up or down, fails
/// the suite until it is accepted by re-recording the baseline, and the accepted movement shows
/// up case by case in the baseline's diff. Each case is one line holding the counts of all goals.
/// </para>
/// <para>
/// To re-record, run the suite with the <c>PACKMAN_UPDATE_BASELINE</c> environment variable set:
/// <code>PACKMAN_UPDATE_BASELINE=1 dotnet test --project Packman.Testing.ReferenceTests</code>
/// The baseline assertion is then skipped, every other assertion still runs, and the counts of the
/// cases that ran are written back to the source file once the test class finishes.
/// </para>
/// </remarks>
public sealed class PackerBaseline : IDisposable
{
    private const string UpdateVariable = "PACKMAN_UPDATE_BASELINE";

    private readonly IReadOnlyDictionary<string, Dictionary<string, int>> recordedCounts = Load();
    private readonly ConcurrentDictionary<(string CaseId, PackingGoal Goal), int> actualCounts =
        new();

    public bool IsUpdating { get; } =
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(UpdateVariable));

    /// <summary>
    /// Asserts <paramref name="packedCount"/> matches the baseline for <paramref name="testCase"/>
    /// packed with <paramref name="goal"/>, or, when re-recording, records it as the new baseline
    /// instead.
    /// </summary>
    public void Verify(TestCaseDescription testCase, PackingGoal goal, int packedCount)
    {
        actualCounts[(testCase.Id, goal)] = packedCount;

        if (IsUpdating)
        {
            return;
        }

        var hasBaseline = TryGetRecordedCount(testCase.Id, goal, out var baselineCount);
        hasBaseline.ShouldBeTrue(
            $"The case has no packed count for {goal} in the baseline; {UpdateHint}"
        );

        var difference = packedCount - baselineCount;
        packedCount.ShouldBe(
            baselineCount,
            $"The case packs {Math.Abs(difference)} {(difference < 0 ? "fewer" : "more")} items "
                + $"for {goal} than the baseline records (reference expectation "
                + $"{testCase.ExpectedResults.PackedItems}). If this change in packing density is "
                + $"intended, {UpdateHint}"
        );
    }

    public void Dispose()
    {
        if (IsUpdating && !actualCounts.IsEmpty)
        {
            Write();
        }
    }

    private static string UpdateHint =>
        $"re-record the baseline with `{UpdateVariable}=1 dotnet test --project "
        + "Packman.Testing.ReferenceTests` and review the diff of Data/PackerBaseline.json.";

    private bool TryGetRecordedCount(string caseId, PackingGoal goal, out int count)
    {
        count = 0;
        return recordedCounts.TryGetValue(caseId, out var counts)
            && counts.TryGetValue(goal.ToString(), out count);
    }

    private static IReadOnlyDictionary<string, Dictionary<string, int>> Load()
    {
        using var stream = typeof(PackerBaseline).Assembly.GetManifestResourceStream(
            "Packman.Testing.ReferenceTests.Data.PackerBaseline.json"
        )!;

        return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, int>>>(stream)
            ?? [];
    }

    private void Write()
    {
        // Counts that were not produced this time, for instance under a test filter, keep their
        // recorded value. Cases follow the corpus order, so the file lines up with Complete.json
        // and cases no longer in the corpus drop out. Each case is written on a single line so
        // that a change to any of its counts is a one-line diff.
        var lines = new List<string>();
        foreach (var testCase in KnownSolutionTests.LoadCompleteTestCases())
        {
            var counts = new List<string>();
            foreach (var goal in Enum.GetValues<PackingGoal>())
            {
                if (
                    actualCounts.TryGetValue((testCase.Id, goal), out var count)
                    || TryGetRecordedCount(testCase.Id, goal, out count)
                )
                {
                    counts.Add($"\"{goal}\": {count}");
                }
            }

            if (counts.Count > 0)
            {
                lines.Add(
                    $"  {JsonSerializer.Serialize(testCase.Id)}: {{ {string.Join(", ", counts)} }}"
                );
            }
        }

        File.WriteAllText(SourcePath(), $"{{\n{string.Join(",\n", lines)}\n}}\n");
    }

    private static string SourcePath([CallerFilePath] string sourceFile = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(sourceFile)!, "Data", "PackerBaseline.json");

        return File.Exists(path)
            ? path
            : throw new FileNotFoundException(
                "Cannot locate the baseline in the source tree to re-record it.",
                path
            );
    }
}
