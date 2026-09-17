using Packman.Algorithm;
using Shouldly;

namespace Packman.Testing.UnitTests;

public class LayerShould
{
    private static readonly Dimensions ContainerDimensions = new(
        Width: 100.cm(),
        Height: 50.cm(),
        Depth: 200.cm()
    );

    [Fact]
    public void PackFirstItemAtOrigin()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        var item = MakeItem(width: 10.cm(), height: 10.cm(), depth: 20.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 1)]);

        var packedItem = layer.TryPackNextItem(unpackedItems)!;

        packedItem.Item.ShouldBe(item);
        packedItem.Location.ShouldBe(Location.Zero);
        // Note: The algorithm may rotate the item for optimal fit, so we verify dimensions but not exact orientation
        packedItem.Orientation.Height.ShouldBe(10.cm());
        (
            packedItem.Orientation.Width == 10.cm() || packedItem.Orientation.Width == 20.cm()
        ).ShouldBeTrue();
        (
            packedItem.Orientation.Depth == 20.cm() || packedItem.Orientation.Depth == 10.cm()
        ).ShouldBeTrue();
    }

    [Fact]
    public void PackItemWithCorrectYOffset()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 30.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        var item = MakeItem(width: 10.cm(), height: 10.cm(), depth: 20.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 1)]);

        var packedItem = layer.TryPackNextItem(unpackedItems)!;

        packedItem.Item.ShouldBe(item);
        // The key test: Y coordinate should include the layer's yOffset
        packedItem.Location.Y.ShouldBe(30.cm());
        // X and Z should be at origin for the first item
        packedItem.Location.X.ShouldBe(0.cm());
        packedItem.Location.Z.ShouldBe(0.cm());
        packedItem.Orientation.Height.ShouldBe(10.cm());
    }

    [Fact]
    public void ReturnNullWhenNoItemCanBePacked()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        // Fill the layer completely
        var fillerItem = MakeItem(
            width: ContainerDimensions.Width,
            height: 10.cm(),
            depth: ContainerDimensions.Depth
        );
        var fillerItems = new UnpackedItems<Item>([new PackablePosition<Item>(fillerItem, 1)]);
        layer.TryPackNextItem(fillerItems);

        // Try to pack another item - should return null
        var additionalItem = MakeItem(width: 10.cm(), height: 10.cm(), depth: 10.cm());
        var additionalItems = new UnpackedItems<Item>([
            new PackablePosition<Item>(additionalItem, 1),
        ]);

        var result = layer.TryPackNextItem(additionalItems);

        result.ShouldBeNull();
    }

    [Fact]
    public void SelectBestFittingItemFromMultipleOptions()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        // Create items with different sizes - the algorithm should pick the best fit
        var smallItem = MakeItem(width: 5.cm(), height: 5.cm(), depth: 5.cm());
        var perfectItem = MakeItem(width: 10.cm(), height: 10.cm(), depth: 20.cm()); // Better fit
        var largeItem = MakeItem(width: 50.cm(), height: 10.cm(), depth: 100.cm());

        var unpackedItems = new UnpackedItems<Item>([
            new PackablePosition<Item>(smallItem, 1),
            new PackablePosition<Item>(perfectItem, 1),
            new PackablePosition<Item>(largeItem, 1),
        ]);

        var packedItem = layer.TryPackNextItem(unpackedItems)!;

        // The algorithm should choose the item that best fits the available space
        // Based on the leftmost-deepest-first strategy and best-fit selection
        packedItem.Item.ShouldBe(largeItem); // Largest item that fits should be selected first
        packedItem.Location.ShouldBe(Location.Zero);
    }

    [Fact]
    public void IncreaseLayerHeightCorrectly()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 10.cm(),
            height: 5.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        layer.Dimensions.Height.ShouldBe(5.cm());

        layer.IncreaseHeightTo(15.cm());

        layer.Dimensions.Height.ShouldBe(15.cm());
    }

    [Fact]
    public void PackMultipleItemsInSequence()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        var item1 = MakeItem(width: 20.cm(), height: 10.cm(), depth: 30.cm());
        var item2 = MakeItem(width: 15.cm(), height: 10.cm(), depth: 25.cm());
        var item3 = MakeItem(width: 10.cm(), height: 10.cm(), depth: 20.cm());

        var unpackedItems = new UnpackedItems<Item>([
            new PackablePosition<Item>(item1, 1),
            new PackablePosition<Item>(item2, 1),
            new PackablePosition<Item>(item3, 1),
        ]);

        // Pack first item
        var packed1 = layer.TryPackNextItem(unpackedItems)!;
        packed1.Item.ShouldBe(item1);
        packed1.Location.ShouldBe(Location.Zero);

        // Pack second item
        var packed2 = layer.TryPackNextItem(unpackedItems)!;
        packed2.Item.ShouldBe(item2);
        // Should be placed adjacent to first item
        packed2.Location.X.ShouldBeGreaterThanOrEqualTo(0.cm());
        packed2.Location.Y.ShouldBe(0.cm());
        packed2.Location.Z.ShouldBeGreaterThanOrEqualTo(0.cm());

        // Pack third item
        var packed3 = layer.TryPackNextItem(unpackedItems)!;
        packed3.Item.ShouldBe(item3);
        packed3.Location.Y.ShouldBe(0.cm());
    }

    [Fact]
    public void ReturnNullWhenUnpackedItemsIsEmpty()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        var emptyItems = new UnpackedItems<Item>([]);

        var result = layer.TryPackNextItem(emptyItems);

        result.ShouldBeNull();
    }

    [Fact]
    public void RejectItemsThatExceedMaxHeight()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 40.cm(), // This leaves only 10cm of remaining height
            height: 5.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        // Item that exceeds the remaining container height in all orientations
        var tooTallItem = MakeItem(width: 15.cm(), height: 15.cm(), depth: 15.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(tooTallItem, 1)]);

        var result = layer.TryPackNextItem(unpackedItems);

        result.ShouldBeNull();
    }

    [Fact]
    public void PackItemWithDifferentQuantities()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        var item = MakeItem(width: 10.cm(), height: 10.cm(), depth: 10.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 3)]); // 3 copies

        // Pack first copy
        var packed1 = layer.TryPackNextItem(unpackedItems)!;
        packed1.Item.ShouldBe(item);

        // Pack second copy
        var packed2 = layer.TryPackNextItem(unpackedItems)!;
        packed2.Item.ShouldBe(item);

        // Pack third copy
        var packed3 = layer.TryPackNextItem(unpackedItems)!;
        packed3.Item.ShouldBe(item);

        // All packed items should be the same item but in different locations
        packed1.Location.ShouldNotBe(packed2.Location);
        packed2.Location.ShouldNotBe(packed3.Location);
    }

    [Fact]
    public void HandleItemRotationForBetterFit()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: new Dimensions(Width: 50.cm(), Height: 20.cm(), Depth: 30.cm()),
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        // Item that needs rotation to fit optimally
        var item = MakeItem(width: 40.cm(), height: 10.cm(), depth: 25.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 1)]);

        var packedItem = layer.TryPackNextItem(unpackedItems)!;

        packedItem.Item.ShouldBe(item);
        packedItem.Location.ShouldBe(Location.Zero);
        // Algorithm should find an orientation that fits
        packedItem.Orientation.Height.ShouldBe(10.cm());
        packedItem.Orientation.Width.ShouldBeLessThanOrEqualTo(50.cm());
        packedItem.Orientation.Depth.ShouldBeLessThanOrEqualTo(30.cm());
    }

    [Fact]
    public void MaintainLayerDimensionsAfterItemPacking()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 5.cm(),
            height: 12.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        var originalDimensions = layer.Dimensions;

        var item = MakeItem(width: 10.cm(), height: 10.cm(), depth: 10.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 1)]);

        layer.TryPackNextItem(unpackedItems);

        // Layer dimensions should remain unchanged after packing
        layer.Dimensions.ShouldBe(originalDimensions);
    }

    [Fact]
    public void AllowOversizedItemWhenItIsTheSoleGap()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        // No rotation of this item fits within the 10cm layer height, but the layer is still
        // untouched (the gap spans the whole footprint), so it may still be packed here to
        // trigger a nested layer-in-layer pack.
        var tallItem = MakeItem(width: 50.cm(), height: 15.cm(), depth: 100.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(tallItem, 1)]);

        var packedItem = layer.TryPackNextItem(unpackedItems);

        packedItem.ShouldNotBeNull();
        packedItem.Location.ShouldBe(Location.Zero);
        packedItem.Orientation.Height.ShouldBe(15.cm());
    }

    [Fact]
    public void RejectOversizedItemWhenGapIsNotTheSoleRemainingFootprint()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm(),
            wallGapAlignment: WallGapAlignment.PreferNeighbour
        );

        // Fills the first 20cm of width for the full depth, splitting off a second gap that no
        // longer spans the whole layer footprint.
        var filler = MakeItem(width: 20.cm(), height: 10.cm(), depth: 200.cm());

        // No rotation of this item fits within the 10cm layer height. It fits the leftover
        // (non-sole) gap in every other dimension, so before the fix it would have been
        // packed there, growing the layer and causing the resulting nested layer to overlap
        // with items packed elsewhere in the layer.
        var tallItem = MakeItem(width: 80.cm(), height: 15.cm(), depth: 200.cm());

        var unpackedItems = new UnpackedItems<Item>([
            new PackablePosition<Item>(filler, 1),
            new PackablePosition<Item>(tallItem, 1),
        ]);

        layer.TryPackNextItem(unpackedItems).ShouldNotBeNull();

        // The only remaining gap is non-sole (it has a neighbour left by the filler), so the
        // oversized item must be rejected instead of growing the layer.
        layer.TryPackNextItem(unpackedItems).ShouldBeNull();
    }

    private static Item MakeItem(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(Width: width, Height: height, Depth: depth));
    }
}
