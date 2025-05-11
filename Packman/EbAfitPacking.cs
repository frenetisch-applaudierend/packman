namespace Packman;

public class EbAfitPacking : IPackingAlgorithm
{
    public PackingResult<TId> Pack<TId>(
        IEnumerable<PackablePosition<TId>> positions,
        IEnumerable<Container<TId>> containers)
    {
        return new PackingResult<TId>(Positions: []);
    }
}