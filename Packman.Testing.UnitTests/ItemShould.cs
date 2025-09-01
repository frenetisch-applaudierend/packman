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
    public void ImplementIItemInterface()
    {
        var dimensions = new Dimensions(25.cm(), 50.cm(), 75.cm());
        var item = new Item(dimensions);

        IItem iItem = item;
        iItem.Dimensions.ShouldBe(dimensions);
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
    public void PreserveDimensionsAfterCreation()
    {
        var originalDimensions = new Dimensions(30.cm(), 60.cm(), 90.cm());
        var item = new Item(originalDimensions);

        // Since Dimensions is a record struct, the item should preserve the original values
        item.Dimensions.ShouldBe(originalDimensions);
    }

    [Fact]
    public void AllowLargeDimensions()
    {
        var dimensions = new Dimensions(
            Length.FromMeters(10), 
            Length.FromMeters(20), 
            Length.FromMeters(30)
        );
        var item = new Item(dimensions);

        item.Dimensions.ShouldBe(dimensions);
        item.Dimensions.Width.ShouldBe(Length.FromMeters(10));
        item.Dimensions.Height.ShouldBe(Length.FromMeters(20));
        item.Dimensions.Depth.ShouldBe(Length.FromMeters(30));
    }

    [Fact]
    public void CreateMultipleItemsWithSameDimensions()
    {
        var dimensions = new Dimensions(10.cm(), 20.cm(), 30.cm());
        var item1 = new Item(dimensions);
        var item2 = new Item(dimensions);

        item1.Dimensions.ShouldBe(item2.Dimensions);
        // But they are different objects
        ReferenceEquals(item1, item2).ShouldBeFalse();
    }
}