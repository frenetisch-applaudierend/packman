using System.Diagnostics;

namespace Packman;

public static partial class Packer
{
    public static PackingResult<TItem, TContainer> PackOptimal<TItem, TContainer>(
        IReadOnlyCollection<PackablePosition<TItem>> positions,
        TContainer container,
        IComparer<PackingResult<TItem, TContainer>>? resultComparer = null
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        resultComparer ??= new NoComparer<TItem, TContainer>();

        PackingResult<TItem, TContainer>? bestResult = null;

        foreach (var iteration in Context.Initialize(positions, container).Iterations())
        {
            var iterationResult = Pack(iteration);
            if (resultComparer.Compare(iterationResult, bestResult) < 0)
            {
                bestResult = iterationResult;
            }
        }

        Debug.Assert(bestResult is not null);
        return bestResult;
    }

    private static PackingResult<TItem, TContainer> Pack<TItem, TContainer>(
        IterationContext<TItem, TContainer> iteration
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        List<PackedItem<TItem>> packedItems = [];

        while (
            iteration.RemainingContainerDimensions.Height > Length.Zero
            && PackLayer(iteration) is Layer<TItem> layer
        )
        {
            packedItems.AddRange(layer.PackedItems);

            iteration.RemainingPackableHeight -= layer.Height;
            iteration.CurrentLayerHeight = LayerCandidate
                .FindBest(iteration.UnpackedPositions, iteration.RemainingContainerDimensions)
                .Height;
        }

        return new PackingResult<TItem, TContainer>(
            Container: iteration.Container,
            ContainerOrientation: iteration.ContainerOrientation,
            PackedItems: packedItems,
            UnpackedPositions: iteration.CollectUnpackedPositions()
        );
    }

    private static Layer<TItem>? PackLayer<TItem, TContainer>(
        IterationContext<TItem, TContainer> iteration
    )
        where TItem : IItem
        where TContainer : IContainer
    {
        throw new NotImplementedException();
    }
}

file sealed class NoComparer<TItem, TContainer> : IComparer<PackingResult<TItem, TContainer>>
    where TContainer : IContainer
    where TItem : IItem
{
    public int Compare(PackingResult<TItem, TContainer>? x, PackingResult<TItem, TContainer>? y)
    {
        return 0;
    }
}
