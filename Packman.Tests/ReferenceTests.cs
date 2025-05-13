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
        Assert.Equal(testCase.ExpectedResults.TotalItems, result.TotalItems);
        Assert.Equal(testCase.ExpectedResults.PackedItems, result.PackedItems);
        Assert.Equal(testCase.ExpectedResults.ContainerVolumeUtilizationFactor, result.ContainerVolumeUtilizationFactor);
        Assert.Equal(testCase.ExpectedResults.PackedItemsVolumeFactor, result.PackedItemsVolumeFactor);
    }

    public static IEnumerable<object[]> GetTestCases()
    {
        var testCases = DataSets.GetTestCases();
        return testCases.Select(testCase => new object[] { testCase });
    }
}
