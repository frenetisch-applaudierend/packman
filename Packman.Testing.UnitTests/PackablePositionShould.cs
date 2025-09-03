using Shouldly;

namespace Packman.Testing.UnitTests;

public class PackablePositionShould
{
    [Fact]
    public void CreateWithItemAndQuantity()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var quantity = 5;

        var position = new PackablePosition<Item>(item, quantity);

        position.Item.ShouldBe(item);
        position.Quantity.ShouldBe(quantity);
    }

    [Fact]
    public void AllowZeroQuantity()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position = new PackablePosition<Item>(item, 0);

        position.Item.ShouldBe(item);
        position.Quantity.ShouldBe(0);
    }

    [Fact]
    public void AllowNegativeQuantity()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position = new PackablePosition<Item>(item, -1);

        position.Item.ShouldBe(item);
        position.Quantity.ShouldBe(-1);
    }

    [Fact]
    public void AllowLargeQuantity()
    {
        var item = new Item(new Dimensions(1.cm(), 1.cm(), 1.cm()));
        var position = new PackablePosition<Item>(item, 10000);

        position.Item.ShouldBe(item);
        position.Quantity.ShouldBe(10000);
    }

    [Fact]
    public void BeEqualWhenItemAndQuantityMatch()
    {
        var item1 = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var item2 = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position1 = new PackablePosition<Item>(item1, 5);
        var position2 = new PackablePosition<Item>(item1, 5); // Same instance

        position1.ShouldBe(position2);
        (position1 == position2).ShouldBeTrue();

        // With different items but same dimensions (items themselves are different instances)
        var position3 = new PackablePosition<Item>(item2, 5);
        position1.ShouldNotBe(position3); // Different item instances
    }

    [Fact]
    public void BeNotEqualWhenQuantityDiffers()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position1 = new PackablePosition<Item>(item, 5);
        var position2 = new PackablePosition<Item>(item, 6);

        position1.ShouldNotBe(position2);
        (position1 != position2).ShouldBeTrue();
    }

    [Fact]
    public void HaveCorrectHashCodeBehavior()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position1 = new PackablePosition<Item>(item, 5);
        var position2 = new PackablePosition<Item>(item, 5);
        var position3 = new PackablePosition<Item>(item, 6);

        position1.GetHashCode().ShouldBe(position2.GetHashCode());
        position1.GetHashCode().ShouldNotBe(position3.GetHashCode());
    }

    [Fact]
    public void SupportDeconstruction()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position = new PackablePosition<Item>(item, 3);

        var (deconstructedItem, deconstructedQuantity) = position;

        deconstructedItem.ShouldBe(item);
        deconstructedQuantity.ShouldBe(3);
    }

    [Fact]
    public void WorkWithDifferentItemTypes()
    {
        // Test with concrete Item class
        var item1 = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var position1 = new PackablePosition<Item>(item1, 2);

        position1.Item.ShouldBe(item1);
        position1.Quantity.ShouldBe(2);

        // Test with IItem interface
        IItem item2 = new Item(new Dimensions(5.cm(), 10.cm(), 15.cm()));
        var position2 = new PackablePosition<IItem>(item2, 3);

        position2.Item.ShouldBe(item2);
        position2.Quantity.ShouldBe(3);
    }
}
