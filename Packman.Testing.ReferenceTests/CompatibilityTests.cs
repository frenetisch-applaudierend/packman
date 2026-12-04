using Shouldly;

namespace Packman.Testing.ReferenceTests;

/// <summary>
/// <see cref="PackingGoal.Compatibility"/> must pack as many items, and as much volume, as the
/// reference C# implementation. <see cref="KnownSolutionTests"/> holds it to the corpus, whose
/// expectations are that implementation's own results; these tests compare the two directly on
/// inputs the corpus does not cover: few distinct sizes, many repeats and small containers, so
/// that ties in item choice, gap merges and nested layers come up often.
/// </summary>
[Trait("Goal", "Compatibility")]
public class CompatibilityTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(20261204)]
    public void PackAsMuchAsTheReferenceImplementation(int seed)
    {
        var random = new Random(seed);

        for (var trial = 0; trial < 250; trial++)
        {
            var (positions, container) = RandomInput(random);

            var result = Packer.PackOptimal(
                positions,
                container,
                options: new PackingOptions { Goal = PackingGoal.Compatibility },
                cancellationToken: TestContext.Current.CancellationToken
            );
            var reference = LegacyPacker.Pack(positions, container);

            var context = $"seed {seed}, trial {trial}";
            (result.PackedItemsCount(), result.PackedVolume()).ShouldBe(
                (reference.PackedItemsCount(), reference.PackedVolume()),
                context
            );
        }
    }

    private static (List<PackablePosition<TestItem>>, TestContainer) RandomInput(Random random)
    {
        var container = new TestContainer(
            Id: 1,
            Dimensions: new Dimensions(
                Length.FromMillimeters(random.Next(20, 120)),
                Length.FromMillimeters(random.Next(20, 120)),
                Length.FromMillimeters(random.Next(20, 120))
            )
        );

        var sizes = Enumerable
            .Range(0, random.Next(1, 4))
            .Select(_ => random.Next(5, 50))
            .ToArray();
        Length RandomSize() => Length.FromMillimeters(sizes[random.Next(sizes.Length)]);

        var positions = Enumerable
            .Range(1, random.Next(1, 5))
            .Select(id => new PackablePosition<TestItem>(
                new TestItem(id, new Dimensions(RandomSize(), RandomSize(), RandomSize())),
                random.Next(1, 30)
            ))
            .ToList();

        return (positions, container);
    }
}
