using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class KnownSolutionTests
{
    [Theory]
    [MemberData(nameof(CompleteTestCases))]
    public void TestPackerPacking(TestCaseDescription testCase)
    {
        var cancellationToken = new CancellationTokenSource(TimeSpan.FromMilliseconds(500)).Token;

        // Act
        var result = Packer.PackOptimal(
            testCase.Input.Positions,
            testCase.Input.Container,
            cancellationToken: cancellationToken
        );

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result
            .PackedItemsCount()
            .ShouldBeGreaterThanOrEqualTo(testCase.ExpectedResults.PackedItems);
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
        using var stream = typeof(KnownSolutionTests).Assembly.GetManifestResourceStream(
            "Packman.Testing.ReferenceTests.Data.Complete.json"
        )!;

        var testCases = Serialization.DeserializeTestCases(stream);
        var theoryData = new TheoryData<TestCaseDescription>();
        foreach (var testCase in testCases)
        {
            theoryData.Add(testCase);
        }
        return theoryData;
    }
}
