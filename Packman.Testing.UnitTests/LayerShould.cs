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
