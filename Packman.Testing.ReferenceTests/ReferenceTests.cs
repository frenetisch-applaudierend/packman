using Packman.Testing.Data;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class ReferenceTests
{
    [Theory]
    [MemberData(nameof(GetTestCases))]
    public void TestEbAfitPacking(TestCaseDescription testCase)
    {
        // Arrange
        var packer = new EbAfitPacking();

        // Act
        var result = packer.Pack(testCase.Positions, [testCase.Container]).Single();

        // Assert
        result.TotalItems.ShouldBe(testCase.ExpectedResults.TotalItems);
        result.PackedItems.ShouldBe(testCase.ExpectedResults.PackedItems);
        result.ContainerVolumeUtilizationFactor.ShouldBe(testCase.ExpectedResults.ContainerVolumeUtilizationFactor);
        result.PackedItemsVolumeFactor.ShouldBe(testCase.ExpectedResults.PackedItemsVolumeFactor);
    }
    
    [Theory]
    [MemberData(nameof(GetTestCases))]
    public void TestLegacyPacking(TestCaseDescription testCase)
    {
        // Arrange
        var packer = new LegacyPacking();

        // Act
        var result = packer.Pack(testCase.Positions, [testCase.Container]).Single();

        // Assert
        result.TotalItems.ShouldBe(testCase.ExpectedResults.TotalItems);
        result.PackedItems.ShouldBe(testCase.ExpectedResults.PackedItems);
        result.ContainerVolumeUtilizationFactor.ShouldBe(testCase.ExpectedResults.ContainerVolumeUtilizationFactor);
        result.PackedItemsVolumeFactor.ShouldBe(testCase.ExpectedResults.PackedItemsVolumeFactor);
    }

    public static IEnumerable<object[]> GetTestCases()
    {
        var testCases = DataSets.GetTestCases();
        return testCases.Select(testCase => new object[] { testCase });
    }
}
