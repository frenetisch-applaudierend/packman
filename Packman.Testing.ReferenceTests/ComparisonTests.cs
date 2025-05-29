using System;
using System.Diagnostics;
using Packman.Testing.Data;
using Shouldly;

namespace Packman.Testing.ReferenceTests;

public class ComparisonTests
{
    [Fact]
    public void UniformBoxesFullVolumeUsage()
    {
        var positions = new List<PackablePosition<TestItem>>
        {
            new(
                Item: new TestItem(
                    Id: 1,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(10),
                        Length.FromMillimeters(10),
                        Length.FromMillimeters(10)
                    )
                ),
                Quantity: 1000
            ),
        };

        var container = new TestContainer(
            Id: 1,
            Dimensions: new Dimensions(
                Length.FromMillimeters(100),
                Length.FromMillimeters(100),
                Length.FromMillimeters(100)
            )
        );

        Compare(positions, container);
    }

    [Fact]
    public void FromReference_1_2502505_1()
    {
        // Arrange
        var positions = new List<PackablePosition<TestItem>>
        {
            new(
                Item: new TestItem(
                    Id: 1,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(108),
                        Length.FromMillimeters(76),
                        Length.FromMillimeters(30)
                    )
                ),
                Quantity: 40
            ),
            new(
                Item: new TestItem(
                    Id: 2,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(110),
                        Length.FromMillimeters(43),
                        Length.FromMillimeters(25)
                    )
                ),
                Quantity: 33
            ),
            new(
                Item: new TestItem(
                    Id: 3,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(92),
                        Length.FromMillimeters(81),
                        Length.FromMillimeters(55)
                    )
                ),
                Quantity: 39
            ),
        };

        var container = new TestContainer(
            Id: 1,
            Dimensions: new Dimensions(
                Length.FromMillimeters(587),
                Length.FromMillimeters(233),
                Length.FromMillimeters(220)
            )
        );

        Compare(positions, container);
    }

    [Fact]
    public void FromReference_3_2502705_1()
    {
        // Arrange
        var positions = new List<PackablePosition<TestItem>>
        {
            new(
                Item: new TestItem(
                    Id: 1,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(97),
                        Length.FromMillimeters(81),
                        Length.FromMillimeters(27)
                    )
                ),
                Quantity: 41
            ),
            new(
                Item: new TestItem(
                    Id: 2,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(102),
                        Length.FromMillimeters(78),
                        Length.FromMillimeters(39)
                    )
                ),
                Quantity: 42
            ),
            new(
                Item: new TestItem(
                    Id: 3,
                    Dimensions: new Dimensions(
                        Length.FromMillimeters(113),
                        Length.FromMillimeters(46),
                        Length.FromMillimeters(36)
                    )
                ),
                Quantity: 44
            ),
        };

        var container = new TestContainer(
            Id: 1,
            Dimensions: new Dimensions(
                Length.FromMillimeters(587),
                Length.FromMillimeters(233),
                Length.FromMillimeters(220)
            )
        );

        Compare(positions, container);
    }

    private static void Compare(
        IReadOnlyCollection<PackablePosition<TestItem>> positions,
        TestContainer container
    )
    {
        var result = Packer.Pack(positions, container);
        var legacyResult = LegacyPacker.Pack(positions, [container]).Single();

        result.PackedItems.ShouldNotBeOverlapping();

        result.TotalItemsCount().ShouldBe(legacyResult.TotalItemsCount());
        result.PackedItemsCount().ShouldBeGreaterThanOrEqualTo(legacyResult.PackedItemsCount());
    }
}

[ShouldlyMethods]
file static class ShouldlyExtensions
{
    public static void ShouldNotBeOverlapping(
        this IReadOnlyCollection<PackedItem<TestItem>> packedItems
    )
    {
        foreach (var item in packedItems)
        {
            foreach (var otherItem in packedItems)
            {
                if (item.Item.Id != otherItem.Item.Id && Overlaps(item, otherItem))
                {
                    throw new ShouldAssertException(
                        $"Items\n  {item}\nand\n  {otherItem} overlap."
                    );
                }
            }
        }
    }

    private static bool Overlaps(PackedItem<TestItem> item1, PackedItem<TestItem> item2)
    {
        return item1.Location.X < item2.Location.X + item2.Dimensions.Width
            && item1.Location.X + item1.Dimensions.Width > item2.Location.X
            && item1.Location.Y < item2.Location.Y + item2.Dimensions.Height
            && item1.Location.Y + item1.Dimensions.Height > item2.Location.Y
            && item1.Location.Z < item2.Location.Z + item2.Dimensions.Depth
            && item1.Location.Z + item1.Dimensions.Depth > item2.Location.Z;
    }
}
