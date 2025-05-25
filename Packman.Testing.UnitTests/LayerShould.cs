namespace Packman.Testing.UnitTests;

public class LayerShould
{
    private static readonly Dimensions LayerDimensions = new(
        Width: Length.FromMeters(1),
        Height: Length.FromCentimeters(50),
        Depth: Length.FromMeters(2)
    );
    private static readonly Length RemainingContainerHeight = Length.FromMeters(1);

    [Fact]
    public void FindFullLayerGapIfEmpty()
    {
        var layer = new Layer<Item>(
            dimensions: LayerDimensions,
            remainingContainerHeight: RemainingContainerHeight
        );

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: LayerDimensions,
                maxDepth: LayerDimensions.Depth,
                maxHeight: RemainingContainerHeight
            )
        );
    }

    [Fact]
    public void FindClosestGapToTheLeft()
    {
        var layer = new Layer<Item>(
            dimensions: LayerDimensions,
            remainingContainerHeight: RemainingContainerHeight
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
                    Height: LayerDimensions.Height,
                    Depth: Length.FromCentimeters(30)
                ),
                maxDepth: LayerDimensions.Depth,
                maxHeight: RemainingContainerHeight
            )
        );
    }

    [Fact]
    public void FindClosestGapToTheRight()
    {
        var layer = new Layer<Item>(
            dimensions: LayerDimensions,
            remainingContainerHeight: RemainingContainerHeight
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
                    Height: LayerDimensions.Height,
                    Depth: Length.FromCentimeters(40)
                ),
                maxDepth: Length.FromCentimeters(180),
                maxHeight: RemainingContainerHeight
            )
        );
    }

    [Fact]
    public void FindClosestGapInTheCenter()
    {
        var layer = new Layer<Item>(
            dimensions: LayerDimensions,
            remainingContainerHeight: RemainingContainerHeight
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
        // └───────└───────┴───────┘
        //
        // Expected: Gap 2

        var gap = layer.FindBestGap();

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: Length.FromCentimeters(50),
                    Height: LayerDimensions.Height,
                    Depth: Length.FromCentimeters(20) // Difference to Gap 1
                ),
                maxDepth: Length.FromCentimeters(160),
                maxHeight: RemainingContainerHeight
            )
        );
    }

    private static void AddPackedItem(Layer<Item> layer, Length width, Length depth)
    {
        var item = new Item(
            new Dimensions(Width: width, Height: LayerDimensions.Height, Depth: depth)
        );
        AddPackedItem(layer, item);
    }

    private static void AddPackedItem(Layer<Item> layer, Item item)
    {
        var gap =
            layer.FindBestGap()
            ?? throw new InvalidOperationException("No gap found in the layer.");
        layer.PackItemIntoGap(gap, item, item.Dimensions);
    }
}
