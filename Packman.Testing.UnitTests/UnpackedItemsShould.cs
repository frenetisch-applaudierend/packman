using Packman.Algorithm;
using Shouldly;

namespace Packman.Testing.UnitTests;

public class UnpackedItemsShould
{
    [Fact]
    public void Count_SumTheRemainingQuantitiesOfAllPositions()
    {
        var unpackedItems = new UnpackedItems<Item>([
            new PackablePosition<Item>(Cube(10.cm()), 2),
            new PackablePosition<Item>(Cube(20.cm()), 0),
            new PackablePosition<Item>(Cube(30.cm()), 3),
        ]);

        unpackedItems.Count.ShouldBe(5);
    }

    [Fact]
    public void TryPickBestItemFittingGap_TakeOneItemFromThePickedPosition()
    {
        var item = Cube(10.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 2)]);

        unpackedItems.TryPickBestItemFittingGap(RoomyGap(), out var picked).ShouldBeTrue();

        picked.Item.ShouldBe(item);
        unpackedItems.Count.ShouldBe(1);
        unpackedItems.CollectPackablePositions().ShouldBe([new PackablePosition<Item>(item, 1)]);
    }

    [Fact]
    public void TryPickBestItemFittingGap_ReturnFalseOnceEveryPositionIsExhausted()
    {
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(Cube(10.cm()), 1)]);

        unpackedItems.TryPickBestItemFittingGap(RoomyGap(), out _).ShouldBeTrue();

        unpackedItems.TryPickBestItemFittingGap(RoomyGap(), out _).ShouldBeFalse();
        unpackedItems.Count.ShouldBe(0);
        unpackedItems.CollectPackablePositions().ShouldBeEmpty();
    }

    [Theory]
    [InlineData(50, 100, 100)] // too wide for the gap
    [InlineData(100, 50, 100)] // too deep for the space behind the gap
    [InlineData(100, 100, 50)] // too tall for the space left in the container
    public void TryPickBestItemFittingGap_SkipItemsExceedingTheGapInEveryRotation(
        int gapWidth,
        int gapMaxDepth,
        int gapMaxHeight
    )
    {
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(Cube(60.cm()), 1)]);
        var gap = Gap(
            width: gapWidth.cm(),
            height: 10.cm(),
            depth: gapMaxDepth.cm(),
            maxHeight: gapMaxHeight.cm()
        );

        unpackedItems.TryPickBestItemFittingGap(gap, out _).ShouldBeFalse();
        unpackedItems.Count.ShouldBe(1);
    }

    [Fact]
    public void TryPickBestItemFittingGap_OfferItemsTallerThanTheGapUpToTheMaxHeight()
    {
        // Whether such an item may grow the layer is the layer's decision, not this one's.
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(Cube(20.cm()), 1)]);
        var gap = Gap(width: 100.cm(), height: 10.cm(), depth: 100.cm(), maxHeight: 50.cm());

        unpackedItems.TryPickBestItemFittingGap(gap, out var picked).ShouldBeTrue();

        picked.Orientation.Height.ShouldBe(20.cm());
    }

    [Fact]
    public void PutBackItem_ReturnAPickedItemToThePool()
    {
        var item = Cube(10.cm());
        var unpackedItems = new UnpackedItems<Item>([new PackablePosition<Item>(item, 1)]);
        unpackedItems.TryPickBestItemFittingGap(RoomyGap(), out var picked).ShouldBeTrue();

        unpackedItems.PutBackItem(picked.Item);

        unpackedItems.Count.ShouldBe(1);
        unpackedItems.CollectPackablePositions().ShouldBe([new PackablePosition<Item>(item, 1)]);
    }

    [Fact]
    public void PutBackItem_ReturnTheItemToItsOwnPosition()
    {
        var first = Cube(10.cm());
        var second = Cube(20.cm());
        var unpackedItems = new UnpackedItems<Item>([
            new PackablePosition<Item>(first, 1),
            new PackablePosition<Item>(second, 1),
        ]);

        unpackedItems.PutBackItem(second);

        unpackedItems
            .CollectPackablePositions()
            .ShouldBe([
                new PackablePosition<Item>(first, 1),
                new PackablePosition<Item>(second, 2),
            ]);
    }

    // The tests below cover DistanceFromGapComparer's precedence rules, as described in
    // Documentation/Algorithm.md: within the gap's height first, then closest height, then
    // closest width, then closest depth. Tests of a rule list the losing item first, so the
    // winner cannot be explained by enumeration order, which only decides a complete tie.

    [Fact]
    public void TryPickBestItemFittingGap_PreferAnItemWithinTheGapHeightOverACloserTallerOne()
    {
        var shorter = Cube(4.cm()); // 6 cm below the gap height
        var taller = Cube(11.cm()); // only 1 cm above it

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 100.cm()), taller, shorter);

        picked.Item.ShouldBe(shorter);
    }

    [Fact]
    public void TryPickBestItemFittingGap_PreferTheHeightClosestToTheGapHeight()
    {
        var farther = Cube(6.cm());
        var closer = Cube(9.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 100.cm()), farther, closer);

        picked.Item.ShouldBe(closer);
    }

    [Fact]
    public void TryPickBestItemFittingGap_PreferTheHeightClosestToTheGapHeightAmongTallerItems()
    {
        var farther = Cube(15.cm());
        var closer = Cube(12.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 100.cm()), farther, closer);

        picked.Item.ShouldBe(closer);
    }

    [Fact]
    public void TryPickBestItemFittingGap_RankHeightAboveWidth()
    {
        var exactWidth = Box(100.cm(), 8.cm(), 100.cm());
        var closerHeight = Box(20.cm(), 9.cm(), 20.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 100.cm()), exactWidth, closerHeight);

        picked.Item.ShouldBe(closerHeight);
        picked.Orientation.ShouldBe(new Dimensions(20.cm(), 9.cm(), 20.cm()));
    }

    [Fact]
    public void TryPickBestItemFittingGap_BreakHeightTiesByTheWidthClosestToTheGapWidth()
    {
        var narrower = Box(30.cm(), 10.cm(), 30.cm());
        var wider = Box(70.cm(), 10.cm(), 30.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 100.cm()), narrower, wider);

        picked.Item.ShouldBe(wider);
        // Standing on its 30 cm side would put its depth, not its width, along the gap.
        picked.Orientation.ShouldBe(new Dimensions(70.cm(), 10.cm(), 30.cm()));
    }

    [Fact]
    public void TryPickBestItemFittingGap_RankWidthAboveDepth()
    {
        // The gap is 50 cm deep, so neither item can turn its long side into the gap.
        var exactDepth = Box(90.cm(), 10.cm(), 50.cm());
        var exactWidth = Box(100.cm(), 10.cm(), 20.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 50.cm()), exactDepth, exactWidth);

        picked.Item.ShouldBe(exactWidth);
    }

    [Fact]
    public void TryPickBestItemFittingGap_BreakWidthTiesByTheDepthClosestToTheGapDepth()
    {
        var shallower = Box(100.cm(), 10.cm(), 20.cm());
        var deeper = Box(100.cm(), 10.cm(), 40.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 50.cm()), shallower, deeper);

        picked.Item.ShouldBe(deeper);
    }

    [Fact]
    public void TryPickBestItemFittingGap_KeepTheFirstListedItemOnACompleteTie()
    {
        var first = Cube(10.cm());
        var second = Cube(10.cm());

        var picked = PickFrom(Gap(100.cm(), 10.cm(), 100.cm()), first, second);

        picked.Item.ShouldBeSameAs(first);
    }

    [Fact]
    public void TryPickBestItemFittingGap_ChooseTheBestOrientationOfASingleItem()
    {
        var item = Box(10.cm(), 20.cm(), 30.cm());

        var picked = PickFrom(Gap(100.cm(), 20.cm(), 100.cm()), item);

        // Of the two orientations 20 cm tall, the one with a 30 cm width is closer to the gap.
        picked.Orientation.ShouldBe(new Dimensions(30.cm(), 20.cm(), 10.cm()));
    }

    private static RotatedItem<Item> PickFrom(LayerGaps.Gap gap, params Item[] items)
    {
        var unpackedItems = new UnpackedItems<Item>(
            items.Select(item => new PackablePosition<Item>(item, 1))
        );

        unpackedItems.TryPickBestItemFittingGap(gap, out var picked).ShouldBeTrue();

        return picked;
    }

    private static LayerGaps.Gap RoomyGap()
    {
        return Gap(100.cm(), 100.cm(), 100.cm());
    }

    /// <summary>
    /// The gap of an untouched layer <paramref name="width"/> wide, <paramref name="height"/>
    /// tall and <paramref name="depth"/> deep. Its maximum depth equals its depth.
    /// </summary>
    private static LayerGaps.Gap Gap(
        Length width,
        Length height,
        Length depth,
        Length? maxHeight = null
    )
    {
        return new LayerGaps(WallGapAlignment.PreferNeighbour).FindBestGap(
            new Dimensions(width, height, depth),
            maxHeight ?? 100.cm()
        )!;
    }

    private static Item Cube(Length size)
    {
        return Box(size, size, size);
    }

    private static Item Box(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(width, height, depth));
    }
}
