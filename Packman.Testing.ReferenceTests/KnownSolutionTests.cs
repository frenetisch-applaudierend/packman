using Packman.Testing.Data;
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
        var result = Packer.Pack(
            testCase.Positions,
            testCase.Container,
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
        var result = LegacyPacker.Pack(testCase.Positions, [testCase.Container]).Single();

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result
            .PackedItemsCount()
            .ShouldBeGreaterThanOrEqualTo(testCase.ExpectedResults.PackedItems);
    }

    public static IEnumerable<object[]> CompleteTestCases()
    {
        using var stream = typeof(KnownSolutionTests).Assembly.GetManifestResourceStream(
            "Packman.Testing.ReferenceTests.Data.Complete.json"
        )!;

        var testCases = TestCaseDescription.LoadFromStream(stream);
        return testCases.Select(testCase => new object[] { testCase }).Take(20);
    }
}
