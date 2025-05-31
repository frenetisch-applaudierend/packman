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
        var result = LegacyPacker
            .Pack(testCase.Input.Positions, [testCase.Input.Container])
            .Single();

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

        var testCases = Serialization.DeserializeTestCases(stream);
        return testCases.Select(testCase => new object[] { testCase });
    }
}
