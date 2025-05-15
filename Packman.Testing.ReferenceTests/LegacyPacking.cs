using CromulentBisgetti.ContainerPacking;
using CromulentBisgetti.ContainerPacking.Algorithms;
using Packman.Testing.Data;
using Entities = CromulentBisgetti.ContainerPacking.Entities;

namespace Packman.Testing.ReferenceTests;

public static class LegacyPacker
{
    public static IReadOnlyList<PackingResult<TestItem, TestContainer>> Pack(
        IReadOnlyCollection<PackablePosition<TestItem>> positions,
        IReadOnlyCollection<TestContainer> containers
    )
    {
        var legacyContainers = containers.Select(MapContainer).ToList();
        var legacyItems = positions.Select(MapItem).ToList();

        var legacyResult = PackingService.Pack(
            legacyContainers,
            legacyItems,
            [(int)AlgorithmType.EB_AFIT]
        );

        var containersById = containers.ToDictionary(c => Convert.ToInt32(c.Id));
        return legacyResult.Select(r => MapResult(r, containersById)).ToList();
    }

    private static Entities.Container MapContainer(TestContainer container)
    {
        return new Entities.Container(
            id: Convert.ToInt32(container.Id),
            length: MapLength(container.Dimensions.Depth),
            width: MapLength(container.Dimensions.Width),
            height: MapLength(container.Dimensions.Height)
        );
    }

    private static Entities.Item MapItem(PackablePosition<TestItem> position)
    {
        return new Entities.Item(
            id: Convert.ToInt32(position.Item.Id),
            dim1: MapLength(position.Item.Dimensions.Depth),
            dim2: MapLength(position.Item.Dimensions.Width),
            dim3: MapLength(position.Item.Dimensions.Height),
            quantity: position.Quantity
        );
    }

    private static PackingResult<TestItem, TestContainer> MapResult(
        Entities.ContainerPackingResult result,
        IReadOnlyDictionary<int, TestContainer> containers
    )
    {
        var algResult = result.AlgorithmPackingResults.Single();
        var packedPositions = algResult.PackedItems.Select(MapPackedResultPosition).ToList();
        var unpackedPositions = algResult.UnpackedItems.Select(MapUnpackedResultPosition).ToList();

        var positions = MergePositions(packedPositions.Concat(unpackedPositions));

        return new PackingResult<TestItem, TestContainer>(
            containers[result.ContainerID],
            positions
        );
    }

    private static PackingResultPosition<TestItem> MapPackedResultPosition(Entities.Item item)
    {
        return new PackingResultPosition<TestItem>(
            Item: MapResultItem(item),
            PackedQuantity: item.Quantity,
            UnpackedQuantity: 0
        );
    }

    private static PackingResultPosition<TestItem> MapUnpackedResultPosition(Entities.Item item)
    {
        return new PackingResultPosition<TestItem>(
            Item: MapResultItem(item),
            PackedQuantity: 0,
            UnpackedQuantity: item.Quantity
        );
    }

    private static TestItem MapResultItem(Entities.Item item)
    {
        return new TestItem(
            Id: (int)(object)item.ID,
            Dimensions: new Dimensions(
                Width: Length.FromMeters((double)item.Dim2),
                Height: Length.FromMeters((double)item.Dim3),
                Depth: Length.FromMeters((double)item.Dim1)
            )
        );
    }

    private static IReadOnlyCollection<PackingResultPosition<TestItem>> MergePositions(
        IEnumerable<PackingResultPosition<TestItem>> positions
    )
    {
        var mergedPositionsByItem = new Dictionary<TestItem, PackingResultPosition<TestItem>>();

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
                UnpackedQuantity = existingPosition.UnpackedQuantity + position.UnpackedQuantity,
            };
        }

        return mergedPositionsByItem.Values;
    }

    private static decimal MapLength(Length length)
    {
        return length.Millimeters / 1000.0m;
    }
}
