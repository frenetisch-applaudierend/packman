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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
    public void AllowLayerGrowthForTheSoleGapSpanningTheWholeLayer()
    {
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
        var gaps = new LayerGaps();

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
