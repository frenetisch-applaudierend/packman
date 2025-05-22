namespace Packman;

internal static class Context
{
    public static Context<TItem, TContainer> Initialize<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        return new Context<TItem, TContainer>(positions, container);
    }
}

internal sealed class Context<TItem, TContainer>(
    IReadOnlyCollection<PackablePosition<TItem>> positions,
    TContainer container
)
    where TItem : IItem
    where TContainer : IContainer
{
    public IEnumerable<Iteration<TItem, TContainer>> Iterations()
    {
        var unpackedItems = new UnpackedItems<TItem>(positions);

        foreach (var containerOrientation in container.Dimensions.UniqueOrientations())
        {
            foreach (
                var layerCandidate in LayerCandidate.FindAll(unpackedItems, containerOrientation)
            )
            {
                yield return new Iteration<TItem, TContainer>(
                    container: container,
                    containerOrientation: containerOrientation,
                    initialLayerHeight: layerCandidate.Height,
                    unpackedItems: unpackedItems.Clone()
                );
            }
        }
    }
}
