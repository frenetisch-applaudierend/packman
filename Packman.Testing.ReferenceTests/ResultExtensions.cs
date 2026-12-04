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

    public static long PackedVolume<TItem, TContainer>(this PackingResult<TItem, TContainer> result)
        where TItem : IItem
        where TContainer : IContainer =>
        result.PackedItems.Sum(packed => Volume(packed.Orientation));

    /// <summary>
    /// The share of the volume of all items, packed or not, that is packed, as the corpus
    /// records it.
    /// </summary>
    public static double PackedItemsVolumeFactor<TItem, TContainer>(
        this PackingResult<TItem, TContainer> result
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        var unpackedVolume = result.UnpackedPositions.Sum(position =>
            position.Quantity * Volume(position.Item.Dimensions)
        );
        var packedVolume = result.PackedVolume();

        return (double)packedVolume / (packedVolume + unpackedVolume);
    }

    private static long Volume(Dimensions dimensions) =>
        (long)dimensions.Width.Millimeters
        * dimensions.Height.Millimeters
        * dimensions.Depth.Millimeters;
}
