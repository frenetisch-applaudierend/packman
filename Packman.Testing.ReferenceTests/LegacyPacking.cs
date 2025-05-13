using CromulentBisgetti.ContainerPacking;
using CromulentBisgetti.ContainerPacking.Algorithms;
using Entities = CromulentBisgetti.ContainerPacking.Entities;

namespace Packman.Testing.ReferenceTests;

public class LegacyPacking : IPackingAlgorithm
{
    public IReadOnlyList<ContainerPackingResult<TId>> Pack<TId>(
        IReadOnlyCollection<PackablePosition<TId>> positions,
        IReadOnlyCollection<Container<TId>> containers)
    {
        var legacyContainers = containers.Select(MapContainer).ToList();
        var legacyItems = positions.Select(MapItem).ToList();

        var legacyResult = PackingService.Pack(legacyContainers, legacyItems, [(int)AlgorithmType.EB_AFIT]);

        var containersById = containers.ToDictionary(c => Convert.ToInt32(c.Id));
        return legacyResult.Select(r => MapResult(r, containersById)).ToList();
    }

    private static Entities.Container MapContainer<TId>(Container<TId> container)
    {
        return new Entities.Container(
            id: Convert.ToInt32(container.Id),
            length: MapLength(container.Dimensions.Depth),
            width: MapLength(container.Dimensions.Width),
            height: MapLength(container.Dimensions.Height));
    }

    private static Entities.Item MapItem<TId>(PackablePosition<TId> position)
    {
        return new Entities.Item(
            id: Convert.ToInt32(position.Item.Id),
            dim1: MapLength(position.Item.Dimensions.Depth),
            dim2: MapLength(position.Item.Dimensions.Width),
            dim3: MapLength(position.Item.Dimensions.Height),
            quantity: position.Quantity);
    }

    private static ContainerPackingResult<TId> MapResult<TId>(
        Entities.ContainerPackingResult result,
        IReadOnlyDictionary<int, Container<TId>> containers)
    {
        var algResult = result.AlgorithmPackingResults.Single();
        var packedPositions = algResult.PackedItems.Select(MapPackedResultPosition<TId>).ToList();
        var unpackedPositions = algResult.UnpackedItems.Select(MapUnpackedResultPosition<TId>).ToList();

        var positions = MergePositions(packedPositions.Concat(unpackedPositions));

        return new ContainerPackingResult<TId>(containers[result.ContainerID], positions);
    }

    private static PackingResultPosition<TId> MapPackedResultPosition<TId>(Entities.Item item)
    {
        return new PackingResultPosition<TId>(
            Item: MapResultItem<TId>(item),
            PackedQuantity: item.Quantity,
            UnpackedQuantity: 0);
    }

    private static PackingResultPosition<TId> MapUnpackedResultPosition<TId>(Entities.Item item)
    {
        return new PackingResultPosition<TId>(
            Item: MapResultItem<TId>(item),
            PackedQuantity: 0,
            UnpackedQuantity: item.Quantity);
    }

    private static Item<TId> MapResultItem<TId>(Entities.Item item)
    {
        return new Item<TId>(
            Id: (TId)(object)item.ID,
            Dimensions: new Dimensions(
                Width: Length.FromMeters((double)item.Dim2),
                Height: Length.FromMeters((double)item.Dim3),
                Depth: Length.FromMeters((double)item.Dim1)));
    }

    private static IReadOnlyCollection<PackingResultPosition<TId>> MergePositions<TId>(IEnumerable<PackingResultPosition<TId>> positions)
    {
        var mergedPositionsByItem = new Dictionary<Item<TId>, PackingResultPosition<TId>>();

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