using System.Text.Json;
using System.Text.Json.Serialization;

namespace Packman.TestData;

internal class Deserializer
{
    public static IEnumerable<TestCaseDescription> DeserializeTestCases(Stream stream)
    {
        var testCases = JsonSerializer.Deserialize<IEnumerable<TestCaseDescriptionData>>(stream) ?? [];

        return [.. testCases.Select(ToTestCaseDescription)];
    }

    private static TestCaseDescription ToTestCaseDescription(
            TestCaseDescriptionData testCaseDescriptionData)
    {
        var container = new Container<int>(
            Id: 1,
            Dimensions: ToDimensions(testCaseDescriptionData.ContainerDimensions));

        var positions = testCaseDescriptionData.ItemsToPack
            .Select(ToPackablePosition)
            .ToList();

        var expectedResult = new TestCaseResult(
            testCaseDescriptionData.ExpectedResult.TotalItems,
            testCaseDescriptionData.ExpectedResult.PackedItems,
            testCaseDescriptionData.ExpectedResult.ContainerVolumeUtilizationFactor,
            testCaseDescriptionData.ExpectedResult.PackedItemsVolumeFactor);

        return new TestCaseDescription(container, positions, expectedResult);
    }

    private static PackablePosition<int> ToPackablePosition(ItemData itemData)
    {
        return new PackablePosition<int>(new Item<int>(
            Id: itemData.Id,
            Dimensions: ToDimensions(itemData.Dimensions)),
            Quantity: itemData.Quantity);
    }

    private static Dimensions ToDimensions(DimensionsData dimensionsData)
    {
        return new Dimensions(
            Width: Length.FromMillimeters(dimensionsData.Width),
            Height: Length.FromMillimeters(dimensionsData.Height),
            Depth: Length.FromMillimeters(dimensionsData.Depth));
    }

    private record TestCaseDescriptionData(
        DimensionsData ContainerDimensions,
        IReadOnlyList<ItemData> ItemsToPack,
        TestCaseResult ExpectedResult);

    private record ItemData(
        int Id,
        DimensionsData Dimensions,
        int Quantity);

    private record TestCaseResultData(
        int TotalItems,
        int PackedItems,
        double ContainerVolumeUtilizationFactor,
        double PackedItemsVolumeFactor);

    private record DimensionsData(int Width, int Height, int Depth);
}

internal class ContainerConverter : JsonConverter<Container<int>>
{
    public override Container<int> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var container = JsonSerializer.Deserialize<Container<int>>(ref reader, options);
        return container ?? throw new JsonException("Failed to deserialize Container.");
    }

    public override void Write(Utf8JsonWriter writer, Container<int> value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, options);
    }
}

internal class ItemConverter : JsonConverter<Item<int>>
{
    public override Item<int> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var item = JsonSerializer.Deserialize<Item<int>>(ref reader, options);
        return item ?? throw new JsonException("Failed to deserialize Item.");
    }

    public override void Write(Utf8JsonWriter writer, Item<int> value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, options);
    }
}