using Shouldly;

namespace Packman.Testing.UnitTests;

public class PackerShould
{
    [Fact]
    public void FindFirstFittingContainer_ReturnNullWhenNoContainerCanFitPositions()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 100.cm(), height: 50.cm(), depth: 200.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 25.cm(), depth: 100.cm()),
            Container(width: 75.cm(), height: 30.cm(), depth: 150.cm()),
        };

        var result = Packer.FindFirstFittingContainer(positions, containers);

        result.ShouldBeNull();
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstContainerWhenMultipleCanFit()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
            Container(width: 100.cm(), height: 100.cm(), depth: 100.cm()),
            Container(width: 25.cm(), height: 25.cm(), depth: 25.cm()),
        };

        var result = Packer.FindFirstFittingContainer(positions, containers);

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[0]);
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstContainerWhenMultipleHaveSameDimensions()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm(), cost: 100),
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm(), cost: 200),
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm(), cost: 50),
        };

        var result = Packer.FindFirstFittingContainer(positions, containers);

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[0]);
        result.Container.Cost.ShouldBe(100);
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnNullForEmptyContainersList()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var containers = new List<Container>();

        var result = Packer.FindFirstFittingContainer(positions, containers);

        result.ShouldBeNull();
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnNullForEmptyPositionsList()
    {
        var positions = new List<PackablePosition<Item>>();

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
        };

        var result = Packer.FindFirstFittingContainer(positions, containers);

        result.ShouldBeNull();
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstSuitableContainerWhenSomeCannotFit()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 30.cm(), height: 20.cm(), depth: 40.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 25.cm(), height: 15.cm(), depth: 35.cm()),
            Container(width: 20.cm(), height: 25.cm(), depth: 30.cm()),
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
            Container(width: 100.cm(), height: 100.cm(), depth: 100.cm()),
        };

        var result = Packer.FindFirstFittingContainer(positions, containers);

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[2]);
    }

    private static Item Item(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(Width: width, Height: height, Depth: depth));
    }

    private static Container Container(Length width, Length height, Length depth, int cost = 0)
    {
        return new Container(new Dimensions(Width: width, Height: height, Depth: depth), cost);
    }
}
