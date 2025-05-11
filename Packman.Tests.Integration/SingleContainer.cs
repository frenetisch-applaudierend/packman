namespace Packman.Tests.Integration;

public class SingleContainer
{
    private readonly Container<int> container =
        new(
            Id: 1,
            Dimensions: new Dimensions(
                Width: Length.FromMeters(1.0),
                Height: Length.FromMeters(1.0),
                Depth: Length.FromMeters(1.0)));

    [Fact]
    public void SingleFittingItem()
    {
        var item = new Item<int>(
            Id: 1,
            Dimensions: new Dimensions(
                Width: Length.FromMeters(0.5),
                Height: Length.FromMeters(0.5),
                Depth: Length.FromMeters(0.5)));

        Comparer.AssertSameResult(
            positions: [new PackablePosition<int>(Item: item, Quantity: 1)],
            containers: [container]);
    }
}