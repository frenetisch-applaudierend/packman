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
    public IEnumerable<IterationContext<TItem, TContainer>> Iterations()
    {
        var unpackedPositions = positions.Select(UnpackedPosition<TItem>.From).ToList();

        foreach (var containerOrientation in container.Dimensions.UniqueOrientations())
        {
            foreach (
                var layerCandidate in LayerCandidate.FindAll(
                    unpackedPositions,
                    containerOrientation
                )
            )
            {
                yield return new IterationContext<TItem, TContainer>(
                    container: container,
                    containerOrientation: containerOrientation,
                    initialLayerHeight: layerCandidate.Height,
                    unpackedPositions: [.. unpackedPositions]
                );
            }
        }
    }
}

internal sealed class IterationContext<TItem, TContainer>(
    TContainer container,
    Dimensions containerOrientation,
    Length initialLayerHeight,
    List<UnpackedPosition<TItem>> unpackedPositions
)
{
    public TContainer Container { get; } = container;
    public Dimensions ContainerOrientation { get; } = containerOrientation;
    public Length CurrentLayerHeight { get; set; } = initialLayerHeight;
    public Length RemainingPackableHeight { get; set; } = containerOrientation.Height;
    public Dimensions RemainingContainerDimensions =>
        ContainerOrientation with
        {
            Height = RemainingPackableHeight,
        };
    public List<UnpackedPosition<TItem>> UnpackedPositions { get; } = unpackedPositions;

    public IReadOnlyList<PackablePosition<TItem>> CollectUnpackedPositions()
    {
        return
        [
            .. UnpackedPositions
                .Where(x => x.Quantity > 0)
                .Select(x => new PackablePosition<TItem>(x.Item, x.Quantity)),
        ];
    }
}

internal struct UnpackedPosition<TItem>
{
    public TItem Item;
    public int Quantity;

    public static UnpackedPosition<TItem> From(PackablePosition<TItem> position)
    {
        return new UnpackedPosition<TItem> { Item = position.Item, Quantity = position.Quantity };
    }
}
