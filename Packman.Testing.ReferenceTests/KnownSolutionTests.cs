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
    [MemberData(nameof(CompleteTestCases))]
    public void TestPackerPacking(TestCaseDescription testCase)
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        cancellation.CancelAfter(HangGuard);

        // Act
        var result = Packer.PackOptimal(
            testCase.Input.Positions,
            testCase.Input.Container,
            cancellationToken: cancellation.Token
        );

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result
            .PackedItemsCount()
            .ShouldBeGreaterThanOrEqualTo(testCase.ExpectedResults.PackedItems);
        baseline.Verify(testCase, result.PackedItemsCount());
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
