using Shouldly;

namespace Packman.Testing.UnitTests;

public class PackingResultShould
{
    private readonly Item _testItem = new(new Dimensions(10.cm(), 20.cm(), 30.cm()));
    private readonly Container _testContainer = new(new Dimensions(100.cm(), 200.cm(), 300.cm()));
    private readonly Dimensions _testOrientation = new(100.cm(), 200.cm(), 300.cm());

    [Fact]
    public void CreateWithAllProperties()
    {
        var packedItems = new List<PackedItem<Item>>
        {
            new(
                _testItem,
                new Location(5.cm(), 10.cm(), 15.cm()),
                new Dimensions(10.cm(), 20.cm(), 30.cm())
            ),
        };
        var unpackedPositions = new List<PackablePosition<Item>> { new(_testItem, 2) };

        var result = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );

        result.Container.ShouldBe(_testContainer);
        result.ContainerOrientation.ShouldBe(_testOrientation);
        result.PackedItems.ShouldBe(packedItems);
        result.UnpackedPositions.ShouldBe(unpackedPositions);
    }

    [Fact]
    public void IndicateCompletelyPackedWhenNoUnpackedItems()
    {
        var packedItems = new List<PackedItem<Item>>
        {
            new(
                _testItem,
                new Location(5.cm(), 10.cm(), 15.cm()),
                new Dimensions(10.cm(), 20.cm(), 30.cm())
            ),
        };
        var unpackedPositions = new List<PackablePosition<Item>>();

        var result = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );

        result.IsCompletelyPacked.ShouldBeTrue();
    }

    [Fact]
    public void IndicateNotCompletelyPackedWhenUnpackedItemsExist()
    {
        var packedItems = new List<PackedItem<Item>>();
        var unpackedPositions = new List<PackablePosition<Item>> { new(_testItem, 1) };

        var result = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );

        result.IsCompletelyPacked.ShouldBeFalse();
    }

    [Fact]
    public void BeEqualWhenAllPropertiesMatch()
    {
        var packedItems = new List<PackedItem<Item>>
        {
            new(
                _testItem,
                new Location(5.cm(), 10.cm(), 15.cm()),
                new Dimensions(10.cm(), 20.cm(), 30.cm())
            ),
        };
        var unpackedPositions = new List<PackablePosition<Item>> { new(_testItem, 1) };

        var result1 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );
        var result2 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );

        result1.ShouldBe(result2);
        (result1 == result2).ShouldBeTrue();
    }

    [Fact]
    public void BeNotEqualWhenContainerDiffers()
    {
        var differentContainer = new Container(new Dimensions(50.cm(), 50.cm(), 50.cm()));
        var packedItems = new List<PackedItem<Item>>();
        var unpackedPositions = new List<PackablePosition<Item>>();

        var result1 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );
        var result2 = new PackingResult<Item, Container>(
            differentContainer,
            _testOrientation,
            packedItems,
            unpackedPositions
        );

        result1.ShouldNotBe(result2);
        (result1 != result2).ShouldBeTrue();
    }

    [Fact]
    public void HaveConsistentHashCode()
    {
        // Deliberately distinct List instances with content-equal elements: Equals() compares
        // PackedItems/UnpackedPositions via SequenceEqual, so GetHashCode() must agree for
        // these even though the list references themselves differ.
        var result1 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(
                    _testItem,
                    new Location(5.cm(), 10.cm(), 15.cm()),
                    new Dimensions(10.cm(), 20.cm(), 30.cm())
                ),
            },
            new List<PackablePosition<Item>> { new(_testItem, 2) }
        );
        var result2 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(
                    _testItem,
                    new Location(5.cm(), 10.cm(), 15.cm()),
                    new Dimensions(10.cm(), 20.cm(), 30.cm())
                ),
            },
            new List<PackablePosition<Item>> { new(_testItem, 2) }
        );

        result1.ShouldBe(result2);
        result1.GetHashCode().ShouldBe(result2.GetHashCode());
    }

    [Fact]
    public void HandleEmptyCollections()
    {
        var result = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>(),
            new List<PackablePosition<Item>>()
        );

        result.PackedItems.Count.ShouldBe(0);
        result.UnpackedPositions.Count.ShouldBe(0);
        result.IsCompletelyPacked.ShouldBeTrue(); // No items to pack = completely packed
    }
}

