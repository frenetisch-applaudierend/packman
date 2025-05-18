using System.Diagnostics;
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
        var packedItems = algResult.PackedItems.Select(MapPackedItem).ToList();
        var unpackedPositions = algResult.UnpackedItems.Select(MapPackablePosition).ToList();

        return new PackingResult<TestItem, TestContainer>(
            Container: containers[result.ContainerID],
            ContainerOrientation: default,
            PackedItems: packedItems,
            UnpackedPositions: unpackedPositions
        );
    }

    private static PackedItem<TestItem> MapPackedItem(Entities.Item item)
    {
        Debug.Assert(item.IsPacked, "Item should be packed");
        Debug.Assert(item.Quantity == 1, "Item should be packed in a single position");

        var location = new Location(
            X: MapLength(item.CoordX),
            Y: MapLength(item.CoordY),
            Z: MapLength(item.CoordZ)
        );
        var dimensions = new Dimensions(
            Width: MapLength(item.PackDimX),
            Height: MapLength(item.PackDimY),
            Depth: MapLength(item.PackDimZ)
        );

        return new PackedItem<TestItem>(
            Item: MapResultItem(item),
            Location: location,
            Dimensions: dimensions
        );
    }

    private static PackablePosition<TestItem> MapPackablePosition(Entities.Item item)
    {
        return new PackablePosition<TestItem>(Item: MapResultItem(item), Quantity: item.Quantity);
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

    private static decimal MapLength(Length length)
    {
        return length.Millimeters / 1000.0m;
    }

    private static Length MapLength(decimal length)
    {
        return Length.FromMeters((double)length);
    }
}
