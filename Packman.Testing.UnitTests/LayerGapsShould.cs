using Packman.Algorithm;
using Shouldly;

namespace Packman.Testing.UnitTests;

public class LayerGapsShould
{
    private static readonly Dimensions LayerDimensions = new(
        Width: 100.cm(),
        Height: 10.cm(),
        Depth: 200.cm()
    );

    private static readonly Length MaxHeight = 50.cm();

    [Fact]
    public void FindFullLayerGapIfEmpty()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        // Situation
        //
        // ┌───────────────────────┐
        // │                       │
        // │                       │
        // │           1           │
        // │                       │
        // │                       │
        // └───────────────────────┘
        //
        // Expected: Gap 1

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: LayerDimensions,
                maxDepth: LayerDimensions.Depth,
                maxHeight: MaxHeight
            )
        );
    }

    [Fact]
    public void FindClosestGapToTheLeft()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 10.cm(), depth: 30.cm());

        // Situation
        //
        // ┌───────────────┐
        // │   1   ┊   2   │
        // │       ┊       │
        // │       ┊       │
        // ├───────┐       │
        // │///////│       │
        // │///////│       │
        // └───────┴───────┘
        //
        // Expected: Gap 2

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(Width: 90.cm(), Height: 10.cm(), Depth: 30.cm()),
                maxDepth: LayerDimensions.Depth,
                maxHeight: MaxHeight
            )
        );
    }

    [Fact]
    public void FindClosestGapToTheRight()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 90.cm(), depth: 20.cm());
        PlaceItem(gaps, width: 10.cm(), depth: 60.cm());

        // Situation
        //
        // ┌───────────────┐
        // │   1   ┊   2   │
        // │       ┌───────┤
        // │       │///////│
        // ├───────┤///////│
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(Width: 90.cm(), Height: 10.cm(), Depth: 40.cm()),
                maxDepth: 180.cm(),
                maxHeight: MaxHeight
            )
        );
    }

    [Fact]
    public void FindClosestGapInTheCenter()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 40.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┌───────┤
        // ├───────┐       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: 50.cm(),
                    Height: 10.cm(),
                    Depth: 20.cm() // Difference to Gap 1
                ),
                maxDepth: 160.cm(),
                maxHeight: MaxHeight
            )
        );
    }

    [Fact]
    public void FindBestGapOfDisconnectedAlternatives()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        // First Row
        PlaceItem(gaps, width: 20.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 40.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Second Row
        PlaceItem(gaps, width: 50.cm(), depth: 160.cm());

        // Situation
        //
        // ┌───────┬───────┬───────┐
        // │   1   │///////│   2   │
        // │       │///////├───────┤
        // ├───────┤///////│///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 1

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(
                    Width: 20.cm(),
                    Height: 10.cm(),
                    Depth: 140.cm() // Difference to far end
                ),
                maxDepth: 140.cm(),
                maxHeight: MaxHeight
            )
        );
    }

    [Fact]
    public void FindMergedGapOverSameDepthItems()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 50.cm(), depth: 100.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 100.cm());

        // Situation
        //
        // ┌───────────────┐
        // │       1       │
        // │               │
        // ├───────┬───────┤
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(Width: 100.cm(), Height: 10.cm(), Depth: 100.cm()),
                maxDepth: 100.cm(),
                maxHeight: MaxHeight
            )
        );
    }

    [Fact]
    public void FindNoGapWhenLayerIsFull()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: LayerDimensions.Width, depth: LayerDimensions.Depth);

        // Situation
        //
        // ┌───────────────────────┐
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // │///////////////////////│
        // └───────────────────────┘
        //
        // Expected: No gap

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight);

        gap.ShouldBeNull();
    }

    [Fact]
    public void SkipIgnoredGap()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 40.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┌───────┤
        // ├───────┐       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gaps.IgnoreGap(gap);

        gaps.FindBestGap(LayerDimensions, MaxHeight)
            .ShouldMatch(
                new ExpectedGap(
                    dimensions: new Dimensions(Width: 70.cm(), Height: 10.cm(), Depth: 20.cm()),
                    maxDepth: 140.cm(),
                    maxHeight: MaxHeight
                )
            );
    }

    [Fact]
    public void MergeGapsIfCenterGapWasIgnored()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 30.cm(), depth: 100.cm());
        PlaceItem(gaps, width: 40.cm(), depth: 50.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 100.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┊       │
        // ├───────┐       ┌───────┤
        // │///////│       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        gaps.IgnoreGap(gap);

        gaps.FindBestGap(LayerDimensions, MaxHeight)
            .ShouldMatch(
                new ExpectedGap(
                    dimensions: new Dimensions(Width: 100.cm(), Height: 10.cm(), Depth: 100.cm()),
                    maxDepth: 100.cm(),
                    maxHeight: MaxHeight
                )
            );
    }

    [Fact]
    public void ReportNoMoreGapsAfterIgnoringLastGap()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 90.cm(), depth: 20.cm());
        PlaceItem(gaps, width: 10.cm(), depth: 200.cm());

        // Situation
        //
        // ┌───────┬───────┐
        // │   1   │///////│
        // │       │///////│
        // │       │///////│
        // ├───────┤///////│
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        gaps.IgnoreGap(gap);

        gaps.FindBestGap(LayerDimensions, MaxHeight).ShouldBeNull();
    }

    [Fact]
    public void ReportNoMoreGapsAfterIgnoringLastMergedGap()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 50.cm(), depth: 100.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 100.cm());

        // Situation
        //
        // ┌───────────────┐
        // │       1       │
        // │               │
        // │               │
        // ├───────┬───────┤
        // │///////│///////│
        // │///////│///////│
        // └───────┴───────┘
        //
        // Expected: Gap 1

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        gaps.IgnoreGap(gap);

        gaps.FindBestGap(LayerDimensions, MaxHeight).ShouldBeNull();
    }

    [Fact]
    public void ReturnCorrectGapOffsetWhenPlacingItem()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 40.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┌───────┤
        // ├───────┐       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Expected: Gap 2

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 20.cm(), Height: 10.cm(), Depth: 10.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: 20.cm(), Z: 40.cm()));
    }

    [Fact]
    public void PlaceItemAgainstTheRightNeighbourWhenOnlyThatSideMergesColumns()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 100.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // ├───────┐       ┊       │
        // │///////│       ┌───────┤
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Gap 2 spans 20..70 at depth 60. A 20cm x 20cm item fills it to depth 80, which is
        // exactly where gap 3's column starts, so placing it on the right merges the two into a
        // single 20..100 column instead of leaving a 20cm sliver stranded between them.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 20.cm(), Height: 10.cm(), Depth: 20.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: 50.cm(), Z: 60.cm()));

        // What is left of gap 2 is the 20..50 strip beside gap 1, not a strip stranded in the
        // middle of the layer edge.
        var leftover = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        leftover.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(Width: 30.cm(), Height: 10.cm(), Depth: 20.cm()),
                maxDepth: 140.cm(),
                maxHeight: MaxHeight
            )
        );
        gaps.PlaceItemInGap(leftover, leftover.Dimensions)
            .ShouldBe(new LayerGaps.GapOffset(X: 20.cm(), Z: 60.cm()));
    }

    [Fact]
    public void PlaceItemAtTheLeftEdgeWhenTheLeftNeighbourAlsoMergesColumns()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 80.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┊       │
        // ├───────┐       ┌───────┤
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Both neighbours of gap 2 sit at depth 80, so a 20cm x 20cm item merges into a
        // neighbour either way. The item stays at the gap's left edge.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 20.cm(), Height: 10.cm(), Depth: 20.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: 20.cm(), Z: 60.cm()));
    }

    [Fact]
    public void PlaceItemAgainstTheRightNeighbourWhenTheGapIsAtTheLayerEdgeUnderEitherRule()
    {
        foreach (var wallGapAlignment in Enum.GetValues<WallGapAlignment>())
        {
            PlaceItemAgainstTheRightNeighbourWhenTheGapIsAtTheLayerEdge(wallGapAlignment);
        }
    }

    private static void PlaceItemAgainstTheRightNeighbourWhenTheGapIsAtTheLayerEdge(
        WallGapAlignment wallGapAlignment
    )
    {
        var gaps = new LayerGaps(wallGapAlignment);

        PlaceItem(gaps, width: 20.cm(), depth: 10.cm());
        PlaceItem(gaps, width: 80.cm(), depth: 50.cm());

        // Situation
        //
        // ┌───────┬───────────────┐
        // │   1   │       2       │
        // │       │               │
        // │       ├───────────────┤
        // ├───────┤///////////////│
        // │///////│///////////////│
        // └───────┴───────────────┘
        //
        // Gap 1 spans 0..20 from depth 10 and sits at the layer's left wall, so it has no
        // neighbour on the left. A 10cm x 40cm item fills it to depth 50, which is where gap 2's
        // column starts, so placing it on the right merges the two into a single 10..100 column.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 10.cm(), Height: 10.cm(), Depth: 40.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: 10.cm(), Z: 10.cm()));

        // What is left of gap 1 is the 0..10 strip against the wall.
        var leftover = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        leftover.ShouldMatch(
            new ExpectedGap(
                dimensions: new Dimensions(Width: 10.cm(), Height: 10.cm(), Depth: 40.cm()),
                maxDepth: 190.cm(),
                maxHeight: MaxHeight
            )
        );
        gaps.PlaceItemInGap(leftover, leftover.Dimensions)
            .ShouldBe(new LayerGaps.GapOffset(X: Length.Zero, Z: 10.cm()));
    }

    [Fact]
    public void PlaceItemAgainstTheRightNeighbourAtTheLayerEdgeEvenWithoutMergingWhenPreferringTheNeighbour()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 10.cm());
        PlaceItem(gaps, width: 80.cm(), depth: 50.cm());

        // Situation
        //
        // ┌───────┬───────────────┐
        // │   1   │       2       │
        // │       │               │
        // │       ├───────────────┤
        // ├───────┤///////////////│
        // │///////│///////////////│
        // └───────┴───────────────┘
        //
        // A 10cm x 20cm item fills gap 1 only to depth 30, short of gap 2's column at 50, so it
        // merges with nothing. Gap 1 sits at the layer's left wall, so preferring the neighbour
        // still pushes the item against gap 2's column.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 10.cm(), Height: 10.cm(), Depth: 20.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: 10.cm(), Z: 10.cm()));

        // What is left of gap 1 is the 0..10 strip against the wall.
        var leftover = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gaps.PlaceItemInGap(leftover, leftover.Dimensions)
            .ShouldBe(new LayerGaps.GapOffset(X: Length.Zero, Z: 10.cm()));
    }

    [Fact]
    public void PlaceItemAtTheLayerEdgeWhenItMergesWithNothingWhenPreferringTheWall()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferWall);

        PlaceItem(gaps, width: 20.cm(), depth: 10.cm());
        PlaceItem(gaps, width: 80.cm(), depth: 50.cm());

        // Situation
        //
        // ┌───────┬───────────────┐
        // │   1   │       2       │
        // │       │               │
        // │       ├───────────────┤
        // ├───────┤///////////////│
        // │///////│///////////////│
        // └───────┴───────────────┘
        //
        // The same 10cm x 20cm item merges with nothing, so preferring the wall leaves it against
        // the layer's left wall.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 10.cm(), Height: 10.cm(), Depth: 20.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: Length.Zero, Z: 10.cm()));

        // What is left of gap 1 is the 10..20 strip beside gap 2's column.
        var leftover = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gaps.PlaceItemInGap(leftover, leftover.Dimensions)
            .ShouldBe(new LayerGaps.GapOffset(X: 10.cm(), Z: 10.cm()));
    }

    [Fact]
    public void PlaceItemAtTheLeftEdgeWhenTheGapHasNoRightNeighbour()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 100.cm());

        // Situation
        //
        // ┌───────────────┐
        // │   1   ┊   2   │
        // │       ┊       │
        // ├───────┐       │
        // │///////│       │
        // │///////│       │
        // └───────┴───────┘
        //
        // Gap 2 has no neighbour on the right to merge with, so the item stays at its left edge
        // even though it would reach gap 1's depth.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(Width: 20.cm(), Height: 10.cm(), Depth: 100.cm());

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: 20.cm(), Z: Length.Zero));
    }

    [Fact]
    public void AllowLayerGrowthForTheSoleGapSpanningTheWholeLayer()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        // Situation
        //
        // ┌───────────────────────┐
        // │                       │
        // │                       │
        // │           1           │
        // │                       │
        // │                       │
        // └───────────────────────┘
        //
        // Gap 1 has no neighbours, so it's safe to grow the layer for an oversized item here.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gap.AllowsLayerGrowth.ShouldBeTrue();
    }

    [Fact]
    public void DisallowLayerGrowthForAGapWithNeighbours()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 40.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┌───────┤
        // ├───────┐       │///////│
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Gap 2 has neighbours on both sides, so growing the layer here would overlap with
        // items already placed in gaps 1 and 3.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gap.AllowsLayerGrowth.ShouldBeFalse();
    }

    [Fact]
    public void DisallowLayerGrowthForAGapWithOnlyOneNeighbour()
    {
        var gaps = new LayerGaps(WallGapAlignment.PreferNeighbour);

        PlaceItem(gaps, width: 20.cm(), depth: 60.cm());

        // Situation
        //
        // ┌───────────────┐
        // │   1   ┊   2   │
        // │       ┊       │
        // │       ┊       │
        // ├───────┐       │
        // │///////│       │
        // │///////│       │
        // └───────┴───────┘
        //
        // Gap 2 has a neighbour (gap 1), so growing the layer here would overlap with the
        // item already placed there.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gap.AllowsLayerGrowth.ShouldBeFalse();
    }

    [Theory]
    [InlineData(20, 20, 50)] // Merges with both neighbours: goes right, away from the nearer wall.
    [InlineData(20, 10, 20)] // Merges with neither: stays left, at the nearer wall.
    [InlineData(30, 20, 30)] // As the first, with the right wall nearer: stays left.
    [InlineData(30, 10, 60)] // As the second, with the right wall nearer: goes right.
    public void PlaceItemByTheFreeSpaceToEitherWallBetweenEquallyDeepColumnsForCompatibility(
        int leftColumnWidthCm,
        int itemDepthCm,
        int expectedXCm
    )
    {
        var gaps = new LayerGaps(WallGapAlignment.Compatibility);

        PlaceItem(gaps, width: leftColumnWidthCm.cm(), depth: 80.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 60.cm());
        PlaceItem(gaps, width: (50 - leftColumnWidthCm).cm(), depth: 80.cm());

        // Situation, with a left column 20cm wide
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // │       ┊       ┊       │
        // ├───────┐       ┌───────┤
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Both neighbours of gap 2 sit at depth 80. The reference implementation puts a 20cm
        // wide item on the right when the wall on the left is the nearer one, unless the item
        // merges with both neighbours, which flips the side.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        var itemDimensions = new Dimensions(
            Width: 20.cm(),
            Height: 10.cm(),
            Depth: itemDepthCm.cm()
        );

        var placedOffset = gaps.PlaceItemInGap(gap, itemDimensions);

        placedOffset.ShouldBe(new LayerGaps.GapOffset(X: expectedXCm.cm(), Z: 60.cm()));
    }

    [Theory]
    [InlineData(nameof(WallGapAlignment.PreferNeighbour), 80)]
    [InlineData(nameof(WallGapAlignment.PreferWall), 80)]
    [InlineData(nameof(WallGapAlignment.Compatibility), 50)]
    public void MergeAFullWidthColumnWithTheRightNeighbourUnlessForCompatibility(
        string wallGapAlignment,
        int expectedGapWidthCm
    )
    {
        var gaps = new LayerGaps(Enum.Parse<WallGapAlignment>(wallGapAlignment));

        PlaceItem(gaps, width: 20.cm(), depth: 100.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Situation
        //
        // ┌───────────────────────┐
        // │   1   ┊   2   ┊   3   │
        // ├───────┐       ┊       │
        // │///////│       ┌───────┤
        // │///////├───────┤///////│
        // │///////│///////│///////│
        // └───────┴───────┴───────┘
        //
        // Filling gap 2 across its full width to depth 80 brings it level with gap 3. The
        // reference implementation merges such a column with its left neighbour only, so the
        // two stay apart and the next gap is gap 2 alone.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;
        gaps.PlaceItemInGap(gap, new Dimensions(Width: 50.cm(), Height: 10.cm(), Depth: 20.cm()));

        var next = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        next.Dimensions.Width.ShouldBe(expectedGapWidthCm.cm());
    }

    [Theory]
    [InlineData(nameof(WallGapAlignment.PreferNeighbour), 20)]
    [InlineData(nameof(WallGapAlignment.PreferWall), 20)]
    [InlineData(nameof(WallGapAlignment.Compatibility), 40)]
    public void ScoreDepthAgainstTheLeftNeighbourForCompatibility(
        string wallGapAlignment,
        int expectedTieBreakDepthCm
    )
    {
        var gaps = new LayerGaps(Enum.Parse<WallGapAlignment>(wallGapAlignment));

        PlaceItem(gaps, width: 20.cm(), depth: 100.cm());
        PlaceItem(gaps, width: 50.cm(), depth: 60.cm());
        PlaceItem(gaps, width: 30.cm(), depth: 80.cm());

        // Gap 2 is 20cm deep up to its shallower neighbour (gap 3) and 40cm up to its left one.

        var gap = gaps.FindBestGap(LayerDimensions, MaxHeight)!;

        gap.Dimensions.Depth.ShouldBe(20.cm());
        gap.TieBreakDepth.ShouldBe(expectedTieBreakDepthCm.cm());
    }

    private static void PlaceItem(LayerGaps gaps, Length width, Length depth)
    {
        var gap =
            gaps.FindBestGap(LayerDimensions, MaxHeight)
            ?? throw new InvalidOperationException("No gap found in the layer.");

        var itemDimensions = new Dimensions(
            Width: width,
            Height: LayerDimensions.Height,
            Depth: depth
        );
        gaps.PlaceItemInGap(gap, itemDimensions);
    }
}
