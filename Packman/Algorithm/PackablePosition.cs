namespace Packman;

public sealed class PackablePosition<TItem>(TItem item, int quantity)
    where TItem : IItem
{
    public TItem Item { get; } = item;
    public int Quantity { get; } = quantity;
}
