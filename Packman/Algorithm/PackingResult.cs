namespace Packman;

public sealed record PackingResult<TItem, TContainer>(
    TContainer Container,
    Dimensions ContainerOrientation,
    IReadOnlyList<PackedItem<TItem>> PackedItems,
    IReadOnlyList<PackablePosition<TItem>> UnpackedPositions
)
    where TContainer : IContainer
    where TItem : IItem
{
    public bool IsCompletelyPacked => UnpackedPositions.Count == 0;

    public bool Equals(PackingResult<TItem, TContainer>? other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other))
            return true;

        return Container.Equals(other.Container)
            && ContainerOrientation.Equals(other.ContainerOrientation)
            && PackedItems.SequenceEqual(other.PackedItems)
            && UnpackedPositions.SequenceEqual(other.UnpackedPositions);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Container, ContainerOrientation, PackedItems, UnpackedPositions);
    }
}

public sealed record PackedItem<TItem>(TItem Item, Location Location, Dimensions Orientation);

public static class PackingResults
{
    public static IComparer<PackingResult<TItem, TContainer>> RankByPackedItemsCount<
        TItem,
        TContainer
    >()
        where TItem : IItem
        where TContainer : IContainer
    {
        return Comparer<PackingResult<TItem, TContainer>>.Create(
            (x, y) => x.PackedItems.Count.CompareTo(y.PackedItems.Count)
        );
    }
}
