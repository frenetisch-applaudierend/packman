namespace Packman;

public class EbAfitPacking : IPackingAlgorithm
{
    public IReadOnlyList<ContainerPackingResult<TId>> Pack<TId>(
        IEnumerable<PackablePosition<TId>> positions,
        IEnumerable<Container<TId>> containers)
    {
        return [];
    }
}