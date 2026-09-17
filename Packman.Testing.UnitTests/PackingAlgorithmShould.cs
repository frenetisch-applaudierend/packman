using Packman.Algorithm;
using Shouldly;

namespace Packman.Testing.UnitTests;

public class PackingAlgorithmShould
{
    [Fact]
    public void Pack_FillEachLayerBeforeStartingTheNextOnTopOfIt()
    {
        var cube = Box(50.cm(), 50.cm(), 50.cm());
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        var result = Pack(container, initialLayerHeight: 50.cm(), (cube, 8));

        result
            .PackedItems.Select(p => p.Location)
            .ShouldBe([
                new Location(0.cm(), 0.cm(), 0.cm()),
                new Location(50.cm(), 0.cm(), 0.cm()),
                new Location(0.cm(), 0.cm(), 50.cm()),
                new Location(50.cm(), 0.cm(), 50.cm()),
                new Location(0.cm(), 50.cm(), 0.cm()),
                new Location(50.cm(), 50.cm(), 0.cm()),
                new Location(0.cm(), 50.cm(), 50.cm()),
                new Location(50.cm(), 50.cm(), 50.cm()),
            ]);
        result.IsCompletelyPacked.ShouldBeTrue();
    }

    [Fact]
    public void Pack_ReportWhatDoesNotFitAsUnpacked()
    {
        var cube = Box(50.cm(), 50.cm(), 50.cm());
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        var result = Pack(container, initialLayerHeight: 50.cm(), (cube, 10));

        result.PackedItems.Count.ShouldBe(8);
        result.UnpackedPositions.ShouldBe([new PackablePosition<Item>(cube, 2)]);
    }

    [Fact]
    public void Pack_SizeEachFollowingLayerForTheItemsStillToBePacked()
    {
        var thin = Box(100.cm(), 10.cm(), 100.cm());
        var thick = Box(100.cm(), 20.cm(), 100.cm());
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        var result = Pack(container, initialLayerHeight: 10.cm(), (thin, 1), (thick, 1));

        result.PackedItems.ShouldBe([
            new PackedItem<Item>(thin, Location.Zero, thin.Dimensions),
            new PackedItem<Item>(thick, new Location(0.cm(), 10.cm(), 0.cm()), thick.Dimensions),
        ]);
    }

    [Fact]
    public void Pack_NestALayerAboveTheShorterItemsInFrontOfTheOversizedOnes()
    {
        // The 10 cm layer takes the front strip first. Nothing else fits its height, so the
        // shorter of the two oversized items grows the layer to 15 cm from the sole remaining
        // gap, and the taller one grows it to 30 cm beside it. That leaves the space above the
        // front strip, from the original 10 cm up to 30 cm, for a nested layer, which one of the
        // last items exactly fits. The other would fit beside it only by reaching back into the
        // oversized items, so it has to wait for the next layer.
        var frontStrip = Box(100.cm(), 10.cm(), 20.cm());
        var shorterOversized = Box(50.cm(), 15.cm(), 40.cm());
        var tallerOversized = Box(50.cm(), 30.cm(), 40.cm());
        var nested = Box(60.cm(), 20.cm(), 20.cm());
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 60.cm()));

        var result = Pack(
            container,
            initialLayerHeight: 10.cm(),
            (frontStrip, 1),
            (shorterOversized, 1),
            (tallerOversized, 1),
            (nested, 2)
        );

        result.PackedItems.ShouldBe([
            new PackedItem<Item>(frontStrip, Location.Zero, frontStrip.Dimensions),
            new PackedItem<Item>(
                shorterOversized,
                new Location(0.cm(), 0.cm(), 20.cm()),
                shorterOversized.Dimensions
            ),
            new PackedItem<Item>(
                tallerOversized,
                new Location(50.cm(), 0.cm(), 20.cm()),
                tallerOversized.Dimensions
            ),
            // Sized by the taller oversized item: a 5 cm nested layer, sized by the first
            // oversized item alone, could not take it, and it would start a new layer at 30 cm.
            new PackedItem<Item>(nested, new Location(0.cm(), 10.cm(), 0.cm()), nested.Dimensions),
            new PackedItem<Item>(
                nested,
                new Location(0.cm(), 30.cm(), 0.cm()),
                new Dimensions(20.cm(), 60.cm(), 20.cm())
            ),
        ]);
    }

    [Fact]
    public void Pack_StartTheNextLayerAboveTheTallestOversizedItem()
    {
        // The first oversized item sits at the front of the layer, so there are no shorter items
        // to nest a layer above, and the next layer starts at the height of the taller one.
        var shorterOversized = Box(100.cm(), 15.cm(), 20.cm());
        var tallerOversized = Box(100.cm(), 30.cm(), 40.cm());
        var nextLayer = Box(100.cm(), 40.cm(), 60.cm());
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 60.cm()));

        var result = Pack(
            container,
            initialLayerHeight: 10.cm(),
            (shorterOversized, 1),
            (tallerOversized, 1),
            (nextLayer, 1)
        );

        result.PackedItems.ShouldBe([
            new PackedItem<Item>(shorterOversized, Location.Zero, shorterOversized.Dimensions),
            new PackedItem<Item>(
                tallerOversized,
                new Location(0.cm(), 0.cm(), 20.cm()),
                tallerOversized.Dimensions
            ),
            new PackedItem<Item>(
                nextLayer,
                new Location(0.cm(), 30.cm(), 0.cm()),
                nextLayer.Dimensions
            ),
        ]);
    }

    [Fact]
    public void Pack_ThrowWhenCancelled()
    {
        var cube = Box(50.cm(), 50.cm(), 50.cm());
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        Should.Throw<OperationCanceledException>(() =>
            PackingAlgorithm<Item, Container>.Pack(
                new Iteration(container.Dimensions, 50.cm(), WallGapAlignment.PreferNeighbour),
                [new PackablePosition<Item>(cube, 1)],
                container,
                new CancellationToken(canceled: true)
            )
        );
    }

    private static PackingResult<Item, Container> Pack(
        Container container,
        Length initialLayerHeight,
        params (Item Item, int Quantity)[] positions
    )
    {
        return PackingAlgorithm<Item, Container>.Pack(
            new Iteration(
                container.Dimensions,
                initialLayerHeight,
                WallGapAlignment.PreferNeighbour
            ),
            [.. positions.Select(p => new PackablePosition<Item>(p.Item, p.Quantity))],
            container,
            TestContext.Current.CancellationToken
        );
    }

    private static Item Box(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(width, height, depth));
    }
}
