namespace Packman.Algorithm;

/// <summary>
/// Represents a single iteration configuration for the packing algorithm, defining the container orientation, initial layer height and gap alignment.
/// </summary>
/// <param name="ContainerOrientation">The orientation of the container for this iteration.</param>
/// <param name="InitialLayerHeight">The height of the first layer to attempt in this iteration.</param>
/// <param name="WallGapAlignment">Where items narrower than their gap sit in a gap against the layer's wall.</param>
internal sealed record Iteration(
    Dimensions ContainerOrientation,
    Length InitialLayerHeight,
    WallGapAlignment WallGapAlignment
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
    /// <param name="wallGapAlignment">The alignment every generated iteration uses.</param>
    /// <returns>All possible iteration configurations.</returns>
    public static IEnumerable<Iteration> GenerateAll<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        WallGapAlignment wallGapAlignment
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        return GenerateAll(positions, container.Dimensions.UniqueOrientations(), wallGapAlignment);
    }

    /// <summary>
    /// Generates the iterations for the given container orientations, in that order.
    /// </summary>
    /// <typeparam name="TItem">The type of items to pack.</typeparam>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="containerOrientations">The container orientations to try, in order.</param>
    /// <param name="wallGapAlignment">The alignment every generated iteration uses.</param>
    /// <returns>All possible iteration configurations.</returns>
    public static IEnumerable<Iteration> GenerateAll<TItem>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        IEnumerable<Dimensions> containerOrientations,
        WallGapAlignment wallGapAlignment
    )
        where TItem : IItem
    {
        foreach (var containerOrientation in containerOrientations)
        {
            foreach (var layerCandidate in LayerCandidate.FindAll(positions, containerOrientation))
            {
                yield return new Iteration(
                    ContainerOrientation: containerOrientation,
                    InitialLayerHeight: layerCandidate.Height,
                    WallGapAlignment: wallGapAlignment
                );
            }
        }
    }
}
