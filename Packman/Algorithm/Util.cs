namespace Packman;

internal static class DimensionExtensions
{
    public static IEnumerable<Dimensions> UniqueOrientations(this Dimensions dimensions)
    {
        return dimensions.AllOrientations().Distinct();
    }

    private static IEnumerable<Dimensions> AllOrientations(this Dimensions dimensions)
    {
        yield return dimensions;
        yield return new Dimensions(dimensions.Width, dimensions.Depth, dimensions.Height);
        yield return new Dimensions(dimensions.Height, dimensions.Width, dimensions.Depth);
        yield return new Dimensions(dimensions.Height, dimensions.Depth, dimensions.Width);
        yield return new Dimensions(dimensions.Depth, dimensions.Width, dimensions.Height);
        yield return new Dimensions(dimensions.Depth, dimensions.Height, dimensions.Width);
    }
}
