namespace Packman.Algorithm;

internal sealed record Iteration(Dimensions ContainerOrientation, Length InitialLayerHeight)
{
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
