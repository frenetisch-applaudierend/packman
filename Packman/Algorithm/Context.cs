using Packman.Models;

namespace Packman;

internal static class Context
{
    public static Context<TItem, TContainer> Initialize<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> items,
        TContainer container
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        throw new NotImplementedException();
    }

    // private static Context<TItem> Initialize<TItem>(IEnumerable<PackablePosition<TItem>> positions)
    //     where TItem : IItem
    // {
    //     var items = positions
    //         .Select(position => new ItemState<TItem>(
    //             Item: position.Item,
    //             Quantity: position.Quantity,
    //             IsPacked: false,
    //             PackedCoordinates: default,
    //             Volume: position.Item.Dimensions.VolumeInMm3
    //         ))
    //         .ToList();

    //     return new Context<TItem>(items);
    // }
}

internal sealed class Context<TItem, TContainer>
{
    public IEnumerable<IterationContext<TItem, TContainer>> Iterations()
    {
        throw new NotImplementedException();
    }
}

internal sealed class IterationContext<TItem, TContainer>
{
    public TContainer Container { get; }
    public Dimensions ContainerOrientation { get; }
    public Length CurrentLayerHeight { get; set; }
    public Length RemainingPackableHeight { get; set; }
    public List<UnpackedPosition<TItem>> UnpackedPositions { get; }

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
}
