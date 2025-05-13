using Packman.TestData;

namespace Packman.Tests;

public class ReferenceTests
{
    [Theory]
    [MemberData(nameof(GetTestCases))]
    public void TestPackingItems(TestCaseDescription testCase)
    {
        // Arrange
        var packer = new EbAfitPacking();

        // Act
        var result = packer.Pack(testCase.Positions, [testCase.Container]).Single();

        // Assert
        Assert.Equal(testCase.ExpectedResult.TotalItems, result.TotalItems);
        Assert.Equal(testCase.ExpectedResult.PackedItems, result.PackedItems);
        Assert.Equal(testCase.ExpectedResult.ContainerVolumeUtilizationFactor, result.ContainerVolumeUtilizationFactor);
        Assert.Equal(testCase.ExpectedResult.PackedItemsVolumeFactor, result.PackedItemsVolumeFactor);
    }

    public static IEnumerable<object[]> GetTestCases()
    {
        var testCases = DataSets.GetTestCases();
        return testCases.Select(testCase => new object[] { testCase });
    }
}
