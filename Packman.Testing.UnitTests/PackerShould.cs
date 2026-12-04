using Shouldly;

namespace Packman.Testing.UnitTests;

public class PackerShould
{
    [Fact]
    public void FindFirstFittingContainer_ReturnNullWhenNoContainerCanFitPositions()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 100.cm(), height: 50.cm(), depth: 200.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 25.cm(), depth: 100.cm()),
            Container(width: 75.cm(), height: 30.cm(), depth: 150.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldBeNull();
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstContainerWhenMultipleCanFit()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
            Container(width: 100.cm(), height: 100.cm(), depth: 100.cm()),
            Container(width: 25.cm(), height: 25.cm(), depth: 25.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[0]);
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstContainerWhenMultipleHaveSameDimensions()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm(), cost: 100),
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm(), cost: 200),
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm(), cost: 50),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[0]);
        result.Container.Cost.ShouldBe(100);
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnNullForEmptyContainersList()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var containers = new List<Container>();

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldBeNull();
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstContainerForEmptyPositionsList()
    {
        var positions = new List<PackablePosition<Item>>();

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        // Nothing to pack fits any container, the same answer as for zero-quantity positions.
        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[0]);
        result.PackedItems.ShouldBeEmpty();
        result.IsCompletelyPacked.ShouldBeTrue();
    }

    [Fact]
    public void FindFirstFittingContainer_ReturnFirstSuitableContainerWhenSomeCannotFit()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 30.cm(), height: 20.cm(), depth: 40.cm()), 1),
        };

        var containers = new List<Container>
        {
            Container(width: 25.cm(), height: 15.cm(), depth: 35.cm()),
            Container(width: 20.cm(), height: 25.cm(), depth: 30.cm()),
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
            Container(width: 100.cm(), height: 100.cm(), depth: 100.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[2]);
    }

    [Fact]
    public void PackOptimal_ReturnBestResult()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 2),
        };

        var container = Container(width: 50.cm(), height: 50.cm(), depth: 50.cm());

        var result = Packer.PackOptimal(
            positions,
            container,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldNotBeNull();
        result.PackedItems.Count.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void FindFirstFittingContainer_ThrowWhenCancelled()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };
        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
        };

        Should.Throw<OperationCanceledException>(() =>
            Packer.FindFirstFittingContainer(
                positions,
                containers,
                cancellationToken: new CancellationToken(canceled: true)
            )
        );
    }

    [Fact]
    public void PackOptimal_HandleCancellationToken()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var container = Container(width: 50.cm(), height: 50.cm(), depth: 50.cm());
        var cancellationTokenSource = new CancellationTokenSource();

        // Don't cancel immediately for this simple case
        var result = Packer.PackOptimal(
            positions,
            container,
            cancellationToken: cancellationTokenSource.Token
        );

        result.ShouldNotBeNull();
        result.PackedItems.Count.ShouldBeGreaterThan(0);
    }

    [Theory]
    [InlineData(PackingGoal.Speed)]
    [InlineData(PackingGoal.Balanced)]
    [InlineData(PackingGoal.Quality)]
    [InlineData(PackingGoal.Compatibility)]
    public void PackOptimal_ReturnNothingPackedWhenNoItemFitsTheContainer(PackingGoal goal)
    {
        var item = Item(width: 100.cm(), height: 50.cm(), depth: 200.cm());
        var positions = new List<PackablePosition<Item>> { new(item, 2) };
        var container = Container(width: 50.cm(), height: 25.cm(), depth: 100.cm());

        var result = PackOptimal(positions, container, goal);

        result.Container.ShouldBe(container);
        result.ContainerOrientation.ShouldBe(container.Dimensions);
        result.PackedItems.ShouldBeEmpty();
        result.UnpackedPositions.ShouldBe([new PackablePosition<Item>(item, 2)]);
        result.IsCompletelyPacked.ShouldBeFalse();
    }

    [Fact]
    public void PackOptimal_ReturnACompletePackingForEmptyPositions()
    {
        var container = Container(width: 50.cm(), height: 50.cm(), depth: 50.cm());

        var result = PackOptimal([], container, PackingGoal.Balanced);

        result.PackedItems.ShouldBeEmpty();
        result.IsCompletelyPacked.ShouldBeTrue();
    }

    [Fact]
    public void PackAll_ReturnAllResults()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 1),
        };

        var container = Container(width: 50.cm(), height: 50.cm(), depth: 50.cm());

        var results = Packer.PackAll(
            positions,
            container,
            cancellationToken: TestContext.Current.CancellationToken
        );

        results.ShouldNotBeNull();
        results.Count.ShouldBeGreaterThan(0);
        // All results should be for the same container
        results.All(r => r.Container == container).ShouldBeTrue();
    }

    [Fact]
    public void PackAll_HandleEmptyPositions()
    {
        var positions = new List<PackablePosition<Item>>();
        var container = Container(width: 50.cm(), height: 50.cm(), depth: 50.cm());

        var results = Packer.PackAll(
            positions,
            container,
            cancellationToken: TestContext.Current.CancellationToken
        );

        var result = results.ShouldHaveSingleItem();
        result.PackedItems.ShouldBeEmpty();
        result.IsCompletelyPacked.ShouldBeTrue();
    }

    [Fact]
    public void PackAll_ReturnNothingPackedWhenNoItemFitsTheContainer()
    {
        var item = Item(width: 100.cm(), height: 50.cm(), depth: 200.cm());
        var positions = new List<PackablePosition<Item>> { new(item, 2) };
        var container = Container(width: 50.cm(), height: 25.cm(), depth: 100.cm());

        var results = Packer.PackAll(
            positions,
            container,
            cancellationToken: TestContext.Current.CancellationToken
        );

        var result = results.ShouldHaveSingleItem();
        result.PackedItems.ShouldBeEmpty();
        result.UnpackedPositions.ShouldBe([new PackablePosition<Item>(item, 2)]);
    }

    [Fact]
    public void PackOptimal_ReturnTheSameLayoutOnEveryRun()
    {
        var positions = TiedPositions();
        var container = TiedContainer();
        var first = PackOptimal(positions, container, PackingGoal.Speed);

        for (var run = 0; run < 20; run++)
        {
            PackOptimal(positions, container, PackingGoal.Speed).ShouldBe(first);
        }
    }

    [Theory]
    [InlineData(PackingGoal.Speed)]
    [InlineData(PackingGoal.Balanced)]
    [InlineData(PackingGoal.Quality)]
    [InlineData(PackingGoal.Compatibility)]
    public void FindFirstFittingContainer_ReturnTheSameLayoutOnEveryRun(PackingGoal goal)
    {
        var positions = FittingTiedPositions();
        var containers = new[] { TiedContainer() };
        var options = new PackingOptions { Goal = goal };
        var first = Packer.FindFirstFittingContainer(
            positions,
            containers,
            options,
            TestContext.Current.CancellationToken
        );

        first.ShouldNotBeNull();
        for (var run = 0; run < 20; run++)
        {
            Packer
                .FindFirstFittingContainer(
                    positions,
                    containers,
                    options,
                    TestContext.Current.CancellationToken
                )
                .ShouldBe(first);
        }
    }

    [Fact]
    public void PackAll_ReturnTheResultsInTheSameOrderOnEveryRun()
    {
        var positions = TiedPositions();
        var container = TiedContainer();
        var first = PackAll(positions, container, PackingGoal.Balanced);

        for (var run = 0; run < 20; run++)
        {
            PackAll(positions, container, PackingGoal.Balanced).ShouldBe(first);
        }
    }

    [Fact]
    public void PackOptimal_ReturnTheLargestPackedVolumeAmongEqualCounts()
    {
        var options = new PackingOptions { Goal = PackingGoal.Speed };
        var all = Packer.PackAll(
            TiedPositions(),
            TiedContainer(),
            options,
            TestContext.Current.CancellationToken
        );
        var best = PackOptimal(TiedPositions(), TiedContainer(), PackingGoal.Speed);

        var bestCount = all.Max(result => result.PackedItems.Count);
        var bestVolume = all.Where(result => result.PackedItems.Count == bestCount)
            .Max(PackedVolume);

        best.PackedItems.Count.ShouldBe(bestCount);
        PackedVolume(best).ShouldBe(bestVolume);
    }

    private static long PackedVolume(PackingResult<Item, Container> result) =>
        result.PackedItems.Sum(packed =>
            (long)packed.Orientation.Width.Millimeters
            * packed.Orientation.Height.Millimeters
            * packed.Orientation.Depth.Millimeters
        );

    [Fact]
    public void FindFirstFittingContainer_HandleZeroQuantity()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 10.cm(), height: 10.cm(), depth: 10.cm()), 0),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        // Zero quantity items are considered "completely packed" since there's nothing to pack
        result.ShouldNotBeNull();
        result.PackedItems.Count.ShouldBe(0);
        result.IsCompletelyPacked.ShouldBeTrue();
    }

    [Fact]
    public void FindFirstFittingContainer_HandleRotationNeeded()
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 40.cm(), height: 10.cm(), depth: 20.cm()), 1),
        };

        var containers = new List<Container>
        {
            // Container that can fit item only when rotated
            Container(width: 20.cm(), height: 50.cm(), depth: 40.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            cancellationToken: TestContext.Current.CancellationToken
        );

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[0]);
    }

    [Fact]
    public void DefaultToTheBalancedGoal()
    {
        PackingOptions.Default.Goal.ShouldBe(PackingGoal.Balanced);
        new PackingOptions().Goal.ShouldBe(PackingGoal.Balanced);
    }

    [Fact]
    public void PackAll_PackEveryIterationWithBothRulesForQuality()
    {
        var speed = PackAll(MixedPositions(), MixedContainer(), PackingGoal.Speed);
        var quality = PackAll(MixedPositions(), MixedContainer(), PackingGoal.Quality);

        quality.Count.ShouldBe(2 * speed.Count);
    }

    [Fact]
    public void PackAll_RepackOnlyTheIterationsWithinTwoPercentOfTheBestForBalanced()
    {
        var speed = PackAll(MixedPositions(), MixedContainer(), PackingGoal.Speed);
        var balanced = PackAll(MixedPositions(), MixedContainer(), PackingGoal.Balanced);

        var bestCount = speed.Max(result => result.PackedItems.Count);
        var repacked = speed.Count(result => result.PackedItems.Count * 100 >= bestCount * 98);

        // The input is chosen so that the window excludes some iterations and includes more than
        // the best one, or this test could not tell the window from repacking all or one.
        repacked.ShouldBeInRange(2, speed.Count - 1);
        balanced.Count.ShouldBe(speed.Count + repacked);
    }

    [Fact]
    public void PackOptimal_NeverPackFewerItemsForAMoreThoroughGoal()
    {
        var speed = PackOptimal(MixedPositions(), MixedContainer(), PackingGoal.Speed);
        var balanced = PackOptimal(MixedPositions(), MixedContainer(), PackingGoal.Balanced);
        var quality = PackOptimal(MixedPositions(), MixedContainer(), PackingGoal.Quality);

        balanced.PackedItems.Count.ShouldBeGreaterThanOrEqualTo(speed.PackedItems.Count);
        quality.PackedItems.Count.ShouldBeGreaterThanOrEqualTo(balanced.PackedItems.Count);
    }

    [Fact]
    public void PackOptimal_ReturnTheEarliestLargestPackedVolumeByDefaultForCompatibility()
    {
        var positions = TiedPositions();
        var container = TiedContainer();
        var all = PackAll(positions, container, PackingGoal.Compatibility).ToList();

        var best = PackOptimal(positions, container, PackingGoal.Compatibility);

        var bestVolume = all.Max(PackedVolume);
        best.ShouldBe(all.First(result => PackedVolume(result) == bestVolume));
        // The input is chosen so that the largest volume is not among the most items, or this
        // test could not tell the volume from the item count.
        best.PackedItems.Count.ShouldBeLessThan(all.Max(result => result.PackedItems.Count));
    }

    [Fact]
    public void PackOptimal_UseTheGivenComparerForCompatibility()
    {
        var positions = TiedPositions();
        var container = TiedContainer();
        var all = PackAll(positions, container, PackingGoal.Compatibility);

        var best = Packer.PackOptimal(
            positions,
            container,
            PackingResults.RankByPackedItemsCount<Item, Container>(),
            new PackingOptions { Goal = PackingGoal.Compatibility },
            TestContext.Current.CancellationToken
        );

        best.PackedItems.Count.ShouldBe(all.Max(result => result.PackedItems.Count));
    }

    [Fact]
    public void PackOptimal_RejectAnUnknownGoal()
    {
        Should.Throw<ArgumentOutOfRangeException>(() =>
            PackOptimal(MixedPositions(), MixedContainer(), (PackingGoal)42)
        );
    }

    [Theory]
    [InlineData(PackingGoal.Speed)]
    [InlineData(PackingGoal.Balanced)]
    [InlineData(PackingGoal.Quality)]
    [InlineData(PackingGoal.Compatibility)]
    public void FindFirstFittingContainer_FindTheFittingContainerForEveryGoal(PackingGoal goal)
    {
        var positions = new List<PackablePosition<Item>>
        {
            new(Item(width: 40.cm(), height: 40.cm(), depth: 40.cm()), 2),
        };

        var containers = new List<Container>
        {
            Container(width: 50.cm(), height: 50.cm(), depth: 50.cm()),
            Container(width: 100.cm(), height: 50.cm(), depth: 50.cm()),
        };

        var result = Packer.FindFirstFittingContainer(
            positions,
            containers,
            new PackingOptions { Goal = goal },
            TestContext.Current.CancellationToken
        );

        result.ShouldNotBeNull();
        result.Container.ShouldBe(containers[1]);
    }

    private static PackingResult<Item, Container> PackOptimal(
        List<PackablePosition<Item>> positions,
        Container container,
        PackingGoal goal
    )
    {
        return Packer.PackOptimal(
            positions,
            container,
            options: new PackingOptions { Goal = goal },
            cancellationToken: TestContext.Current.CancellationToken
        );
    }

    private static IReadOnlyCollection<PackingResult<Item, Container>> PackAll(
        List<PackablePosition<Item>> positions,
        Container container,
        PackingGoal goal
    )
    {
        return Packer.PackAll(
            positions,
            container,
            new PackingOptions { Goal = goal },
            TestContext.Current.CancellationToken
        );
    }

    // The first reference corpus case: three item types too many to fit, so that the iterations
    // differ in how many items they pack.
    private static List<PackablePosition<Item>> MixedPositions() =>
        [
            new(Item(width: 108.mm(), height: 76.mm(), depth: 30.mm()), 40),
            new(Item(width: 110.mm(), height: 43.mm(), depth: 25.mm()), 33),
            new(Item(width: 92.mm(), height: 81.mm(), depth: 55.mm()), 39),
        ];

    private static Container MixedContainer() =>
        Container(width: 587.mm(), height: 233.mm(), depth: 220.mm());

    // Several iterations tie on the best packed count (61) with three different packed volumes.
    private static List<PackablePosition<Item>> TiedPositions() =>
        [
            new(Item(width: 102.mm(), height: 90.mm(), depth: 51.mm()), 34),
            new(Item(width: 107.mm(), height: 67.mm(), depth: 49.mm()), 30),
            new(Item(width: 100.mm(), height: 58.mm(), depth: 93.mm()), 32),
        ];

    // Fits completely in many iterations, with different layouts.
    private static List<PackablePosition<Item>> FittingTiedPositions() =>
        [
            new(Item(width: 102.mm(), height: 90.mm(), depth: 51.mm()), 15),
            new(Item(width: 107.mm(), height: 67.mm(), depth: 49.mm()), 15),
            new(Item(width: 100.mm(), height: 58.mm(), depth: 93.mm()), 15),
        ];

    private static Container TiedContainer() =>
        Container(width: 403.mm(), height: 231.mm(), depth: 335.mm());

    private static Item Item(Length width, Length height, Length depth)
    {
        return new Item(new Dimensions(Width: width, Height: height, Depth: depth));
    }

    private static Container Container(Length width, Length height, Length depth, int cost = 0)
    {
        return new Container(new Dimensions(Width: width, Height: height, Depth: depth), cost);
    }
}
