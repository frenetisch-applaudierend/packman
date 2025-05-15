namespace Packman;

public sealed class EbAfitPacking : IPackingAlgorithm
{
    public IReadOnlyList<ContainerPackingResult<TId>> Pack<TId>(
        IReadOnlyCollection<PackablePosition<TId>> positions,
        IReadOnlyCollection<Container<TId>> containers)
    {
        return containers.Select(container => Pack(positions, container)).ToList();
    }

    private static ContainerPackingResult<TId> Pack<TId>(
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
        // TODO: Check if SortedSet is usable here
        var layers = new List<LayerCandidate>(capacity: context.Items.Count);

        foreach (var itemDimensions in context.Items
                     .SelectMany(AllOrientations)
                     .Where(dim => Fits(dim, context.ContainerDimensions))
                     .DistinctBy(dim => dim.Height))
        {
            var layerScore = context.Items.Sum(item => Score(item, itemDimensions.Height));
            var layerCandidate = new LayerCandidate(itemDimensions.Height, layerScore);
            
            layers.Add(layerCandidate);
        }

        layers.Sort((c1, c2) => c1.Score.CompareTo(c2.Score));
        
        return;

        static IEnumerable<Dimensions> AllOrientations(ItemState<TId> itemState)
        {
            var dimensions = itemState.Item.Dimensions;

            yield return dimensions;
            yield return new Dimensions(dimensions.Height, dimensions.Width, dimensions.Depth);
            yield return new Dimensions(dimensions.Depth, dimensions.Width, dimensions.Height);
        }

        static bool Fits(Dimensions itemDimensions, Dimensions containerDimensions)
        {
            return itemDimensions.Height <= containerDimensions.Height &&
                   ((itemDimensions.Width <= containerDimensions.Width && itemDimensions.Depth <= containerDimensions.Depth) ||
                    (itemDimensions.Width <= containerDimensions.Depth && itemDimensions.Depth <= containerDimensions.Width));
        }
        
        static int Score(ItemState<TId> item, Length candidateHeight)
        {
            var score1 = item.Item.Dimensions.Width.DifferenceTo(candidateHeight);
            var score2 = item.Item.Dimensions.Height.DifferenceTo(candidateHeight);
            var score3 = item.Item.Dimensions.Depth.DifferenceTo(candidateHeight);
            
            return Math.Min(score1.Millimeters, Math.Min(score2.Millimeters, score3.Millimeters));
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

    private record LayerCandidate(Length Height, int Score);
}