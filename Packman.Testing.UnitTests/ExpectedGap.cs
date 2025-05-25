using Shouldly;

namespace Packman.Testing.UnitTests;

internal class ExpectedGap(Dimensions dimensions, Length maxDepth, Length maxHeight)
    : Layer<Item>.Gap(dimensions, maxDepth, maxHeight);

internal static class ExpectedGapExtensions
{
    public static void ShouldMatch(this Layer<Item>.Gap? gap, ExpectedGap expected)
    {
        gap.ShouldNotBeNull();

        gap.Dimensions.ShouldBe(expected.Dimensions);
        gap.MaxDepth.ShouldBe(expected.MaxDepth);
        gap.MaxHeight.ShouldBe(expected.MaxHeight);
    }
}
