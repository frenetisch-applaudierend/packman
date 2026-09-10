using Shouldly;

namespace Packman.Testing.UnitTests;

public class LayerCandidateShould
{
    private static readonly Dimensions RoomyContainer = new(100.cm(), 100.cm(), 100.cm());

    [Fact]
    public void FindBest_StandTheLastItemTypeOnItsWidthWhenEveryHeightTies()
    {
        // With a single item type left, each of its dimensions matches one of its own exactly,
        // so all three heights score zero and the enumeration order decides.
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>> { new(item, 5) };

        var best = LayerCandidate.FindBest(positions, RoomyContainer);

        best.Height.ShouldBe(10.cm());
        best.Score.ShouldBe(0);
    }

    [Fact]
    public void FindBest_PreferALowerScoreOverEnumerationOrder()
    {
        var first = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var second = new Item(new Dimensions(50.cm(), 20.cm(), 60.cm()));
        var positions = new List<PackablePosition<Item>> { new(first, 1), new(second, 5) };

        var best = LayerCandidate.FindBest(positions, RoomyContainer);

        best.Height.ShouldBe(20.cm());
        best.Score.ShouldBe(0);
    }

    [Fact]
    public void FindAll_SkipHeightsWhoseFootprintDoesNotFit()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>> { new(item, 1) };
        var narrowContainer = new Dimensions(25.cm(), 100.cm(), 15.cm());

        // Only standing on its depth leaves a footprint (10 x 20) that fits 25 x 15.
        var heights = LayerCandidate.FindAll(positions, narrowContainer).Select(c => c.Height);

        heights.ShouldBe([30.cm()]);
    }

    [Fact]
    public void FindAll_SkipHeightsTallerThanTheAvailableHeight()
    {
        var item = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>> { new(item, 1) };
        var lowContainer = new Dimensions(100.cm(), 25.cm(), 100.cm());

        var heights = LayerCandidate.FindAll(positions, lowContainer).Select(c => c.Height);

        heights.ShouldBe([10.cm(), 20.cm()]);
    }

    [Fact]
    public void FindAll_ScoreEachItemByItsDimensionClosestToTheHeight()
    {
        // Scores are in millimeters. Against 25 cm, the box's closest dimensions are 20 and
        // 30 cm, 5 cm off either way; its 10 cm dimension doesn't count.
        var box = new Item(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        var cube = new Item(new Dimensions(25.cm(), 25.cm(), 25.cm()));
        var positions = new List<PackablePosition<Item>> { new(box, 1), new(cube, 1) };

        var candidates = LayerCandidate.FindAll(positions, RoomyContainer);

        // Equal scores keep the order the heights were offered in: the box's width, height and
        // depth, then the cube's single distinct height.
        candidates.ShouldBe([
            new LayerCandidate(20.cm(), 50),
            new LayerCandidate(30.cm(), 50),
            new LayerCandidate(25.cm(), 50),
            new LayerCandidate(10.cm(), 150),
        ]);
    }

    [Fact]
    public void FindAll_WeightEachItemsScoreByItsRemainingQuantity()
    {
        var small = new Item(new Dimensions(10.cm(), 10.cm(), 10.cm()));
        var large = new Item(new Dimensions(30.cm(), 30.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>> { new(small, 1), new(large, 5) };

        var candidates = LayerCandidate.FindAll(positions, RoomyContainer);

        // A 10 cm layer misfits five large cubes by 20 cm each, a 30 cm one a single small cube.
        candidates.ShouldBe([new LayerCandidate(30.cm(), 200), new LayerCandidate(10.cm(), 1000)]);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 30)]
    public void FindBest_FavourTheHeightOfTheMoreNumerousItems(
        int largeQuantity,
        int expectedHeight
    )
    {
        var small = new Item(new Dimensions(10.cm(), 10.cm(), 10.cm()));
        var large = new Item(new Dimensions(30.cm(), 30.cm(), 30.cm()));
        var positions = new List<PackablePosition<Item>>
        {
            new(small, 1),
            new(large, largeQuantity),
        };

        var best = LayerCandidate.FindBest(positions, RoomyContainer);

        best.Height.ShouldBe(expectedHeight.cm());
    }

    [Fact]
    public void FindBest_FallBackToAZeroHeightWhenNoItemFits()
    {
        var item = new Item(new Dimensions(200.cm(), 200.cm(), 200.cm()));
        var positions = new List<PackablePosition<Item>> { new(item, 1) };

        var best = LayerCandidate.FindBest(positions, RoomyContainer);

        best.ShouldBe(new LayerCandidate(Length.Zero, long.MaxValue));
    }

    [Fact]
    public void FindBest_FallBackToAZeroHeightWhenNoItemsAreLeft()
    {
        var best = LayerCandidate.FindBest(new List<PackablePosition<Item>>(), RoomyContainer);

        best.ShouldBe(new LayerCandidate(Length.Zero, long.MaxValue));
    }
}
