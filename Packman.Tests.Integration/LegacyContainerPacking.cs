using CromulentBisgetti.ContainerPacking;
using CromulentBisgetti.ContainerPacking.Algorithms;
using CromulentBisgetti.ContainerPacking.Entities;

namespace Packman.Tests.Integration;

public class LegacyContainerPacking
{
    public IReadOnlyList<ContainerPackingResult<int>> Pack(
        IReadOnlyCollection<PackablePosition<int>> positions,
        IReadOnlyCollection<Container<int>> containers)
    {
        var result = PackingService.Pack(
            containers: containers.Select(MapContainer).ToList(),
            itemsToPack: positions.Select(MapItem).ToList(),
            algorithmTypeIDs: [(int)AlgorithmType.EB_AFIT]);

        var containersById = containers.ToDictionary(c => c.Id);

        return result.Select(r => MapResult(r, containersById)).ToList();
    }

    private static Container MapContainer(Container<int> container)
    {
        return new Container(
            id: container.Id,
            length: MapLength(container.Dimensions.Depth),
            width: MapLength(container.Dimensions.Width),
            height: MapLength(container.Dimensions.Height));
    }

    private static Item MapItem(PackablePosition<int> position)
    {
        return new Item(
            id: position.Item.Id,
            dim1: MapLength(position.Item.Dimensions.Depth),
            dim2: MapLength(position.Item.Dimensions.Width),
            dim3: MapLength(position.Item.Dimensions.Height),
            quantity: position.Quantity);
    }

    private static ContainerPackingResult<int> MapResult(
        ContainerPackingResult result,
        IReadOnlyDictionary<int, Container<int>> containers)
    {
        var algResult = result.AlgorithmPackingResults.Single();
        var packedPositions = algResult.PackedItems.Select(MapPackedResultPosition).ToList();
        var unpackedPositions = algResult.UnpackedItems.Select(MapUnpackedResultPosition).ToList();

        var positions = MergePositions(packedPositions.Concat(unpackedPositions));

        return new ContainerPackingResult<int>(containers[result.ContainerID], positions);
    }

    private static PackingResultPosition<int> MapPackedResultPosition(Item item)
    {
        return new PackingResultPosition<int>(
            Item: MapResultItem(item),
            PackedQuantity: item.Quantity,
            UnpackedQuantity: 0);
    }

    private static PackingResultPosition<int> MapUnpackedResultPosition(Item item)
    {
        return new PackingResultPosition<int>(
            Item: MapResultItem(item),
            PackedQuantity: 0,
            UnpackedQuantity: item.Quantity);
    }

    private static Item<int> MapResultItem(Item item)
    {
        return new Item<int>(
            Id: item.ID,
            Dimensions: new Dimensions(
                Width: Length.FromMeters((double)item.Dim2),
                Height: Length.FromMeters((double)item.Dim3),
                Depth: Length.FromMeters((double)item.Dim1)));
    }

    private static IReadOnlyCollection<PackingResultPosition<int>> MergePositions(IEnumerable<PackingResultPosition<int>> positions)
    {
        var mergedPositionsByItem = new Dictionary<Item<int>, PackingResultPosition<int>>();

        foreach (var position in positions)
        {
            if (mergedPositionsByItem.TryAdd(position.Item, position))
            {
                continue;
            }

            var existingPosition = mergedPositionsByItem[position.Item];
            mergedPositionsByItem[position.Item] = existingPosition with
            {
                PackedQuantity = existingPosition.PackedQuantity + position.PackedQuantity,
                UnpackedQuantity = existingPosition.UnpackedQuantity + position.UnpackedQuantity
            };
        }

        return mergedPositionsByItem.Values;
    }

    private static decimal MapLength(Length length)
    {
        return length.Millimeters / 1000.0m;
    }
}