namespace Packman;

internal sealed record LayerCandidate(Length Height, int Score)
{
    public static IEnumerable<LayerCandidate> FindAll<TItem>(
        IReadOnlyCollection<UnpackedPosition<TItem>> positions,
        Dimensions containerDimensions
    )
        where TItem : IItem
    {
        return positions
            .SelectMany(pos => FittingOrientations(pos.Item.Dimensions, containerDimensions))
            .Select(dim => dim.Height)
            .Distinct()
            .Select(height => new LayerCandidate(height, CandidateScore(height, positions)))
            .OrderBy(c => c.Score);
    }

    public static LayerCandidate FindBest<TItem>(
        IReadOnlyCollection<UnpackedPosition<TItem>> positions,
        Dimensions containerDimensions
    )
        where TItem : IItem
    {
        return FindAll(positions, containerDimensions)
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
        IReadOnlyCollection<UnpackedPosition<TItem>> positions
    )
        where TItem : IItem
    {
        return positions.Sum(pos => PositionScore(pos, candidateHeight));
    }

    private static int PositionScore<TItem>(
        UnpackedPosition<TItem> position,
        Length candidateHeight
    )
        where TItem : IItem
    {
        var score1 = position.Item.Dimensions.Width.DifferenceTo(candidateHeight);
        var score2 = position.Item.Dimensions.Height.DifferenceTo(candidateHeight);
        var score3 = position.Item.Dimensions.Depth.DifferenceTo(candidateHeight);

        return Math.Min(score1.Millimeters, Math.Min(score2.Millimeters, score3.Millimeters));
    }
}
