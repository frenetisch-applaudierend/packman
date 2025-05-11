using Shouldly;

namespace Packman.Tests;

public class EbAbfitPackingShould
{
    [Fact]
    public void PackSingleItemInSingleFittingContainer()
    {
        var packing = new EbAfitPacking();

        var item = new Item<Unit>(
            Id: default,
            Dimensions: new Dimensions(
                Width: Length.FromMillimeters(100),
                Height: Length.FromMillimeters(200),
                Depth: Length.FromMillimeters(300)));

        var position = new PackablePosition<Unit>(Item: item, Quantity: 1);

        var container = new Container<Unit>(
            Id: default,
            Dimensions: new Dimensions(
                Width: Length.FromMillimeters(100),
                Height: Length.FromMillimeters(200),
                Depth: Length.FromMillimeters(300)));

        var results = packing.Pack(
            positions: [position],
            containers: [container]);

        var result = results.ShouldHaveSingleItem();
        result.Container.ShouldBe(container);
        var packedPosition = result.Positions.ShouldHaveSingleItem();
        packedPosition.Item.ShouldBe(item);
        packedPosition.PackedQuantity.ShouldBe(1);
        packedPosition.UnpackedQuantity.ShouldBe(0);
    }
}