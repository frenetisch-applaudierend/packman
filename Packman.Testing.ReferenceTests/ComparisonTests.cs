using System;
using System.Diagnostics;
using Packman.Testing;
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
    public void MultiformBoxesFullVolumeUsage()
    {
        var positions = new List<PackablePosition<TestItem>>
        {
            new(
                Item: new TestItem(
                    Id: 1,
                    Dimensions: new Dimensions(
                        Width: Length.FromMillimeters(10),
                        Height: Length.FromMillimeters(10),
                        Depth: Length.FromMillimeters(10)
                    )
                ),
                Quantity: 7
            ),
            new(
                Item: new TestItem(
                    Id: 2,
                    Dimensions: new Dimensions(
                        Width: Length.FromMillimeters(20),
                        Height: Length.FromMillimeters(10),
                        Depth: Length.FromMillimeters(10)
                    )
                ),
                Quantity: 1
            ),
            new(
                Item: new TestItem(
                    Id: 3,
                    Dimensions: new Dimensions(
                        Width: Length.FromMillimeters(10),
                        Height: Length.FromMillimeters(20),
                        Depth: Length.FromMillimeters(10)
                    )
                ),
                Quantity: 9
            ),
        };

        var container = new TestContainer(
            Id: 1,
            Dimensions: new Dimensions(
                Width: Length.FromMillimeters(30),
                Height: Length.FromMillimeters(30),
                Depth: Length.FromMillimeters(30)
            )
        );

        Compare(positions, container);
    }

    [Fact]
    public void FromReference_3_2502705_1()
    {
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
        // Quality is the goal that packs every iteration with both gap alignments, and so the one
        // expected never to fall short of the reference implementation.
        var result = Packer.PackOptimal(
            positions,
            container,
            options: new PackingOptions { Goal = PackingGoal.Quality }
        );
        var legacyResult = LegacyPacker.Pack(positions, container);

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
        var items = packedItems.ToList();

        for (var i = 0; i < items.Count; i++)
        {
            for (var j = i + 1; j < items.Count; j++)
            {
                if (Overlaps(items[i], items[j]))
                {
                    throw new ShouldAssertException(
                        $"Items\n  {items[i]}\nand\n  {items[j]} overlap."
                    );
                }
            }
        }
    }

    private static bool Overlaps(PackedItem<TestItem> item1, PackedItem<TestItem> item2)
    {
        return item1.Location.X < item2.Location.X + item2.Orientation.Width
            && item1.Location.X + item1.Orientation.Width > item2.Location.X
            && item1.Location.Y < item2.Location.Y + item2.Orientation.Height
            && item1.Location.Y + item1.Orientation.Height > item2.Location.Y
            && item1.Location.Z < item2.Location.Z + item2.Orientation.Depth
            && item1.Location.Z + item1.Orientation.Depth > item2.Location.Z;
    }
}
