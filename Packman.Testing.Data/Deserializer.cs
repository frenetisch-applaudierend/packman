using System.Text.Json;

namespace Packman.Testing.Data;

internal static class Deserializer
{
    public static IReadOnlyList<TestCaseDescription> DeserializeTestCases(Stream stream)
    {
        var testCases =
            JsonSerializer.Deserialize<IEnumerable<TestCaseDescriptionData>>(stream) ?? [];

        return [.. testCases.Select(ToTestCaseDescription)];
    }

    private static TestCaseDescription ToTestCaseDescription(
        TestCaseDescriptionData testCaseDescriptionData
    )
    {
        var container = new TestContainer(
            Id: 1,
            Dimensions: ToDimensions(testCaseDescriptionData.ContainerDimensions)
        );

        var positions = testCaseDescriptionData.ItemsToPack.Select(ToPackablePosition).ToList();

        return new TestCaseDescription(
            Id: testCaseDescriptionData.Id,
            Container: container,
            Positions: positions,
            ExpectedResults: testCaseDescriptionData.ExpectedResults
        );
    }

    private static PackablePosition<TestItem> ToPackablePosition(ItemData itemData)
    {
        return new PackablePosition<TestItem>(
            Item: new TestItem(Id: itemData.Id, Dimensions: ToDimensions(itemData.Dimensions)),
            Quantity: itemData.Quantity
        );
    }

    private static Dimensions ToDimensions(DimensionsData dimensionsData)
    {
        return new Dimensions(
            Width: Length.FromMillimeters(dimensionsData.Width),
            Height: Length.FromMillimeters(dimensionsData.Height),
            Depth: Length.FromMillimeters(dimensionsData.Depth)
        );
    }

    private record TestCaseDescriptionData(
        string Id,
        DimensionsData ContainerDimensions,
        IReadOnlyList<ItemData> ItemsToPack,
        TestCaseResult ExpectedResults
    );

    private record ItemData(int Id, DimensionsData Dimensions, int Quantity);

    private record DimensionsData(int Width, int Height, int Depth);
}
