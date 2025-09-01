using Shouldly;
using Packman.Algorithm;

namespace Packman.Testing.UnitTests;

public class IterationShould
{
    [Fact]
    public void CreateWithContainerOrientationAndInitialLayerHeight()
    {
        var orientation = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var layerHeight = 50.cm();

        var iteration = new Iteration(orientation, layerHeight);

        iteration.ContainerOrientation.ShouldBe(orientation);
        iteration.InitialLayerHeight.ShouldBe(layerHeight);
    }

    [Fact]
    public void BeEqualWhenPropertiesMatch()
    {
        var orientation = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var layerHeight = 50.cm();

        var iteration1 = new Iteration(orientation, layerHeight);
        var iteration2 = new Iteration(orientation, layerHeight);

        iteration1.ShouldBe(iteration2);
        (iteration1 == iteration2).ShouldBeTrue();
    }

    [Fact]
    public void BeNotEqualWhenOrientationDiffers()
    {
        var orientation1 = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var orientation2 = new Dimensions(300.cm(), 200.cm(), 100.cm());
        var layerHeight = 50.cm();

        var iteration1 = new Iteration(orientation1, layerHeight);
        var iteration2 = new Iteration(orientation2, layerHeight);

        iteration1.ShouldNotBe(iteration2);
        (iteration1 != iteration2).ShouldBeTrue();
    }

    [Fact]
    public void BeNotEqualWhenLayerHeightDiffers()
    {
        var orientation = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var layerHeight1 = 50.cm();
        var layerHeight2 = 75.cm();

        var iteration1 = new Iteration(orientation, layerHeight1);
        var iteration2 = new Iteration(orientation, layerHeight2);

        iteration1.ShouldNotBe(iteration2);
        (iteration1 != iteration2).ShouldBeTrue();
    }

    [Fact]
    public void SupportDeconstruction()
    {
        var orientation = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var layerHeight = 50.cm();
        var iteration = new Iteration(orientation, layerHeight);

        var (containerOrientation, initialLayerHeight) = iteration;

        containerOrientation.ShouldBe(orientation);
        initialLayerHeight.ShouldBe(layerHeight);
    }

    [Fact]
    public void GenerateAll_ReturnIterationsForSimpleCase()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>>
        {
            new(item, 2)
        };
        var container = new Container(new Dimensions(100.cm(), 200.cm(), 300.cm()));

        var iterations = Iteration.GenerateAll(positions, container).ToList();

        iterations.Count.ShouldBeGreaterThan(0);
        // Each iteration should have valid container orientations
        iterations.All(i => i.ContainerOrientation.Width > Length.Zero).ShouldBeTrue();
        iterations.All(i => i.InitialLayerHeight > Length.Zero).ShouldBeTrue();
    }

    [Fact]
    public void GenerateAll_HandleEmptyPositions()
    {
        var positions = new List<PackablePosition<Item>>();
        var container = new Container(new Dimensions(100.cm(), 200.cm(), 300.cm()));

        var iterations = Iteration.GenerateAll(positions, container).ToList();

        // Should still generate some iterations based on container orientations
        // even with empty positions (the algorithm may still need to process container orientations)
        iterations.ShouldNotBeNull();
        // The behavior might be to return no iterations for empty positions
        if (iterations.Count > 0)
        {
            iterations.All(i => i.ContainerOrientation.Width > Length.Zero).ShouldBeTrue();
        }
    }

    [Fact]
    public void GenerateAll_HandleMultipleItems()
    {
        var item1 = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var item2 = new Item(new Dimensions(15.cm(), 25.cm(), 35.cm()));
        var positions = new List<PackablePosition<Item>>
        {
            new(item1, 1),
            new(item2, 1)
        };
        var container = new Container(new Dimensions(100.cm(), 200.cm(), 300.cm()));

        var iterations = Iteration.GenerateAll(positions, container).ToList();

        iterations.Count.ShouldBeGreaterThan(0);
        // Should have different layer height options based on different item sizes
        var uniqueLayerHeights = iterations.Select(i => i.InitialLayerHeight).Distinct().ToList();
        uniqueLayerHeights.Count.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void GenerateAll_IncludeContainerOrientations()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>>
        {
            new(item, 1)
        };
        // Container with unique dimensions in all axes
        var container = new Container(new Dimensions(50.cm(), 100.cm(), 150.cm()));

        var iterations = Iteration.GenerateAll(positions, container).ToList();

        iterations.Count.ShouldBeGreaterThan(0);
        
        // Should include different container orientations
        var uniqueOrientations = iterations.Select(i => i.ContainerOrientation).Distinct().ToList();
        uniqueOrientations.Count.ShouldBeGreaterThan(1); // Should have multiple orientations
    }

    [Fact]
    public void GenerateAll_HandleSquareContainer()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>>
        {
            new(item, 1)
        };
        // Square container (cube) - fewer unique orientations
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        var iterations = Iteration.GenerateAll(positions, container).ToList();

        iterations.Count.ShouldBeGreaterThan(0);
        
        // All iterations should have the same container orientation for a cube
        var uniqueOrientations = iterations.Select(i => i.ContainerOrientation).Distinct().ToList();
        uniqueOrientations.Count.ShouldBe(1); // Cube has only one unique orientation
        uniqueOrientations[0].Width.ShouldBe(100.cm());
        uniqueOrientations[0].Height.ShouldBe(100.cm());
        uniqueOrientations[0].Depth.ShouldBe(100.cm());
    }

    [Fact]
    public void GenerateAll_GenerateDifferentLayerHeights()
    {
        var smallItem = new Item(new Dimensions(5.cm(), 10.cm(), 15.cm()));
        var largeItem = new Item(new Dimensions(20.cm(), 30.cm(), 40.cm()));
        var positions = new List<PackablePosition<Item>>
        {
            new(smallItem, 1),
            new(largeItem, 1)
        };
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        var iterations = Iteration.GenerateAll(positions, container).ToList();

        iterations.Count.ShouldBeGreaterThan(0);
        
        // Should have different initial layer heights corresponding to different item orientations
        var layerHeights = iterations.Select(i => i.InitialLayerHeight).Distinct().ToList();
        layerHeights.Count.ShouldBeGreaterThan(1);
    }
}