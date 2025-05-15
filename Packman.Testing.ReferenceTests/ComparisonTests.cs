using System;

namespace Packman.Testing.ReferenceTests;

public class ComparisonTests
{
    [Fact]
    public void UniformBoxesFullVolumeUsage()
    { 
        // Arrange
        var container = new TestContainer(1, 100, 100, 100);
        var item = new TestItem(1, 10, 10, 10);
        var positions = new List<PackablePosition<TestItem>>
        {
            new(item, 1000)
        };

        // Act
        var result = Packer.Pack(positions, [container]).Single();
        var legacyResult = LegacyPacker.Pack(positions, [container]).Single();

        // Assert
        result.TotalItemsCount().ShouldBe(legacyResult.TotalItemsCount()).ShouldBe(1000);
        result.PackedItemsCount().ShouldBe(legacyResult.PackedItemsCount()).ShouldBe(1000);
    }
}
