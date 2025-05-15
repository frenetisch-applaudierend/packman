using Packman.Models;

namespace Packman;

public sealed record PackingResult<TItem, TContainer>
    where TContainer : IContainer
    where TItem : IItem
{
    internal PackingResult(
        TContainer container,
        Dimensions containerOrientation,
        IReadOnlyList<PackedItem<TItem>> packedItems,
        IReadOnlyList<PackablePosition<TItem>> unpackedPositions
    )
    {
        Container = container;
        ContainerOrientation = containerOrientation;
        PackedItems = packedItems;
        UnpackedPositions = unpackedPositions;
    }

    public TContainer Container { get; }

    public Dimensions ContainerOrientation { get; }

    public IReadOnlyList<PackedItem<TItem>> PackedItems { get; }

    public IReadOnlyList<PackablePosition<TItem>> UnpackedPositions { get; }

    public bool Equals(PackingResult<TItem, TContainer>? other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other))
            return true;

        return Container.Equals(other.Container)
            && PackedItems.SequenceEqual(other.PackedItems)
            && UnpackedPositions.SequenceEqual(other.UnpackedPositions);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Container, PackedItems, UnpackedPositions);
    }
}

public sealed record PackedItem<TItem>(TItem Item, Location Location, Dimensions Dimensions);
