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
    public void CreateWithDimensionsAndCustomCost(int cost)
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var container = new Container(dimensions, cost);

        container.Dimensions.ShouldBe(dimensions);
        container.Cost.ShouldBe(cost);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void RejectNegativeCost(int cost)
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());

        var exception = Should.Throw<ArgumentOutOfRangeException>(() =>
            new Container(dimensions, cost)
        );
        exception.ParamName.ShouldBe("cost");
    }

    [Fact]
    public void NotBeEqualToAnotherContainerWithSameDimensionsAndCost()
    {
        var dimensions = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var container1 = new Container(dimensions, 5);
        var container2 = new Container(dimensions, 5);

        container1.ShouldNotBe(container2);
        container1.Equals(container2).ShouldBeFalse();
    }

    [Fact]
    public void BeEqualToItself()
    {
        var container = new Container(new Dimensions(100.cm(), 200.cm(), 300.cm()));

        container.Equals(container).ShouldBeTrue();
        container.GetHashCode().ShouldBe(container.GetHashCode());
    }
}
