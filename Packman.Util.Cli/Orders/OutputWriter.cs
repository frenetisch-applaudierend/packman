using System.IO.Compression;
using System.Text.Json;

namespace Packman.Util.Cli.Orders;

internal static class OutputWriter
{
    public static async Task WriteJsonAsync<T>(T data, string output, bool indent = false)
    {
        var options = new JsonSerializerOptions { WriteIndented = indent };

        if (output == "-")
        {
            await JsonSerializer.SerializeAsync(Console.OpenStandardOutput(), data, options);
            await Console.Out.FlushAsync();
            return;
        }

        var shouldZip = output.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);

        if (shouldZip)
        {
            await using var fileStream = File.Create(output);
            using var archive = new ZipArchive(fileStream, ZipArchiveMode.Create);
            var jsonFileName = Path.GetFileNameWithoutExtension(output) + ".json";
            var entry = archive.CreateEntry(jsonFileName);
            
            await using var entryStream = entry.Open();
            await JsonSerializer.SerializeAsync(entryStream, data, options);
        }
        else
        {
            await using var fs = File.Create(output);
            await JsonSerializer.SerializeAsync(fs, data, options);
        }
    }
}