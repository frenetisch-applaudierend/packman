using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

/// <summary>
/// The number of items <see cref="Packer.PackOptimal{TItem,TContainer}"/> packs on each corpus case,
/// as recorded in Data/PackerBaseline.json.
/// </summary>
/// <remarks>
/// <para>
/// The corpus expectations are a floor: Packman must pack at least as many items as EB-AFIT, but
/// it packs more on many cases, and a change that gives that surplus back stays above the floor.
/// The baseline pins the current count exactly, so any movement in packing density, up or down,
/// fails the suite until it is accepted by re-recording the baseline, and the accepted movement
/// shows up case by case in the baseline's diff (packman-bit.8).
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

    private readonly IReadOnlyDictionary<string, int> recordedCounts = Load();
    private readonly ConcurrentDictionary<string, int> actualCounts = new();

    public bool IsUpdating { get; } =
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(UpdateVariable));

    /// <summary>
    /// Asserts <paramref name="packedCount"/> matches the baseline for <paramref name="testCase"/>,
    /// or, when re-recording, records it as the new baseline instead.
    /// </summary>
    public void Verify(TestCaseDescription testCase, int packedCount)
    {
        actualCounts[testCase.Id] = packedCount;

        if (IsUpdating)
        {
            return;
        }

        recordedCounts.ShouldContainKey(
            testCase.Id,
            $"The case has no packed count in the baseline; {UpdateHint}"
        );

        var baselineCount = recordedCounts[testCase.Id];
        var difference = packedCount - baselineCount;
        packedCount.ShouldBe(
            baselineCount,
            $"The case packs {Math.Abs(difference)} {(difference < 0 ? "fewer" : "more")} items "
                + $"than the baseline records (reference expectation "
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

    private static IReadOnlyDictionary<string, int> Load()
    {
        using var stream = typeof(PackerBaseline).Assembly.GetManifestResourceStream(
            "Packman.Testing.ReferenceTests.Data.PackerBaseline.json"
        )!;

        return JsonSerializer.Deserialize<Dictionary<string, int>>(stream) ?? [];
    }

    private void Write()
    {
        // Cases that did not run this time, for instance under a test filter, keep their recorded
        // count. Entries follow the corpus order, so the file lines up with Complete.json and
        // cases no longer in the corpus drop out.
        var path = SourcePath();
        using var stream = File.Create(path);
        using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true });

        writer.WriteStartObject();
        foreach (var testCase in KnownSolutionTests.LoadCompleteTestCases())
        {
            if (
                actualCounts.TryGetValue(testCase.Id, out var count)
                || recordedCounts.TryGetValue(testCase.Id, out count)
            )
            {
                writer.WriteNumber(testCase.Id, count);
            }
        }
        writer.WriteEndObject();
        writer.Flush();

        stream.Write("\n"u8);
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
