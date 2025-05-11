using CromulentBisgetti.ContainerPacking;
using CromulentBisgetti.ContainerPacking.Algorithms;
using CromulentBisgetti.ContainerPacking.Entities;

namespace Packman.Tests.Integration;

public class LegacyContainerPacking
{
    public PackingResult<int> Pack(IEnumerable<PackablePosition<int>> positions, IEnumerable<Container<int>> containers)
    {
        var result = PackingService.Pack(
            containers: containers.Select(MapContainer).ToList(),
            itemsToPack: positions.Select(MapItem).ToList(),
            algorithmTypeIDs: [(int)AlgorithmType.EB_AFIT]);

        return MapResult(result);
    }

    private static Container MapContainer(Container<int> container)
    {
        throw new NotImplementedException();
    }

    private static Item MapItem(PackablePosition<int> position)
    {
        throw new NotImplementedException();
    }

    private static PackingResult<int> MapResult(IEnumerable<ContainerPackingResult> result)
    {
        throw new NotImplementedException();
    }
}