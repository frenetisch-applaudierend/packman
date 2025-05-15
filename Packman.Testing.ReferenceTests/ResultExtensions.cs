namespace Packman.Testing.ReferenceTests;

internal static class ResultExtensions
{
    public static int TotalItemsCount<TItem, TContainer>(
        this PackingResult<TItem, TContainer> result
    )
        where TItem : IItem
        where TContainer : IContainer =>
        result.Positions.Sum(p => p.PackedQuantity + p.UnpackedQuantity);

    public static int PackedItemsCount<TItem, TContainer>(
        this PackingResult<TItem, TContainer> result
    )
        where TItem : IItem
        where TContainer : IContainer => result.Positions.Sum(p => p.PackedQuantity);
}
