namespace Packman;

internal static class DimensionExtensions
{
    public static IEnumerable<Dimensions> UniqueOrientations(this Dimensions dimensions)
    {
        return dimensions.AllOrientations().Distinct();
    }

    /// <summary>
    /// The unique orientations of a container in the order the reference C# implementation tries
    /// them, reading the container's width, height and depth as that implementation's length,
    /// width and height. The order decides which of two equally good packings it keeps.
    /// </summary>
    public static IEnumerable<Dimensions> UniqueReferenceOrientations(this Dimensions dimensions)
    {
        var (length, width, height) = (dimensions.Width, dimensions.Height, dimensions.Depth);

        return new Dimensions[]
        {
            new(length, height, width),
            new(width, height, length),
            new(width, length, height),
            new(height, length, width),
            new(length, width, height),
            new(height, width, length),
        }.Distinct();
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
