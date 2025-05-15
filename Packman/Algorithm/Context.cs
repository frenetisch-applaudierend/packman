namespace Packman;

internal sealed class Context<TItem>(List<ItemState<TItem>> items)
{
    public List<ItemState<TItem>> Items { get; } = items;

    public Dimensions ContainerDimensions { get; set; }
}

internal sealed record ItemState<TItem>(
    TItem Item,
    int Quantity,
    bool IsPacked,
    PackedCoordinates PackedCoordinates,
    int Volume
);

internal readonly record struct PackedCoordinates(
    int X,
    int Y,
    int Z,
    int Width,
    int Height,
    int Depth
);
