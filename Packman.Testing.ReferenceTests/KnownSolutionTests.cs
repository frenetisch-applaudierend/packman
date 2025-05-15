using Packman.Testing.Data;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class KnownSolutionTests
{
    [Theory]
    [MemberData(nameof(GetTestCases))]
    public void TestEbAfitPacking(TestCaseDescription testCase)
    {
        // Act
        var result = Packer.Pack(testCase.Positions, [testCase.Container]).Single();

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result.PackedItemsCount().ShouldBe(testCase.ExpectedResults.PackedItems);
        //result.ContainerVolumeUtilizationFactor.ShouldBe(testCase.ExpectedResults.ContainerVolumeUtilizationFactor);
        //result.PackedItemsVolumeFactor.ShouldBe(testCase.ExpectedResults.PackedItemsVolumeFactor);
    }

    [Theory]
    [MemberData(nameof(GetTestCases))]
    public void TestLegacyPacking(TestCaseDescription testCase)
    {
        // Act
        var result = LegacyPacker.Pack(testCase.Positions, [testCase.Container]).Single();

        // Assert
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result.PackedItemsCount().ShouldBe(testCase.ExpectedResults.PackedItems);
        //result.ContainerVolumeUtilizationFactor().ShouldBe(testCase.ExpectedResults.ContainerVolumeUtilizationFactor);
        //result.PackedItemsVolumeFactor().ShouldBe(testCase.ExpectedResults.PackedItemsVolumeFactor);
    }

    public static IEnumerable<object[]> GetTestCases()
    {
        var testCases = DataSets.GetTestCases();
        return testCases.Select(testCase => new object[] { testCase });
    }
}
