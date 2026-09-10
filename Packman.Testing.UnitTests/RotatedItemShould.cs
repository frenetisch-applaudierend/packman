using Shouldly;

namespace Packman.Testing.UnitTests;

public class RotatedItemShould
{
    [Fact]
    public void AllRotationsFor_OfferEveryUniqueOrientationOfTheItem()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));

        var rotations = RotatedItem<Item>.AllRotationsFor(item).ToList();

        rotations.ShouldAllBe(r => ReferenceEquals(r.Item, item));
        rotations
            .Select(r => r.Orientation)
            .ShouldBe(item.Dimensions.UniqueOrientations(), ignoreOrder: true);
        rotations.Count.ShouldBe(6);
    }

    [Fact]
    public void AllRotationsFor_OfferACubeOnlyOnce()
    {
        var cube = new Item(new Dimensions(10.cm(), 10.cm(), 10.cm()));

        var rotations = RotatedItem<Item>.AllRotationsFor(cube);

        rotations.ShouldBe([new RotatedItem<Item>(cube, cube.Dimensions)]);
    }
}
