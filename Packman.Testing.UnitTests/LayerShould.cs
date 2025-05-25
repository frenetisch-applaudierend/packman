using Shouldly;

namespace Packman.Testing.UnitTests;

public class LayerShould
{
    private static readonly Dimensions ContainerDimensions = new(
        Width: Length.FromMeters(1),
        Height: Length.FromCentimeters(50),
        Depth: Length.FromMeters(2)
    );

    [Fact]
    public void FindFullLayerGapIfEmpty()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: layer.Dimensions,
                maxDepth: ContainerDimensions.Depth,
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindClosestGapToTheLeft()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        AddPackedItem(layer, width: Length.FromCentimeters(10), depth: Length.FromCentimeters(30));

        // Situation
        //
        // ┌───────────────┐
        // │   1   ┊   2   │
        // │       ┊       │
        // │       ┊       │
        // ├───────┐       │
        // │///////│       │
        // │///////│       │
        // └───────┴───────┘
        //
        // Expected: Gap 2

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: Length.FromCentimeters(90),
                    Height: Length.FromCentimeters(10),
                    Depth: Length.FromCentimeters(30)
                ),
                maxDepth: ContainerDimensions.Depth,
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindClosestGapToTheRight()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        AddPackedItem(layer, width: Length.FromCentimeters(90), depth: Length.FromCentimeters(20));
        AddPackedItem(layer, width: Length.FromCentimeters(10), depth: Length.FromCentimeters(60));

        // Situation
        //
        // ┌───────────────┐
        // │   1   ┊   2   │
        // │       ┌───────┤
        // │       │///////│
        // ├───────┤///////│
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: Length.FromCentimeters(90),
                    Height: Length.FromCentimeters(10),
                    Depth: Length.FromCentimeters(40)
                ),
                maxDepth: Length.FromCentimeters(180),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindClosestGapInTheCenter()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        AddPackedItem(layer, width: Length.FromCentimeters(20), depth: Length.FromCentimeters(60));
        AddPackedItem(layer, width: Length.FromCentimeters(50), depth: Length.FromCentimeters(40));
        AddPackedItem(layer, width: Length.FromCentimeters(30), depth: Length.FromCentimeters(80));

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┌───────┤
        // ├───────┐       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: Length.FromCentimeters(50),
                    Height: Length.FromCentimeters(10),
                    Depth: Length.FromCentimeters(20) // Difference to Gap 1
                ),
                maxDepth: Length.FromCentimeters(160),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindBestGapOfDisconnectedAlternatives()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        // First Row
        AddPackedItem(layer, width: Length.FromCentimeters(20), depth: Length.FromCentimeters(60));
        AddPackedItem(layer, width: Length.FromCentimeters(50), depth: Length.FromCentimeters(40));
        AddPackedItem(layer, width: Length.FromCentimeters(30), depth: Length.FromCentimeters(80));

        // Second Row
        AddPackedItem(layer, width: Length.FromCentimeters(50), depth: Length.FromCentimeters(160));

        // Situation
        //
        // ┌───────┬───────┬───────┐
        // │   1   │///////│   2   │
        // │       │///////├───────┤
        // ├───────┤///////│///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 1

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: Length.FromCentimeters(20),
                    Height: Length.FromCentimeters(10),
                    Depth: Length.FromCentimeters(140) // Difference to far end
                ),
                maxDepth: Length.FromCentimeters(140),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindMergedGapOverSameDepthItems()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        AddPackedItem(layer, width: Length.FromCentimeters(50), depth: Length.FromMeters(1));
        AddPackedItem(layer, width: Length.FromCentimeters(50), depth: Length.FromMeters(1));

        // Situation
        //
        // ┌───────────────┐
        // │       1       │
        // │               │
        // ├───────┬───────┤
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: Length.FromMeters(1),
                    Height: Length.FromCentimeters(10),
                    Depth: Length.FromMeters(1)
                ),
                maxDepth: Length.FromMeters(1),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindNoGapWhenLayerIsFull()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        AddPackedItem(layer, width: layer.Dimensions.Width, depth: layer.Dimensions.Depth);

        // Situation
        //
        // ┌───────────────────────┐
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // └───────────────────────┘
        //
        // Expected: No gap

        var gap = layer.FindBestGap();

        gap.ShouldBeNull();
    }

    [Fact]
    public void ReportFirstPackedItemAtOrigin()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.Zero,
            height: Length.FromCentimeters(10)
        );

        var gap = layer.FindBestGap()!;
        var item = MakeItem(
            width: Length.FromCentimeters(10),
            height: Length.FromCentimeters(10),
            depth: Length.FromCentimeters(20)
        );

        var packedItem = layer.PackItemIntoGap(gap, item, item.Dimensions);

        packedItem.ShouldBe(
            new PackedItem<Item>(Item: item, Location: Location.Zero, Dimensions: item.Dimensions)
        );
    }

    [Fact]
    public void ReportPackedItemAtCorrectLocationAndOrientation()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: Length.FromCentimeters(30),
            height: Length.FromCentimeters(10)
        );

        AddPackedItem(layer, width: Length.FromCentimeters(20), depth: Length.FromCentimeters(60));
        AddPackedItem(layer, width: Length.FromCentimeters(50), depth: Length.FromCentimeters(40));
        AddPackedItem(layer, width: Length.FromCentimeters(30), depth: Length.FromCentimeters(80));

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┌───────┤
        // ├───────┐       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = layer.FindBestGap()!;
        var item = MakeItem(
            width: Length.FromCentimeters(10),
            height: layer.Dimensions.Height,
            depth: Length.FromCentimeters(20)
        );

        var orientation = new Dimensions(
            Width: Length.FromCentimeters(20),
            Height: layer.Dimensions.Height,
            Depth: Length.FromCentimeters(10)
        );
        var packedItem = layer.PackItemIntoGap(gap: gap, item: item, orientation: orientation);

        packedItem.ShouldBe(
            new PackedItem<Item>(
                Item: item,
                Location: new Location(
                    X: Length.FromCentimeters(20),
                    Y: Length.FromCentimeters(30),
                    Z: Length.FromCentimeters(40)
                ),
                Dimensions: orientation
            )
        );
    }

    #error Add Tests for Ignoring Gaps

    private static void AddPackedItem(Layer<Item> layer, Length width, Length depth)
    {
        AddPackedItem(layer, MakeItem(width, layer.Dimensions.Height, depth));
    }

    private static void AddPackedItem(Layer<Item> layer, Item item)
    {
        var gap =
            layer.FindBestGap()
            ?? throw new InvalidOperationException("No gap found in the layer.");
        layer.PackItemIntoGap(gap, item, item.Dimensions);
    }

    private static Item MakeItem(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(Width: width, Height: height, Depth: depth));
    }
}
