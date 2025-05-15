namespace Packman;

public sealed record PackingResult<TItem, TContainer>
    where TContainer : IContainer
    where TItem : IItem
{
    public PackingResult(TContainer container, IEnumerable<PackingResultPosition<TItem>> positions)
    {
        Container = container;
        Positions = [.. positions];
    }

    public TContainer Container { get; }

    public IReadOnlyList<PackingResultPosition<TItem>> Positions { get; }

    public bool Equals(PackingResult<TItem, TContainer>? other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other))
            return true;

        return Container.Equals(other.Container) && Positions.SequenceEqual(other.Positions);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Container, Positions);
    }
}

public sealed record PackingResultPosition<TItem>(
    TItem Item,
    int PackedQuantity,
    int UnpackedQuantity
)
    where TItem : IItem;
