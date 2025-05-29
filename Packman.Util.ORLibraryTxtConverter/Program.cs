// See https://aka.ms/new-console-template for more information

using System.Text.Json;

if (args.Length != 1)
{
    Console.Error.WriteLine(
        "Please provide exactly one argument, the path to the file to convert."
    );
    Environment.Exit(1);
}

await using var fileStream = File.OpenRead(args[0]);
using var streamReader = new StreamReader(fileStream);

await using var outputStream = Console.OpenStandardOutput();
var jsonWriter = new Utf8JsonWriter(outputStream, new JsonWriterOptions { Indented = true });

var knownIdentifiers = new Dictionary<string, int>();

jsonWriter.WriteStartArray();

while (await ConvertEntryAsync(streamReader, jsonWriter, knownIdentifiers))
    ;

jsonWriter.WriteEndArray();

jsonWriter.Flush();
outputStream.Flush();

async Task<bool> ConvertEntryAsync(
    StreamReader input,
    Utf8JsonWriter output,
    Dictionary<string, int> knownIdentifiers
)
{
    if (await input.ReadLineAsync() is not { } identifierLine)
    {
        return false;
    }

    if (await ExpectedResults.ParseAsync(input) is not { } expectedResults)
    {
        Console.Error.WriteLine($"Invalid entry '{identifierLine}'");
        return false;
    }

    if (await Dimensions.ParseAsync(input) is not { } containerDimensions)
    {
        Console.Error.WriteLine($"Invalid entry '{identifierLine}'");
        return false;
    }

    if (await input.ParseLineAsync(length: 1) is not { } lengthLine)
    {
        Console.Error.WriteLine($"Invalid entry '{identifierLine}'");
        return false;
    }

    var itemCount = (int)lengthLine[0];
    var items = new Item[itemCount];

    for (var i = 0; i < itemCount; i++)
    {
        if (await Item.ParseAsync(input) is not { } item)
        {
            Console.Error.WriteLine($"Invalid entry '{identifierLine}'");
            return false;
        }

        items[i] = item;
    }

    string? uniqueIdentifier;
    if (knownIdentifiers.TryAdd(identifierLine, 1))
    {
        uniqueIdentifier = $"{identifierLine} 1";
    }
    else
    {
        var index = knownIdentifiers[identifierLine] + 1;
        knownIdentifiers[identifierLine] = index;
        uniqueIdentifier = $"{identifierLine} {index}";
    }

    JsonSerializer.Serialize(
        output,
        new Entry(uniqueIdentifier, containerDimensions, items, expectedResults)
    );

    return true;
}

record Entry(
    string Id,
    Dimensions ContainerDimensions,
    IReadOnlyList<Item> ItemsToPack,
    ExpectedResults ExpectedResults
);

record ExpectedResults(
    string Set,
    int TotalItems,
    int PackedItems,
    decimal ContainerVolumeUtilizationFactor,
    decimal PackedItemsVolumeFactor
)
{
    public static async Task<ExpectedResults?> ParseAsync(StreamReader input)
    {
        return await input.ParseLineAsync(length: 6) is { } line
            ? new ExpectedResults(
                Set: ((int)line[0]).ToString(),
                TotalItems: (int)line[1],
                PackedItems: (int)line[2],
                ContainerVolumeUtilizationFactor: line[3] / 100.0m,
                PackedItemsVolumeFactor: line[4] / 100.0m
            )
            : null;
    }
}

record Dimensions(int Width, int Height, int Depth)
{
    public static async Task<Dimensions?> ParseAsync(StreamReader input)
    {
        return await input.ParseLineAsync(length: 3) is { } line
            ? new Dimensions(Width: (int)line[0], Height: (int)line[1], Depth: (int)line[2])
            : null;
    }
}

record Item(int Id, Dimensions Dimensions, int Quantity)
{
    public static async Task<Item?> ParseAsync(StreamReader input)
    {
        return await input.ParseLineAsync(length: 8) is { } line
            ? new Item(
                Id: (int)line[0],
                new Dimensions((int)line[1], (int)line[3], (int)line[5]),
                (int)line[7]
            )
            : null;
    }
}

static class StreamReaderExtensions
{
    public static async Task<decimal[]?> ParseLineAsync(this StreamReader input, int length)
    {
        if (await input.ReadLineAsync() is not { } line)
        {
            return null;
        }

        var parts = line.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );
        if (parts.Length != length)
        {
            await Console.Error.WriteLineAsync($"Expected {length} elements in line '{line}'");
            return null;
        }

        var parsed = new decimal[length];
        for (var i = 0; i < length; i++)
        {
            parsed[i] = decimal.Parse(parts[i]);
        }

        return parsed;
    }
}
