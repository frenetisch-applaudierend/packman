namespace Packman.Algorithm;

/// <summary>
/// Represents a single iteration configuration for the packing algorithm, defining the container orientation, initial layer height and alignment rule.
/// </summary>
/// <param name="ContainerOrientation">The orientation of the container for this iteration.</param>
/// <param name="InitialLayerHeight">The height of the first layer to attempt in this iteration.</param>
/// <param name="AlignmentRule">How items narrower than their gap are aligned within it.</param>
internal sealed record Iteration(
    Dimensions ContainerOrientation,
    Length InitialLayerHeight,
    AlignmentRule AlignmentRule
)
{
    /// <summary>
    /// Generates all possible iterations for packing the given items into the specified container.
    /// Each iteration represents a different combination of container orientation and starting layer height.
    /// </summary>
    /// <typeparam name="TItem">The type of items to pack.</typeparam>
    /// <typeparam name="TContainer">The type of container.</typeparam>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="container">The container to pack items into.</param>
    /// <param name="alignmentRule">The alignment rule every generated iteration uses.</param>
    /// <returns>All possible iteration configurations.</returns>
    public static IEnumerable<Iteration> GenerateAll<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        AlignmentRule alignmentRule
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        foreach (var containerOrientation in container.Dimensions.UniqueOrientations())
        {
            foreach (var layerCandidate in LayerCandidate.FindAll(positions, containerOrientation))
            {
                yield return new Iteration(
                    ContainerOrientation: containerOrientation,
                    InitialLayerHeight: layerCandidate.Height,
                    AlignmentRule: alignmentRule
                );
            }
        }
    }
}
