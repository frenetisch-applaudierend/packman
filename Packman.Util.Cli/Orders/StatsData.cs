using System.Text.Json;

namespace Packman.Util.Cli.Orders;

internal sealed class StatsData
{
    public long OrdersCount { get; set; }
    public long VolumeBucketSizeMm3 { get; set; }
    public Dictionary<int, long> ByTotalItems { get; set; } = new();
    public Dictionary<int, long> ByDistinctItems { get; set; } = new();
    public Dictionary<long, long> ByTotalItemVolumeBucketMm3 { get; set; } = new();

    public static async Task<StatsData> LoadAsync(FileInfo statsFile)
    {
        await using var stream = File.OpenRead(statsFile.FullName);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return await JsonSerializer.DeserializeAsync<StatsData>(stream, options)
            ?? throw new InvalidOperationException("Failed to load stats file");
    }
}
