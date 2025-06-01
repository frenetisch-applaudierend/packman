using System.Text.Json;
using System.Text.Json.Serialization;

namespace Packman.Testing;

public static class Serialization
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = false,
        Converters = { new LengthJsonConverter() },
    };

    public static IReadOnlyList<TestCaseDescription> DeserializeTestCases(Stream stream)
    {
        return JsonSerializer.Deserialize<IReadOnlyList<TestCaseDescription>>(stream, Options)
            ?? [];
    }

    public static TestCaseDescription DeserializeTestCase(string jsonString)
    {
        return JsonSerializer.Deserialize<TestCaseDescription>(jsonString, Options)
            ?? throw new JsonException("Failed to deserialize TestCaseDescription.");
    }

    public static void SerializeTestCase(Utf8JsonWriter writer, TestCaseDescription testCase)
    {
        JsonSerializer.Serialize(writer, testCase, Options);
    }

    public static string SerializeTestCase(TestCaseDescription testCase)
    {
        return JsonSerializer.Serialize(testCase, Options);
    }
}

public sealed class LengthJsonConverter : JsonConverter<Length>
{
    public override Length Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType != JsonTokenType.Number)
        {
            throw new JsonException("Expected a number for Length.");
        }

        return Length.FromMillimeters(reader.GetInt32());
    }

    public override void Write(Utf8JsonWriter writer, Length value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Millimeters);
    }
}
