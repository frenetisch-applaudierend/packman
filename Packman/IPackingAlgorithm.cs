namespace Packman;

public interface IPackingAlgorithm
{
    IReadOnlyList<ContainerPackingResult<TId>> Pack<TId>(
        IReadOnlyCollection<PackablePosition<TId>> positions,
        IReadOnlyCollection<Container<TId>> containers);
}

public sealed record PackablePosition<TId>(Item<TId> Item, int Quantity);

public sealed record ContainerPackingResult<TId>
{
    public ContainerPackingResult(Container<TId> container, IEnumerable<PackingResultPosition<TId>> positions)
    {
        Container = container;
        Positions = positions.ToArray();
    }

    public Container<TId> Container { get; }

    public IReadOnlyList<PackingResultPosition<TId>> Positions { get; }

    public bool Equals(ContainerPackingResult<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Container == other.Container && Positions.SequenceEqual(other.Positions);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Container, Positions);
    }
}

public sealed record PackingResultPosition<TId>(Item<TId> Item, int PackedQuantity, int UnpackedQuantity);

public sealed record Item<TId>(TId Id, Dimensions Dimensions);

public sealed record Container<TId>(TId Id, Dimensions Dimensions);