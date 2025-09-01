using Shouldly;

namespace Packman.Testing.UnitTests;

public class ContainerShould
{
    [Fact]
    public void CreateWithDimensionsAndDefaultCost()
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var container = new Container(dimensions);

        container.Dimensions.ShouldBe(dimensions);
        container.Cost.ShouldBe(0);
    }

    [Fact]
    public void CreateWithDimensionsAndCustomCost()
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var cost = 150;
        var container = new Container(dimensions, cost);

        container.Dimensions.ShouldBe(dimensions);
        container.Cost.ShouldBe(cost);
    }

    [Fact]
    public void AllowZeroCost()
    {
        var dimensions = new Dimensions(50.cm(), 50.cm(), 50.cm());
        var container = new Container(dimensions, 0);

        container.Cost.ShouldBe(0);
    }

    [Fact]
    public void AllowNegativeCost()
    {
        var dimensions = new Dimensions(50.cm(), 50.cm(), 50.cm());
        var container = new Container(dimensions, -10);

        container.Cost.ShouldBe(-10);
    }

    [Fact]
    public void ImplementIContainerInterface()
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var container = new Container(dimensions, 50);

        IContainer iContainer = container;
        iContainer.Dimensions.ShouldBe(dimensions);
        iContainer.Cost.ShouldBe(50);
    }

    [Fact]
    public void HandleZeroDimensions()
    {
        var dimensions = new Dimensions(Length.Zero, Length.Zero, Length.Zero);
        var container = new Container(dimensions);

        container.Dimensions.Width.ShouldBe(Length.Zero);
        container.Dimensions.Height.ShouldBe(Length.Zero);
        container.Dimensions.Depth.ShouldBe(Length.Zero);
    }

    [Fact]
    public void PreserveDimensionsAfterCreation()
    {
        var originalDimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var container = new Container(originalDimensions);

        // Modifying original dimensions shouldn't affect container (since Dimensions is a record struct)
        container.Dimensions.ShouldBe(originalDimensions);
    }
}