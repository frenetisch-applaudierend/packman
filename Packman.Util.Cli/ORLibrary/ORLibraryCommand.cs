using System.CommandLine;
using System.Data.Common;
using System.Text.Json;
using Packman;
using Packman.Testing;

namespace Packman.Util.Cli.ORLibrary;

public static class ORLibraryCommand
{
    public static Command Create()
    {
        var inputFileArgument = new Argument<FileInfo>("input-file")
        {
            Description = "Path to the OR-Library text file to convert",
        };

        var command = new Command("orlibrary", "Convert OR-Library text files to JSON format")
        {
            inputFileArgument,
        };

        command.SetAction(
            async (parseResult, cancellationToken) =>
            {
                var inputFile = parseResult.GetValue(inputFileArgument)!;
                if (!inputFile.Exists)
                {
                    Console.Error.WriteLine($"File not found: {inputFile.FullName}");
                    Environment.Exit(1);
                }

                await ConvertFileAsync(inputFile.FullName);
            }
        );

        return command;
    }

    private static async Task ConvertFileAsync(string filePath)
    {
        await using var fileStream = File.OpenRead(filePath);
        using var streamReader = new StreamReader(fileStream);

        await using var outputStream = Console.OpenStandardOutput();
        var jsonWriter = new Utf8JsonWriter(
            outputStream,
            new JsonWriterOptions { Indented = true }
        );

        var knownIdentifiers = new Dictionary<string, int>();

        jsonWriter.WriteStartArray();

        while (await ConvertEntryAsync(streamReader, jsonWriter, knownIdentifiers))
            ;

        jsonWriter.WriteEndArray();

        jsonWriter.Flush();
        outputStream.Flush();
    }

    private static async Task<bool> ConvertEntryAsync(
        StreamReader input,
        Utf8JsonWriter output,
        Dictionary<string, int> knownIdentifiers
    )
    {
        if (await input.ReadLineAsync() is not { } identifierLine)
        {
            return false;
        }

        if (await ParseResultAsync(input) is not { } result)
        {
            Console.Error.WriteLine($"Invalid entry '{identifierLine}'");
            return false;
        }

        if (await ParseDimensionsAsync(input) is not { } containerDimensions)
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
        var positions = new PackablePosition<TestItem>[itemCount];

        for (var i = 0; i < itemCount; i++)
        {
            if (await ParsePositionAsync(input) is not { } position)
            {
                Console.Error.WriteLine($"Invalid entry '{identifierLine}'");
                return false;
            }

            positions[i] = position;
        }

        var uniqueIdentifier = UniqueIdentifier(identifierLine, knownIdentifiers);
        var testCaseInput = new TestCaseInput(
            Container: new TestContainer(Id: 0, Dimensions: containerDimensions),
            Positions: positions
        );

        Serialization.SerializeTestCase(
            output,
            new TestCaseDescription(
                Id: uniqueIdentifier,
                Input: testCaseInput,
                ExpectedResults: result
            )
        );

        return true;
    }

    private static async Task<TestCaseResult?> ParseResultAsync(StreamReader input)
    {
        return await input.ParseLineAsync(length: 6) is { } line
            ? new TestCaseResult(
                TotalItems: (int)line[1],
                PackedItems: (int)line[2],
                ContainerVolumeUtilizationFactor: (double)(line[3] / 100.0m),
                PackedItemsVolumeFactor: (double)(line[4] / 100.0m)
            )
            : null;
    }

    private static async Task<Dimensions?> ParseDimensionsAsync(StreamReader input)
    {
        return await input.ParseLineAsync(length: 3) is { } line
            ? new Dimensions(
                Width: Length.FromMillimeters((int)line[0]),
                Height: Length.FromMillimeters((int)line[1]),
                Depth: Length.FromMillimeters((int)line[2])
            )
            : null;
    }

    private static async Task<PackablePosition<TestItem>?> ParsePositionAsync(StreamReader input)
    {
        if (!(await input.ParseLineAsync(length: 8) is { } line))
        {
            return null;
        }

        var id = (int)line[0];
        var dimensions = new Dimensions(
            Width: Length.FromMillimeters((int)line[1]),
            Height: Length.FromMillimeters((int)line[3]),
            Depth: Length.FromMillimeters((int)line[5])
        );
        var quantity = (int)line[7];

        var item = new TestItem(Id: id, Dimensions: dimensions);
        return new PackablePosition<TestItem>(item, quantity);
    }

    private static string UniqueIdentifier(
        string identifierLine,
        IDictionary<string, int> knownIdentifiers
    )
    {
        if (knownIdentifiers.TryAdd(identifierLine, 1))
        {
            return $"{identifierLine} 1";
        }
        else
        {
            var index = knownIdentifiers[identifierLine] + 1;
            knownIdentifiers[identifierLine] = index;
            return $"{identifierLine} {index}";
        }
    }
}

internal static class StreamReaderExtensions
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
