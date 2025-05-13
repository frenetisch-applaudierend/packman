namespace Packman;

public sealed class EbAfitPacking : IPackingAlgorithm
{
    public IReadOnlyList<ContainerPackingResult<TId>> Pack<TId>(
        IReadOnlyCollection<PackablePosition<TId>> positions,
        IReadOnlyCollection<Container<TId>> containers)
    {
        return containers.Select(container => Pack(positions, container)).ToList();
    }

    private ContainerPackingResult<TId> Pack<TId>(
        IEnumerable<PackablePosition<TId>> positions,
        Container<TId> container)
    {
        var resultPositions = positions.Select(p => new PackingResultPosition<TId>(p.Item, p.Quantity, 0));
        return new ContainerPackingResult<TId>(container, resultPositions);
    }
}