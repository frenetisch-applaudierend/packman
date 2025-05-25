namespace Packman;

internal sealed record LayerCandidate(Length Height, int Score)
{
    public static IEnumerable<LayerCandidate> FindAll<TItem>(
        IReadOnlyCollection<TItem> items,
        Dimensions availableDimensions
    )
        where TItem : IItem
    {
        return items
            .SelectMany(item => FittingOrientations(item.Dimensions, availableDimensions))
            .Select(dim => dim.Height)
            .Distinct()
            .Select(height => new LayerCandidate(height, CandidateScore(height, items)))
            .OrderBy(c => c.Score);
    }

    public static LayerCandidate FindBest<TItem>(
        IReadOnlyCollection<TItem> items,
        Dimensions availableDimensions
    )
        where TItem : IItem
    {
        return FindAll(items, availableDimensions)
            .FirstOrDefault(new LayerCandidate(Length.Zero, int.MaxValue));
    }

    private static bool Fits(Dimensions itemDimensions, Dimensions containerDimensions)
    {
        return itemDimensions.Height <= containerDimensions.Height
            && (
                (
                    itemDimensions.Width <= containerDimensions.Width
                    && itemDimensions.Depth <= containerDimensions.Depth
                )
                || (
                    itemDimensions.Width <= containerDimensions.Depth
                    && itemDimensions.Depth <= containerDimensions.Width
                )
            );
    }

    private static IEnumerable<Dimensions> FittingOrientations(
        Dimensions itemDimensions,
        Dimensions containerDimensions
    )
    {
        return itemDimensions.UniqueOrientations().Where(dim => Fits(dim, containerDimensions));
    }

    private static int CandidateScore<TItem>(
        Length candidateHeight,
        IReadOnlyCollection<TItem> items
    )
        where TItem : IItem
    {
        return items.Sum(item => ItemScore(item, candidateHeight));
    }

    private static int ItemScore<TItem>(TItem item, Length candidateHeight)
        where TItem : IItem
    {
        var score1 = item.Dimensions.Width.DifferenceTo(candidateHeight);
        var score2 = item.Dimensions.Height.DifferenceTo(candidateHeight);
        var score3 = item.Dimensions.Depth.DifferenceTo(candidateHeight);

        return Math.Min(score1.Millimeters, Math.Min(score2.Millimeters, score3.Millimeters));
    }
}
