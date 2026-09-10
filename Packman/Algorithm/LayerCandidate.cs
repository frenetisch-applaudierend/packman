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
            .SelectMany(pos => FittingHeights(pos.Item.Dimensions, availableDimensions))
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

    /// <summary>
    /// Yields the heights an item can give a layer: its width, height and depth in that order,
    /// each one whose other two dimensions fit the available footprint.
    /// </summary>
    /// <remarks>
    /// The order matters because <see cref="FindAll{TItem}"/> keeps the first of equally scored
    /// heights. Ties are common near the end of a packing, when a single item type is left and
    /// every height it offers scores zero. The EB-AFIT reference algorithm's <c>FindLayer</c>
    /// tries an item's width, height and depth in that order and keeps the first on a tie, so a
    /// layer of the last item type is as thick as its width whenever that fits.
    /// </remarks>
    private static IEnumerable<Length> FittingHeights(
        Dimensions itemDimensions,
        Dimensions containerDimensions
    )
    {
        Dimensions[] standingOnEachDimension =
        [
            itemDimensions with
            {
                Width = itemDimensions.Height,
                Height = itemDimensions.Width,
            },
            itemDimensions,
            itemDimensions with
            {
                Height = itemDimensions.Depth,
                Depth = itemDimensions.Height,
            },
        ];

        return standingOnEachDimension
            .Where(dim => Fits(dim, containerDimensions))
            .Select(dim => dim.Height);
    }

    /// <summary>
    /// Scores a candidate height by how badly the items still to be packed fit it. Each item
    /// contributes the smallest difference between any of its dimensions and the candidate height,
    /// multiplied by its remaining quantity. Lower scores mean a better fit.
    /// </summary>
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
