using Shouldly;

namespace Packman.Testing.UnitTests;

public class LocationShould
{
    [Fact]
    public void CreateWithCoordinates()
    {
        var x = Length.FromMillimeters(100);
        var y = Length.FromMillimeters(200);
        var z = Length.FromMillimeters(300);

        var location = new Location(x, y, z);

        location.X.ShouldBe(x);
        location.Y.ShouldBe(y);
        location.Z.ShouldBe(z);
    }

    [Fact]
    public void CreateZeroLocation()
    {
        var location = Location.Zero;

        location.X.ShouldBe(Length.Zero);
        location.Y.ShouldBe(Length.Zero);
        location.Z.ShouldBe(Length.Zero);
    }

    [Fact]
    public void CreateDefaultLocation()
    {
        var location = default(Location);

        location.X.ShouldBe(Length.Zero);
        location.Y.ShouldBe(Length.Zero);
        location.Z.ShouldBe(Length.Zero);
        location.ShouldBe(Location.Zero);
    }

    [Fact]
    public void BeEqualWhenCoordinatesMatch()
    {
        var location1 = new Location(10.cm(), 20.cm(), 30.cm());
        var location2 = new Location(10.cm(), 20.cm(), 30.cm());

        location1.ShouldBe(location2);
        (location1 == location2).ShouldBeTrue();
        (location1 != location2).ShouldBeFalse();
    }

    [Fact]
    public void BeNotEqualWhenCoordinatesDiffer()
    {
        var location1 = new Location(10.cm(), 20.cm(), 30.cm());
        var location2 = new Location(10.cm(), 20.cm(), 31.cm());

        location1.ShouldNotBe(location2);
        (location1 != location2).ShouldBeTrue();
        (location1 == location2).ShouldBeFalse();
    }

    [Fact]
    public void HandleNegativeCoordinates()
    {
        // Note: Length doesn't allow negative values, but if it did, Location should handle them
        // For now, we'll test with zero since Length constructor throws on negative
        var location = new Location(Length.Zero, Length.Zero, Length.Zero);

        location.X.ShouldBe(Length.Zero);
        location.Y.ShouldBe(Length.Zero);
        location.Z.ShouldBe(Length.Zero);
    }

    [Fact]
    public void AllowLargeCoordinates()
    {
        var x = Length.FromMeters(1000);
        var y = Length.FromMeters(2000);
        var z = Length.FromMeters(3000);

        var location = new Location(x, y, z);

        location.X.ShouldBe(x);
        location.Y.ShouldBe(y);
        location.Z.ShouldBe(z);
    }

    [Fact]
    public void SupportDeconstruction()
    {
        var location = new Location(10.cm(), 20.cm(), 30.cm());

        var (x, y, z) = location;

        x.ShouldBe(10.cm());
        y.ShouldBe(20.cm());
        z.ShouldBe(30.cm());
    }

    [Fact]
    public void HaveCorrectHashCodeBehavior()
    {
        var location1 = new Location(10.cm(), 20.cm(), 30.cm());
        var location2 = new Location(10.cm(), 20.cm(), 30.cm());
        var location3 = new Location(11.cm(), 20.cm(), 30.cm());

        location1.GetHashCode().ShouldBe(location2.GetHashCode());
        location1.GetHashCode().ShouldNotBe(location3.GetHashCode());
    }

    [Fact]
    public void BeUsableInCollections()
    {
        var locations = new HashSet<Location>
        {
            new(10.cm(), 20.cm(), 30.cm()),
            new(10.cm(), 20.cm(), 30.cm()), // Duplicate
            new(11.cm(), 20.cm(), 30.cm())
        };

        locations.Count.ShouldBe(2); // Duplicate should be eliminated
    }
}