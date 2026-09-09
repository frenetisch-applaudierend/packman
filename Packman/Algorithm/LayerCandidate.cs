namespace Packman;

/// <summary>
/// Represents a potential layer height candidate with a scoring mechanism for optimization.
/// Layer candidates are evaluated to determine the best starting height for packing layers.
/// </summary>
/// <param name="Height">The proposed height for the layer.</param>
/// <param name="Score">The optimization score for this candidate (lower is better).</param>
internal sealed record LayerCandidate(Length Height, long Score)
{
    /// <summary>
    /// Finds all viable layer height candidates for the given positions and available dimensions.
    /// Candidates are derived from item heights in various orientations and scored for optimization.
    /// </summary>
    /// <typeparam name="TItem">The type of items to analyze.</typeparam>
    /// <param name="positions">The items with their remaining quantities to consider.</param>
    /// <param name="availableDimensions">The available dimensions for layer placement.</param>
    /// <returns>Layer candidates ordered by score (best first).</returns>
    public static IEnumerable<LayerCandidate> FindAll<TItem>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        Dimensions availableDimensions
    )
        where TItem : IItem
    {
        return positions
            .SelectMany(pos => FittingOrientations(pos.Item.Dimensions, availableDimensions))
            .Select(dim => dim.Height)
            .Distinct()
            .Select(height => new LayerCandidate(height, CandidateScore(height, positions)))
            .OrderBy(c => c.Score);
    }

    /// <summary>
    /// Finds the single best layer candidate for the given positions and available dimensions.
    /// This is an optimized version that returns only the top candidate instead of all possibilities.
    /// </summary>
    /// <typeparam name="TItem">The type of items to analyze.</typeparam>
    /// <param name="positions">The items with their remaining quantities to consider.</param>
    /// <param name="availableDimensions">The available dimensions for layer placement.</param>
    /// <returns>The best layer candidate, or a zero-height candidate if none are viable.</returns>
    public static LayerCandidate FindBest<TItem>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        Dimensions availableDimensions
    )
        where TItem : IItem
    {
        return FindAll(positions, availableDimensions)
            .FirstOrDefault(new LayerCandidate(Length.Zero, long.MaxValue));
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

    /// <summary>
    /// Scores a candidate height by how badly the items still to be packed fit it, weighted by how
    /// many of each remain. The weighting matches EB-AFIT's FindLayer/ListCanditLayers, which sum
    /// over the quantity-expanded instance list rather than over distinct items, so the preferred
    /// thickness tracks what is actually left to pack instead of treating a single leftover box as
    /// equal to a pallet of them.
    /// </summary>
    /// <remarks>
    /// EB-AFIT also skips the one instance that produced the candidate height. That is a no-op: its
    /// score term is the minimum over its own dimensions of the difference to the height, and the
    /// height is one of those dimensions, so the term is zero either way. The sum is widened to
    /// <see cref="long"/> because quantity weighting can push it past <see cref="int"/> range.
    /// </remarks>
    private static long CandidateScore<TItem>(
        Length candidateHeight,
        IReadOnlyCollection<PackablePosition<TItem>> positions
    )
        where TItem : IItem
    {
        return positions.Sum(pos => (long)pos.Quantity * ItemScore(pos.Item, candidateHeight));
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
