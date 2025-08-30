namespace Packman.Algorithm;

/// <summary>
/// Represents a single iteration configuration for the packing algorithm, defining the container orientation and initial layer height.
/// </summary>
/// <param name="ContainerOrientation">The orientation of the container for this iteration.</param>
/// <param name="InitialLayerHeight">The height of the first layer to attempt in this iteration.</param>
internal sealed record Iteration(Dimensions ContainerOrientation, Length InitialLayerHeight)
{
    /// <summary>
    /// Generates all possible iterations for packing the given items into the specified container.
    /// Each iteration represents a different combination of container orientation and starting layer height.
    /// </summary>
    /// <typeparam name="TItem">The type of items to pack.</typeparam>
    /// <typeparam name="TContainer">The type of container.</typeparam>
    /// <param name="positions">The items with quantities to pack.</param>
    /// <param name="container">The container to pack items into.</param>
    /// <returns>All possible iteration configurations.</returns>
    public static IEnumerable<Iteration> GenerateAll<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var items = positions.Project(p => p.Item);

        foreach (var containerOrientation in container.Dimensions.UniqueOrientations())
        {
            foreach (var layerCandidate in LayerCandidate.FindAll(items, containerOrientation))
            {
                yield return new Iteration(
                    ContainerOrientation: containerOrientation,
                    InitialLayerHeight: layerCandidate.Height
                );
            }
        }
    }
}
