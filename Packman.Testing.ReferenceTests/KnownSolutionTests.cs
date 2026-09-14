using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class KnownSolutionTests(PackerBaseline baseline) : IClassFixture<PackerBaseline>
{
    // A guard against a genuine hang, not a time budget. Cancelling PackOptimal throws rather
    // than returning the best result so far, so a breach errors the test instead of lowering the
    // packed count. It must therefore sit far above the slowest case on the slowest machine the
    // suite runs on, or the suite's verdict depends on machine speed and load (packman-bit.3).
    private static readonly TimeSpan HangGuard = TimeSpan.FromMinutes(1);

    [Theory]
    [MemberData(nameof(CompleteTestCasesForEveryGoal))]
    public void TestPackerPacking(TestCaseDescription testCase, PackingGoal goal)
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        cancellation.CancelAfter(HangGuard);

        // Act
        var result = Packer.PackOptimal(
            testCase.Input.Positions,
            testCase.Input.Container,
            options: new PackingOptions { Goal = goal },
            cancellationToken: cancellation.Token
        );

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);

        // The expectations are EB-AFIT's own results (packman-bit.1), and only Quality packs
        // every iteration with EB-AFIT's alignment rule. The faster goals give up a few of these
        // cases for more items elsewhere (packman-bit.7), so for them the baseline is the check.
        if (goal == PackingGoal.Quality)
        {
            result
                .PackedItemsCount()
                .ShouldBeGreaterThanOrEqualTo(testCase.ExpectedResults.PackedItems);
        }

        baseline.Verify(testCase, goal, result.PackedItemsCount());
    }

    [Theory]
    [MemberData(nameof(CompleteTestCases))]
    public void TestLegacyPacking(TestCaseDescription testCase)
    {
        // Act
        var result = LegacyPacker.Pack(testCase.Input.Positions, testCase.Input.Container);

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result
            .PackedItemsCount()
            .ShouldBeGreaterThanOrEqualTo(testCase.ExpectedResults.PackedItems);
    }

    public static TheoryData<TestCaseDescription, PackingGoal> CompleteTestCasesForEveryGoal()
    {
        var theoryData = new TheoryData<TestCaseDescription, PackingGoal>();
        foreach (var testCase in LoadCompleteTestCases())
        {
            foreach (var goal in Enum.GetValues<PackingGoal>())
            {
                theoryData.Add(testCase, goal);
            }
        }
        return theoryData;
    }

    public static TheoryData<TestCaseDescription> CompleteTestCases()
    {
        var theoryData = new TheoryData<TestCaseDescription>();
        foreach (var testCase in LoadCompleteTestCases())
        {
            theoryData.Add(testCase);
        }
        return theoryData;
    }

    internal static IReadOnlyList<TestCaseDescription> LoadCompleteTestCases()
    {
        using var stream = typeof(KnownSolutionTests).Assembly.GetManifestResourceStream(
            "Packman.Testing.ReferenceTests.Data.Complete.json"
        )!;

        return Serialization.DeserializeTestCases(stream);
    }
}
