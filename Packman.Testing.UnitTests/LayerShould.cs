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
    public void FindFullLayerGapIfEmpty()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        // Situation
        //
        // ┌───────────────────────┐
        // │                       │
        // │                       │
        // │           1           │
        // │                       │
        // │                       │
        // └───────────────────────┘
        //
        // Expected: Gap 1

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
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 10.cm(), depth: 30.cm());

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
                dimensions: new Dimensions(Width: 90.cm(), Height: 10.cm(), Depth: 30.cm()),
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
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 90.cm(), depth: 20.cm());
        AddPackedItem(layer, width: 10.cm(), depth: 60.cm());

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
                dimensions: new Dimensions(Width: 90.cm(), Height: 10.cm(), Depth: 40.cm()),
                maxDepth: 180.cm(),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindClosestGapInTheCenter()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 20.cm(), depth: 60.cm());
        AddPackedItem(layer, width: 50.cm(), depth: 40.cm());
        AddPackedItem(layer, width: 30.cm(), depth: 80.cm());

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
                    Width: 50.cm(),
                    Height: 10.cm(),
                    Depth: 20.cm() // Difference to Gap 1
                ),
                maxDepth: 160.cm(),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindBestGapOfDisconnectedAlternatives()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        // First Row
        AddPackedItem(layer, width: 20.cm(), depth: 60.cm());
        AddPackedItem(layer, width: 50.cm(), depth: 40.cm());
        AddPackedItem(layer, width: 30.cm(), depth: 80.cm());

        // Second Row
        AddPackedItem(layer, width: 50.cm(), depth: 160.cm());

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
                    Width: 20.cm(),
                    Height: 10.cm(),
                    Depth: 140.cm() // Difference to far end
                ),
                maxDepth: 140.cm(),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindMergedGapOverSameDepthItems()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 50.cm(), depth: 100.cm());
        AddPackedItem(layer, width: 50.cm(), depth: 100.cm());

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
                dimensions: new Dimensions(Width: 100.cm(), Height: 10.cm(), Depth: 100.cm()),
                maxDepth: 100.cm(),
                maxHeight: ContainerDimensions.Height
            )
        );
    }

    [Fact]
    public void FindNoGapWhenLayerIsFull()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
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
            yOffset: 0.cm(),
            height: 10.cm()
        );

        var gap = layer.FindBestGap()!;
        var item = MakeItem(width: 10.cm(), height: 10.cm(), depth: 20.cm());

        var packedItem = layer.PackItemIntoGap(gap, new RotatedItem<Item>(item, item.Dimensions));

        packedItem.ShouldBe(
            new PackedItem<Item>(Item: item, Location: Location.Zero, Orientation: item.Dimensions)
        );
    }

    [Fact]
    public void ReportPackedItemAtCorrectLocationAndOrientation()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 30.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 20.cm(), depth: 60.cm());
        AddPackedItem(layer, width: 50.cm(), depth: 40.cm());
        AddPackedItem(layer, width: 30.cm(), depth: 80.cm());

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
        var item = MakeItem(width: 10.cm(), height: layer.Dimensions.Height, depth: 20.cm());

        var orientation = new Dimensions(
            Width: 20.cm(),
            Height: layer.Dimensions.Height,
            Depth: 10.cm()
        );
        var packedItem = layer.PackItemIntoGap(
            gap: gap,
            item: new RotatedItem<Item>(item, orientation)
        );

        packedItem.ShouldBe(
            new PackedItem<Item>(
                Item: item,
                Location: new Location(X: 20.cm(), Y: 30.cm(), Z: 40.cm()),
                Orientation: orientation
            )
        );
    }

    [Fact]
    public void SkipIgnoredGap()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 20.cm(), depth: 60.cm());
        AddPackedItem(layer, width: 50.cm(), depth: 40.cm());
        AddPackedItem(layer, width: 30.cm(), depth: 80.cm());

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

        layer.IgnoreGap(gap);

        layer
            .FindBestGap()
            .ShouldMatch(
                new ExpectedGap(
                    dimensions: new Dimensions(Width: 70.cm(), Height: 10.cm(), Depth: 20.cm()),
                    maxDepth: 140.cm(),
                    maxHeight: ContainerDimensions.Height
                )
            );
    }

    [Fact]
    public void MergeGapsIfCenterGapWasIgnored()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 30.cm(), depth: 100.cm());
        AddPackedItem(layer, width: 40.cm(), depth: 50.cm());
        AddPackedItem(layer, width: 30.cm(), depth: 100.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┊       │
        // ├───────┐       ┌───────┤
        // │///////│       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = layer.FindBestGap()!;
        layer.IgnoreGap(gap);

        layer
            .FindBestGap()
            .ShouldMatch(
                new ExpectedGap(
                    dimensions: new Dimensions(Width: 100.cm(), Height: 10.cm(), Depth: 100.cm()),
                    maxDepth: 100.cm(),
                    maxHeight: ContainerDimensions.Height
                )
            );
    }

    [Fact]
    public void ReportNoMoreGapsAfterIgnoringLastGap()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 90.cm(), depth: 20.cm());
        AddPackedItem(layer, width: 10.cm(), depth: 200.cm());

        // Situation
        //
        // ┌───────┬───────┐
        // │   1   │///////│
        // │       │///////│
        // │       │///////│
        // ├───────┤///////│
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = layer.FindBestGap()!;
        layer.IgnoreGap(gap);

        layer.FindBestGap().ShouldBeNull();
    }

    [Fact]
    public void ReportNoMoreGapsAfterIgnoringLastMergedGap()
    {
        var layer = Layer<Item>.Create(
            containerDimensions: ContainerDimensions,
            yOffset: 0.cm(),
            height: 10.cm()
        );

        AddPackedItem(layer, width: 50.cm(), depth: 100.cm());
        AddPackedItem(layer, width: 50.cm(), depth: 100.cm());

        // Situation
        //
        // ┌───────────────┐
        // │       1       │
        // │               │
        // │               │
        // ├───────┬───────┤
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = layer.FindBestGap()!;
        layer.IgnoreGap(gap);

        layer.FindBestGap().ShouldBeNull();
    }

    private static void AddPackedItem(Layer<Item> layer, Length width, Length depth)
    {
        AddPackedItem(layer, MakeItem(width, layer.Dimensions.Height, depth));
    }

    private static void AddPackedItem(Layer<Item> layer, Item item)
    {
        var gap =
            layer.FindBestGap()
            ?? throw new InvalidOperationException("No gap found in the layer.");
        layer.PackItemIntoGap(gap, new RotatedItem<Item>(item, item.Dimensions));
    }

    private static Item MakeItem(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(Width: width, Height: height, Depth: depth));
    }
}
