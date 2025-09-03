using Shouldly;

namespace Packman.Testing.UnitTests;

public class PackedItemShould
{
    private readonly Item _testItem = new(new Dimensions(10.cm(), 20.cm(), 30.cm()));
    private readonly Location _testLocation = new(5.cm(), 10.cm(), 15.cm());
    private readonly Dimensions _testOrientation = new(10.cm(), 20.cm(), 30.cm());

    [Fact]
    public void CreateWithAllProperties()
    {
        var packedItem = new PackedItem<Item>(_testItem, _testLocation, _testOrientation);

        packedItem.Item.ShouldBe(_testItem);
        packedItem.Location.ShouldBe(_testLocation);
        packedItem.Orientation.ShouldBe(_testOrientation);
    }

    [Fact]
    public void BeEqualWhenAllPropertiesMatch()
    {
        var packedItem1 = new PackedItem<Item>(_testItem, _testLocation, _testOrientation);
        var packedItem2 = new PackedItem<Item>(_testItem, _testLocation, _testOrientation);

        packedItem1.ShouldBe(packedItem2);
        (packedItem1 == packedItem2).ShouldBeTrue();
    }

    [Fact]
    public void BeNotEqualWhenLocationDiffers()
    {
        var differentLocation = new Location(1.cm(), 2.cm(), 3.cm());

        var packedItem1 = new PackedItem<Item>(_testItem, _testLocation, _testOrientation);
        var packedItem2 = new PackedItem<Item>(_testItem, differentLocation, _testOrientation);

        packedItem1.ShouldNotBe(packedItem2);
        (packedItem1 != packedItem2).ShouldBeTrue();
    }

    [Fact]
    public void SupportDeconstruction()
    {
        var packedItem = new PackedItem<Item>(_testItem, _testLocation, _testOrientation);

        var (item, location, orientation) = packedItem;

        item.ShouldBe(_testItem);
        location.ShouldBe(_testLocation);
        orientation.ShouldBe(_testOrientation);
    }

    [Fact]
    public void HandleZeroLocation()
    {
        var packedItem = new PackedItem<Item>(_testItem, Location.Zero, _testOrientation);

        packedItem.Location.ShouldBe(Location.Zero);
        packedItem.Location.X.ShouldBe(Length.Zero);
        packedItem.Location.Y.ShouldBe(Length.Zero);
        packedItem.Location.Z.ShouldBe(Length.Zero);
    }
}
