using System;
using Packman.Testing.Data;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class ComparisonTests
{
    [Fact]
    public void UniformBoxesFullVolumeUsage()
    {
        // // Arrange
        var container = new TestContainer(
            1,
            new Dimensions(
                Length.FromMillimeters(100),
                Length.FromMillimeters(100),
                Length.FromMillimeters(100)
            )
        );
        var item = new TestItem(
            1,
            new Dimensions(
                Length.FromMillimeters(10),
                Length.FromMillimeters(10),
                Length.FromMillimeters(10)
            )
        );
        var positions = new List<PackablePosition<TestItem>> { new(item, 1000) };

        // // Act
        var result = Packer.Pack(positions, [container]).Single();
        var legacyResult = LegacyPacker.Pack(positions, [container]).Single();

        // // Assert
        result.TotalItemsCount().ShouldBe(legacyResult.TotalItemsCount());
        result.PackedItemsCount().ShouldBe(legacyResult.PackedItemsCount());
    }
}
