namespace Packman;

public class UnpackedItems<TItem>
    where TItem : IItem
{
    private readonly UnpackedPosition[] unpackedPositions;

    public UnpackedItems(IEnumerable<PackablePosition<TItem>> packablePositions)
    {
        unpackedPositions = [.. packablePositions.Select(UnpackedPosition.From)];
    }

    private UnpackedItems(UnpackedPosition[] unpackedPositions)
    {
        this.unpackedPositions = unpackedPositions;
    }

    public int Count => unpackedPositions.Sum(p => p.Quantity);

    public IEnumerable<TItem> Items => unpackedPositions.Select(x => x.Item);

    public IReadOnlyList<PackablePosition<TItem>> CollectPackablePositions()
    {
        return
        [
            .. unpackedPositions
                .Where(x => x.Quantity > 0)
                .Select(x => new PackablePosition<TItem>(x.Item, x.Quantity)),
        ];
    }

    public UnpackedItems<TItem> Clone()
    {
        var clonedPositions = new UnpackedPosition[unpackedPositions.Length];
        Array.Copy(unpackedPositions, clonedPositions, unpackedPositions.Length);

        return new UnpackedItems<TItem>(clonedPositions);
    }

    private struct UnpackedPosition
    {
        public TItem Item { get; init; }
        public int Quantity { get; set; }

        public static UnpackedPosition From(PackablePosition<TItem> position)
        {
            return new UnpackedPosition { Item = position.Item, Quantity = position.Quantity };
        }
    }
}
