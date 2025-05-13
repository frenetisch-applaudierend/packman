using CromulentBisgetti.ContainerPacking;
using CromulentBisgetti.ContainerPacking.Algorithms;
using Entities = CromulentBisgetti.ContainerPacking.Entities;

namespace Packman.Testing.ReferenceTests;

public class LegacyPacking : IPackingAlgorithm
{
    public IReadOnlyList<ContainerPackingResult<TId>> Pack<TId>(IEnumerable<PackablePosition<TId>> positions, IEnumerable<Container<TId>> containers)
    {
        var legacyContainers = containers.Select(MapContainer).ToList();
        var legacyItems = positions.Select(MapItem).ToList();

        var legacyResult = PackingService.Pack(legacyContainers, legacyItems, [(int)AlgorithmType.EB_AFIT]);

        return legacyResult.Select(MapResult<TId>).ToList();
    }

    private static Entities.Container MapContainer<TId>(Container<TId> container)
    {
        throw new NotImplementedException();
    }

    private static Entities.Item MapItem<TId>(PackablePosition<TId> position)
    {
        throw new NotImplementedException();
    }

    private static ContainerPackingResult<TId> MapResult<TId>(Entities.ContainerPackingResult result)
    {
        throw new NotImplementedException();
    }
}