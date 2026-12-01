using Shouldly;

namespace Packman.Testing.UnitTests;

public class ItemShould
{
    [Fact]
    public void CreateWithDimensions()
    {
        var dimensions = new Dimensions(50.cm(), 100.cm(), 150.cm());
        var item = new Item(dimensions);

        item.Dimensions.ShouldBe(dimensions);
    }

    [Fact]
    public void AllowZeroDimensions()
    {
        var dimensions = new Dimensions(Length.Zero, Length.Zero, Length.Zero);
        var item = new Item(dimensions);

        item.Dimensions.Width.ShouldBe(Length.Zero);
        item.Dimensions.Height.ShouldBe(Length.Zero);
        item.Dimensions.Depth.ShouldBe(Length.Zero);
    }

    [Fact]
    public void NotBeEqualToAnotherItemWithSameDimensions()
    {
        var dimensions = new Dimensions(50.cm(), 100.cm(), 150.cm());
        var item1 = new Item(dimensions);
        var item2 = new Item(dimensions);

        item1.ShouldNotBe(item2);
        item1.Equals(item2).ShouldBeFalse();
    }

    [Fact]
    public void BeEqualToItself()
    {
        var item = new Item(new Dimensions(50.cm(), 100.cm(), 150.cm()));

        item.Equals(item).ShouldBeTrue();
        item.GetHashCode().ShouldBe(item.GetHashCode());
    }
}
