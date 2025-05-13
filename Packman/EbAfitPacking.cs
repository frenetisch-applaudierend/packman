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
        var context = Initialize(positions);

        foreach (var containerDimensions in UniqueOrientations(container.Dimensions))
        {
            context.ContainerDimensions = containerDimensions;

            ListCandidateLayers(context);

            throw new NotImplementedException();
        }

        throw new NotImplementedException();

        static IEnumerable<Dimensions> UniqueOrientations(Dimensions dimensions)
        {
            return AllOrientations(dimensions).Distinct();

            static IEnumerable<Dimensions> AllOrientations(Dimensions dimensions)
            {
                yield return dimensions;
                yield return new Dimensions(dimensions.Width, dimensions.Depth, dimensions.Height);
                yield return new Dimensions(dimensions.Height, dimensions.Width, dimensions.Depth);
                yield return new Dimensions(dimensions.Height, dimensions.Depth, dimensions.Width);
                yield return new Dimensions(dimensions.Depth, dimensions.Width, dimensions.Height);
                yield return new Dimensions(dimensions.Depth, dimensions.Height, dimensions.Width);
            }
        }
    }

    private static Context<TId> Initialize<TId>(
        IEnumerable<PackablePosition<TId>> positions)
    {
        var items = positions.Select(
                position => new ItemState<TId>(
                    Item: position.Item,
                    Quantity: position.Quantity,
                    IsPacked: false,
                    PackedCoordinates: default,
                    Volume: position.Item.Dimensions.VolumeInMm3))
            .ToList();

        return new Context<TId>(items);
    }

    private static void ListCandidateLayers<TId>(Context<TId> context)
    {
        foreach (var itemState in context.Items)
        {
            foreach (var itemDimensions in ItemOrientations(itemState.Item.Dimensions))
            {
                if (!Fits(itemDimensions, context.ContainerDimensions))
                {
                    continue;
                }

                throw new NotImplementedException();
            }
        }

        static IEnumerable<Dimensions> ItemOrientations(Dimensions dimensions)
        {
            yield return dimensions;
            yield return new Dimensions(dimensions.Height, dimensions.Width, dimensions.Depth);
            yield return new Dimensions(dimensions.Depth, dimensions.Width, dimensions.Height);
        }

        static bool Fits(Dimensions itemDimensions, Dimensions containerDimensions)
        {
            if (itemDimensions.Height > containerDimensions.Height)
            {
                return false;
            }

            if ((itemDimensions.Width > containerDimensions.Width || itemDimensions.Depth > containerDimensions.Depth) &&
                (itemDimensions.Width > containerDimensions.Depth || itemDimensions.Depth > containerDimensions.Width))
            {
                return false;
            }

            return true;
        }
    }

    private class Context<TId>(List<ItemState<TId>> items)
    {
        public List<ItemState<TId>> Items { get; } = items;

        public Dimensions ContainerDimensions { get; set; }
    }

    private record ItemState<TId>(
        Item<TId> Item,
        int Quantity,
        bool IsPacked,
        PackedCoordinates PackedCoordinates,
        int Volume);

    private readonly record struct PackedCoordinates(int X, int Y, int Z, int Width, int Height, int Depth);
}