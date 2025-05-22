namespace Packman;

internal sealed class Layer<TItem>(Length height)
    where TItem : IItem
{
    private readonly List<PackedItem<TItem>> packedItems = [];

    public IReadOnlyList<PackedItem<TItem>> PackedItems => packedItems;
    public Length Height { get; } = height;
}

internal readonly record struct Gap(Dimensions Dimensions, Length MaxDepth, Length MaxHeight);
