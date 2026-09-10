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
}
