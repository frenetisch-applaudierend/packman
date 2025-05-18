namespace Packman.Testing.ReferenceTests;

internal static class ResultExtensions
{
    public static int TotalItemsCount<TItem, TContainer>(
        this PackingResult<TItem, TContainer> result
    )
        where TItem : IItem
        where TContainer : IContainer =>
        result.PackedItems.Count + result.UnpackedPositions.Sum(p => p.Quantity);

    public static int PackedItemsCount<TItem, TContainer>(
        this PackingResult<TItem, TContainer> result
    )
        where TItem : IItem
        where TContainer : IContainer => result.PackedItems.Count;
}
