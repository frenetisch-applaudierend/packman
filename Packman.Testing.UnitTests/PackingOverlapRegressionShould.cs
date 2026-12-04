using Shouldly;

namespace Packman.Testing.UnitTests;

/// <summary>
/// Regression coverage for layer-in-layer nesting, which used to produce physically
/// overlapping packed items whenever an oversized item was packed into a gap that wasn't the
/// sole remaining footprint of its layer. Runs many randomized trials, mirroring the fuzz test
/// originally used to diagnose the bug, and fails on the first overlap found.
/// </summary>
public class PackingOverlapRegressionShould
{
    [Theory]
    [InlineData(PackingGoal.Speed)]
    [InlineData(PackingGoal.Balanced)]
    [InlineData(PackingGoal.Quality)]
    [InlineData(PackingGoal.Compatibility)]
    public void NeverProduceOverlappingPackedItems(PackingGoal goal)
    {
        var random = new Random(20260908);
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        for (var trial = 0; trial < 80; trial++)
        {
            var positions = GenerateRandomPositions(random);

            var result = Packer.PackOptimal(
                positions,
                container,
                options: new PackingOptions { Goal = goal },
                cancellationToken: TestContext.Current.CancellationToken
            );

            AssertNoOverlaps(result.PackedItems, trial);
        }
    }

    [Theory]
    [InlineData(PackingGoal.Speed)]
    [InlineData(PackingGoal.Balanced)]
    [InlineData(PackingGoal.Quality)]
    [InlineData(PackingGoal.Compatibility)]
    public void NeverProduceOverlappingPackedItemsWhenNestingALayer(PackingGoal goal)
    {
        var random = new Random(20261201);
        var container = new Container(new Dimensions(100.cm(), 100.cm(), 100.cm()));

        for (var trial = 0; trial < 80; trial++)
        {
            var positions = GenerateNestingPositions(random);

            var result = Packer.PackOptimal(
                positions,
                container,
                options: new PackingOptions { Goal = goal },
                cancellationToken: TestContext.Current.CancellationToken
            );

            AssertNoOverlaps(result.PackedItems, trial);
        }
    }

    // Fully random items rarely reach the nested-layer path: any leftover that would fit the
    // nested region usually fits the main layer too, and the greedy picker puts it there first.
    // This randomizes the shape of PackingAlgorithmShould's hand-built nesting case instead, in
    // a 100 cm cube, for the iteration whose first layer is as tall as the strip:
    //
    // - A short strip across the full width at the front starts the layer. It is more than
    //   half the depth deep, so the space behind it is too shallow for a half-width item turned
    //   sideways.
    // - Behind it, the shorter of two oversized items, each half the width and filling the rest
    //   of the depth, grows the layer, and the taller one grows it again beside it. Neither is
    //   taller than the depth behind the strip, so standing either on another side is never a
    //   closer fit to the layer height.
    // - The leftovers are taller than the shorter oversized item in every orientation and wider
    //   than half the container, so they fit neither the main layer nor the gap beside the
    //   shorter oversized item. They fit the nested layer above the strip, whose height the
    //   taller oversized item sets. Some are deeper than the strip, so they would fit there only
    //   by reaching back into the oversized items.
    private static List<PackablePosition<Item>> GenerateNestingPositions(Random random)
    {
        var stripHeight = random.Next(5, 11);
        var stripDepth = random.Next(55, 75);
        var depthBehindStrip = 100 - stripDepth;
        var shorterHeight = stripHeight + random.Next(1, 6);
        var tallerHeight = random.Next(shorterHeight + stripHeight + 1, depthBehindStrip + 1);

        var positions = new List<PackablePosition<Item>>
        {
            new(new Item(new Dimensions(100.cm(), stripHeight.cm(), stripDepth.cm())), 1),
            new(new Item(new Dimensions(50.cm(), shorterHeight.cm(), depthBehindStrip.cm())), 1),
            new(new Item(new Dimensions(50.cm(), tallerHeight.cm(), depthBehindStrip.cm())), 1),
        };

        var leftoverTypeCount = random.Next(1, 3);

        for (var i = 0; i < leftoverTypeCount; i++)
        {
            var height = random.Next(shorterHeight + 1, tallerHeight - stripHeight + 1);

            var dimensions = new Dimensions(
                Width: random.Next(51, 101).cm(),
                Height: height.cm(),
                Depth: random.Next(height, stripDepth + 21).cm()
            );

            positions.Add(new PackablePosition<Item>(new Item(dimensions), random.Next(1, 4)));
        }

        return positions;
    }

    private static List<PackablePosition<Item>> GenerateRandomPositions(Random random)
    {
        var itemTypeCount = random.Next(1, 4);
        var positions = new List<PackablePosition<Item>>();

        for (var i = 0; i < itemTypeCount; i++)
        {
            // Deliberately wide range of heights (relative to the container) to encourage
            // items that don't fit the current layer height and force layer-in-layer nesting.
            var dimensions = new Dimensions(
                Width: random.Next(5, 40).cm(),
                Height: random.Next(5, 40).cm(),
                Depth: random.Next(5, 40).cm()
            );

            positions.Add(new PackablePosition<Item>(new Item(dimensions), random.Next(1, 6)));
        }

        return positions;
    }

    private static void AssertNoOverlaps(IReadOnlyList<PackedItem<Item>> packedItems, int trial)
    {
        for (var i = 0; i < packedItems.Count; i++)
        {
            for (var j = i + 1; j < packedItems.Count; j++)
            {
                if (Overlaps(packedItems[i], packedItems[j]))
                {
                    throw new ShouldAssertException(
                        $"Trial {trial}: items\n  {packedItems[i]}\nand\n  {packedItems[j]} overlap."
                    );
                }
            }
        }
    }

    // Unlike Packman.Testing.ReferenceTests' ShouldNotBeOverlapping, this compares packed items
    // by their position in the result list rather than by item identity, so it also catches
    // overlaps between two packed instances of the same multi-quantity item.
    private static bool Overlaps(PackedItem<Item> first, PackedItem<Item> second)
    {
        return first.Location.X < second.Location.X + second.Orientation.Width
            && first.Location.X + first.Orientation.Width > second.Location.X
            && first.Location.Y < second.Location.Y + second.Orientation.Height
            && first.Location.Y + first.Orientation.Height > second.Location.Y
            && first.Location.Z < second.Location.Z + second.Orientation.Depth
            && first.Location.Z + first.Orientation.Depth > second.Location.Z;
    }
}
