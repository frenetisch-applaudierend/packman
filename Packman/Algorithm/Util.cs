namespace Packman;

internal static class DimensionExtensions
{
    public static bool IsOrientationOf(this Dimensions dimensions, Dimensions other)
    {
        return other.AllOrientations().Contains(dimensions);
    }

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

internal static class EnumerableExtensions
{
    public static T? MinOrDefault<T>(this IEnumerable<T> source, IComparer<T> comparer)
    {
        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            return default;
        }

        var min = enumerator.Current;
        while (enumerator.MoveNext())
        {
            if (comparer.Compare(enumerator.Current, min) < 0)
            {
                min = enumerator.Current;
            }
        }

        return min;
    }
}
