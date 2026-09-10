using Shouldly;

namespace Packman.Testing.UnitTests;

public class DimensionsShould
{
    [Fact]
    public void CreateWithCorrectProperties()
    {
        var width = Length.FromMillimeters(100);
        var height = Length.FromMillimeters(200);
        var depth = Length.FromMillimeters(300);

        var dimensions = new Dimensions(width, height, depth);

        dimensions.Width.ShouldBe(width);
        dimensions.Height.ShouldBe(height);
        dimensions.Depth.ShouldBe(depth);
    }

    [Fact]
    public void AllowZeroDimensions()
    {
        var dimensions = new Dimensions(Length.Zero, Length.Zero, Length.Zero);

        dimensions.Width.ShouldBe(Length.Zero);
        dimensions.Height.ShouldBe(Length.Zero);
        dimensions.Depth.ShouldBe(Length.Zero);
    }

    [Fact]
    public void BeEqualWhenPropertiesMatch()
    {
        var dimensions1 = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var dimensions2 = new Dimensions(100.cm(), 200.cm(), 300.cm());

        dimensions1.ShouldBe(dimensions2);
        (dimensions1 == dimensions2).ShouldBeTrue();
    }

    [Fact]
    public void BeNotEqualWhenPropertiesDiffer()
    {
        var dimensions1 = new Dimensions(100.cm(), 200.cm(), 300.cm());
        var dimensions2 = new Dimensions(100.cm(), 200.cm(), 301.cm());

        dimensions1.ShouldNotBe(dimensions2);
        (dimensions1 != dimensions2).ShouldBeTrue();
    }

    [Fact]
    public void GenerateCorrectOrientationsForRectangularBox()
    {
        var dimensions = new Dimensions(10.cm(), 20.cm(), 30.cm());
        var orientations = dimensions.UniqueOrientations().ToList();

        // All dimensions are different, so should have 6 unique orientations
        orientations.Count.ShouldBe(6);

        // Check that we get all expected permutations
        orientations.ShouldBe(
            [
                new Dimensions(10.cm(), 20.cm(), 30.cm()),
                new Dimensions(10.cm(), 30.cm(), 20.cm()),
                new Dimensions(20.cm(), 10.cm(), 30.cm()),
                new Dimensions(20.cm(), 30.cm(), 10.cm()),
                new Dimensions(30.cm(), 10.cm(), 20.cm()),
                new Dimensions(30.cm(), 20.cm(), 10.cm()),
            ],
            ignoreOrder: true
        );
    }

    [Fact]
    public void GenerateCorrectOrientationsForTwoEqualDimensions()
    {
        var dimensions = new Dimensions(10.cm(), 10.cm(), 20.cm());
        var orientations = dimensions.UniqueOrientations().ToList();

        // Two dimensions are equal, so should have 3 unique orientations
        orientations.Count.ShouldBe(3);

        orientations.ShouldBe(
            [
                new Dimensions(10.cm(), 10.cm(), 20.cm()),
                new Dimensions(10.cm(), 20.cm(), 10.cm()),
                new Dimensions(20.cm(), 10.cm(), 10.cm()),
            ],
            ignoreOrder: true
        );
    }

    [Fact]
    public void GenerateASingleOrientationForACube()
    {
        var dimensions = new Dimensions(10.cm(), 10.cm(), 10.cm());

        dimensions.UniqueOrientations().ShouldBe([dimensions]);
    }
}
