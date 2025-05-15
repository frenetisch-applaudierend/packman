using Packman.Testing.Data;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class KnownSolutionTests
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
        result.TotalItemsCount().ShouldBe(testCase.ExpectedResults.TotalItems);
        result.PackedItemsCount().ShouldBe(testCase.ExpectedResults.PackedItems);
        //result.ContainerVolumeUtilizationFactor.ShouldBe(testCase.ExpectedResults.ContainerVolumeUtilizationFactor);
        //result.PackedItemsVolumeFactor.ShouldBe(testCase.ExpectedResults.PackedItemsVolumeFactor);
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

file static class ResultExtensions
{
    public static int TotalItemsCount<TId>(this ContainerPackingResult<TId> result) =>
        result.Positions.Sum(p => p.PackedQuantity + p.UnpackedQuantity);

    public static int PackedItemsCount<TId>(this ContainerPackingResult<TId> result) =>
        result.Positions.Sum(p => p.PackedQuantity);
}