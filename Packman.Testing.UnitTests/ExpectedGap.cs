using Shouldly;

namespace Packman.Testing.UnitTests;

internal class ExpectedGap(
    Dimensions dimensions,
    Length maxDepth,
    Length maxHeight,
    bool allowsLayerGrowth = false
) : LayerGaps.Gap(dimensions, maxDepth, maxHeight, allowsLayerGrowth);

internal static class ExpectedGapExtensions
{
    public static void ShouldMatch(this LayerGaps.Gap? gap, ExpectedGap expected)
    {
        gap.ShouldNotBeNull();

        gap.Dimensions.ShouldBe(expected.Dimensions);
        gap.MaxDepth.ShouldBe(expected.MaxDepth);
        gap.MaxHeight.ShouldBe(expected.MaxHeight);
    }
}
