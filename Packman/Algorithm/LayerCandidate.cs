namespace Packman;

/// <summary>
/// Represents a potential layer height candidate with a scoring mechanism for optimization.
/// Layer candidates are evaluated to determine the best starting height for packing layers.
/// </summary>
/// <param name="Height">The proposed height for the layer.</param>
/// <param name="Score">The optimization score for this candidate (lower is better).</param>
internal sealed record LayerCandidate(Length Height, int Score)
{
    /// <summary>
    /// Finds all viable layer height candidates for the given items and available dimensions.
    /// Candidates are derived from item heights in various orientations and scored for optimization.
    /// </summary>
    /// <typeparam name="TItem">The type of items to analyze.</typeparam>
    /// <param name="items">The collection of items to consider.</param>
    /// <param name="availableDimensions">The available dimensions for layer placement.</param>
    /// <returns>Layer candidates ordered by score (best first).</returns>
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

    /// <summary>
    /// Finds the single best layer candidate for the given items and available dimensions.
    /// This is an optimized version that returns only the top candidate instead of all possibilities.
    /// </summary>
    /// <typeparam name="TItem">The type of items to analyze.</typeparam>
    /// <param name="items">The collection of items to consider.</param>
    /// <param name="availableDimensions">The available dimensions for layer placement.</param>
    /// <returns>The best layer candidate, or null if no candidates are viable.</returns>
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
