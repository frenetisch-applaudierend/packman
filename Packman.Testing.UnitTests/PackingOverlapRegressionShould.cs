using Shouldly;

namespace Packman.Testing.UnitTests;

/// <summary>
/// Regression coverage for packman-2s2: layer-in-layer nesting used to produce physically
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
