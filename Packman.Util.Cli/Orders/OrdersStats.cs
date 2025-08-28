using System.Text.Json;

namespace Packman.Util.Cli.Orders;

internal static class OrdersStats
{
    private const long VolumeBucketSizeMm3 = 1_000_000L; // 1 liter

    public static async Task RunAsync(FileInfo input, string output)
    {
        await using var inStream = OrderInput.OpenJsonStream(input);

        var byTotalItems = new Dictionary<int, long>();
        var byDistinctItems = new Dictionary<int, long>();
        var byVolumeBucket = new Dictionary<long, long>();
        long ordersCount = 0;

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        await foreach (
            var order in JsonSerializer.DeserializeAsyncEnumerable<OrderDto>(inStream, options)
        )
        {
            if (order is null)
            {
                continue;
            }

            var totalItems = 0;
            var totalVolume = 0L;
            var distinctSet = new HashSet<long>();

            if (order.Items is not null)
            {
                foreach (var item in order.Items)
                {
                    var qty = item?.Quantity ?? 0;
                    if (qty <= 0)
                        continue;

                    totalItems += qty;

                    var dims = item!.Dimensions;
                    if (dims is not null)
                    {
                        var vol = dims.VolumeMm3;
                        if (vol > 0)
                        {
                            totalVolume += vol * qty;
                        }
                    }

                    // distinct key by Id if present; else by dimensions triple
                    long key = item.Id ?? 0;
                    if (key == 0)
                    {
                        var w = (long)(item.Dimensions?.WidthMm ?? -1);
                        var h = (long)(item.Dimensions?.HeightMm ?? -1);
                        var d = (long)(item.Dimensions?.DepthMm ?? -1);
                        key = Hash3(w, h, d);
                    }
                    distinctSet.Add(key);
                }
            }

            var distinctItems = distinctSet.Count;
            var volBucket = (totalVolume / VolumeBucketSizeMm3) * VolumeBucketSizeMm3;

            Increment(byTotalItems, totalItems);
            Increment(byDistinctItems, distinctItems);
            Increment(byVolumeBucket, volBucket);

            ordersCount++;
        }

        var result = new StatsOutput
        {
            VolumeBucketSizeMm3 = VolumeBucketSizeMm3,
            OrdersCount = ordersCount,
            ByTotalItems = byTotalItems
                .OrderBy(kv => kv.Key)
                .ToDictionary(kv => kv.Key, kv => kv.Value),
            ByDistinctItems = byDistinctItems
                .OrderBy(kv => kv.Key)
                .ToDictionary(kv => kv.Key, kv => kv.Value),
            ByTotalItemVolumeBucketMm3 = byVolumeBucket
                .OrderBy(kv => kv.Key)
                .ToDictionary(kv => kv.Key, kv => kv.Value),
        };

        await WriteOutputAsync(result, output);
    }

    private static void Increment<TKey>(Dictionary<TKey, long> dict, TKey key)
        where TKey : notnull
    {
        if (dict.TryGetValue(key, out var count))
            dict[key] = count + 1;
        else
            dict[key] = 1;
    }

    private static long Hash3(long a, long b, long c)
    {
        unchecked
        {
            var h = 17L;
            h = h * 31 + a;
            h = h * 31 + b;
            h = h * 31 + c;
            return h;
        }
    }

    private static async Task WriteOutputAsync(StatsOutput result, string output)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };

        if (output == "-")
        {
            await JsonSerializer.SerializeAsync(Console.OpenStandardOutput(), result, options);
            await Console.Out.FlushAsync();
            return;
        }

        await using var fs = File.Create(output);
        await JsonSerializer.SerializeAsync(fs, result, options);
    }

    private sealed class OrderDto
    {
        public int? Id { get; set; }
        public List<ItemDto>? Items { get; set; }
    }

    private sealed class ItemDto
    {
        public int? Id { get; set; }
        public int Quantity { get; set; }
        public DimensionsDto? Dimensions { get; set; }
    }

    private sealed class DimensionsDto
    {
        public int? WidthMm { get; set; }
        public int? HeightMm { get; set; }
        public int? DepthMm { get; set; }
        public int? WeightG { get; set; }
        public long VolumeMm3
        {
            get
            {
                var w = (long)(WidthMm ?? 0);
                var h = (long)(HeightMm ?? 0);
                var d = (long)(DepthMm ?? 0);
                if (w <= 0 || h <= 0 || d <= 0)
                    return 0L;
                return w * h * d;
            }
        }
    }

    private sealed class StatsOutput
    {
        public required long OrdersCount { get; set; }
        public required long VolumeBucketSizeMm3 { get; set; }
        public required Dictionary<int, long> ByTotalItems { get; set; }
        public required Dictionary<int, long> ByDistinctItems { get; set; }
        public required Dictionary<long, long> ByTotalItemVolumeBucketMm3 { get; set; }
    }
}