public class PackingResultsShould
{
    private readonly Container _testContainer = new(new Dimensions(100.cm(), 200.cm(), 300.cm()));
    private readonly Dimensions _testOrientation = new(100.cm(), 200.cm(), 300.cm());
    private readonly Item _testItem = new(new Dimensions(10.cm(), 20.cm(), 30.cm()));

    [Fact]
    public void RankByPackedItemsCount_PreferMorePackedItems()
    {
        var resultWith1Item = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(_testItem, Location.Zero, new Dimensions(10.cm(), 20.cm(), 30.cm())),
            },
            new List<PackablePosition<Item>>()
        );

        var resultWith3Items = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(
                    _testItem,
                    new Location(0.cm(), 0.cm(), 0.cm()),
                    new Dimensions(10.cm(), 20.cm(), 30.cm())
                ),
                new(
                    _testItem,
                    new Location(10.cm(), 0.cm(), 0.cm()),
                    new Dimensions(10.cm(), 20.cm(), 30.cm())
                ),
                new(
                    _testItem,
                    new Location(20.cm(), 0.cm(), 0.cm()),
                    new Dimensions(10.cm(), 20.cm(), 30.cm())
                ),
            },
            new List<PackablePosition<Item>>()
        );

        var comparer = PackingResults.RankByPackedItemsCount<Item, Container>();
        var comparison = comparer.Compare(resultWith1Item, resultWith3Items);

        comparison.ShouldBeLessThan(0); // 1 item < 3 items
    }

    [Fact]
    public void RankByPackedItemsCount_HandleEqualItemCounts()
    {
        var result1 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(_testItem, Location.Zero, new Dimensions(10.cm(), 20.cm(), 30.cm())),
            },
            new List<PackablePosition<Item>>()
        );

        var result2 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(
                    _testItem,
                    new Location(100.cm(), 0.cm(), 0.cm()),
                    new Dimensions(10.cm(), 20.cm(), 30.cm())
                ),
            },
            new List<PackablePosition<Item>>()
        );

        var comparer = PackingResults.RankByPackedItemsCount<Item, Container>();
        var comparison = comparer.Compare(result1, result2);

        comparison.ShouldBe(0); // Equal item counts and volumes
    }

    [Fact]
    public void RankByPackedItemsCount_PreferLargerPackedVolumeAmongEqualItemCounts()
    {
        var smallItem = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(_testItem, Location.Zero, new Dimensions(10.cm(), 20.cm(), 30.cm())),
            },
            new List<PackablePosition<Item>>()
        );

        var largeItem = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(_testItem, Location.Zero, new Dimensions(20.cm(), 20.cm(), 30.cm())),
            },
            new List<PackablePosition<Item>>()
        );

        var comparer = PackingResults.RankByPackedItemsCount<Item, Container>();

        comparer.Compare(smallItem, largeItem).ShouldBeLessThan(0);
        comparer.Compare(largeItem, smallItem).ShouldBeGreaterThan(0);
    }

    [Fact]
    public void RankByPackedItemsCount_HandleEmptyResults()
    {
        var emptyResult1 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>(),
            new List<PackablePosition<Item>>()
        );

        var emptyResult2 = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>(),
            new List<PackablePosition<Item>>()
        );

        var comparer = PackingResults.RankByPackedItemsCount<Item, Container>();
        var comparison = comparer.Compare(emptyResult1, emptyResult2);

        comparison.ShouldBe(0); // Both empty
    }

    [Fact]
    public void RankByPackedVolume_PreferLargerPackedVolumeOverMoreItems()
    {
        var twoSmallItems = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(_testItem, Location.Zero, new Dimensions(10.cm(), 10.cm(), 10.cm())),
                new(_testItem, Location.Zero, new Dimensions(10.cm(), 10.cm(), 10.cm())),
            },
            new List<PackablePosition<Item>>()
        );

        var oneLargeItem = new PackingResult<Item, Container>(
            _testContainer,
            _testOrientation,
            new List<PackedItem<Item>>
            {
                new(_testItem, Location.Zero, new Dimensions(20.cm(), 20.cm(), 20.cm())),
            },
            new List<PackablePosition<Item>>()
        );

        var comparer = PackingResults.RankByPackedVolume<Item, Container>();

        comparer.Compare(oneLargeItem, twoSmallItems).ShouldBeGreaterThan(0);
        comparer.Compare(twoSmallItems, oneLargeItem).ShouldBeLessThan(0);
        comparer.Compare(oneLargeItem, oneLargeItem).ShouldBe(0);
    }
}
