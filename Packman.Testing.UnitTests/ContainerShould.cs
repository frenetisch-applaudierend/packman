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

    [Theory]
    [InlineData(150)]
    [InlineData(0)]
    [InlineData(-10)]
    public void CreateWithDimensionsAndCustomCost(int cost)
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var container = new Container(dimensions, cost);

        container.Dimensions.ShouldBe(dimensions);
        container.Cost.ShouldBe(cost);
    }
}
