using System.Text.Json;
using Packman.Util.Cli.Orders;

namespace Packman.Util.Cli.Orders.Sample;

internal static class SampleCommandHandler
{
    public static async Task RunAsync(
        FileInfo input,
        string output,
        int seed,
        int? count,
        double? fraction,
        string? stratify,
        FileInfo? stats
    )
    {
        ValidateInputs(count, fraction);

        // Load stats if provided
        StatsData? targetStats = null;
        if (stats != null)
        {
            targetStats = await StatsData.LoadAsync(stats);
        }

        var stratificationMode = StratificationMode.FromString(stratify);

        // Perform sampling
        var sampledOrders = await SampleOrdersAsync(
            input,
            seed,
            count,
            fraction,
            stratificationMode,
            targetStats
        );

        // Write output
        Console.Error.WriteLine($"Writing {sampledOrders.Count} sampled orders to {output}...");
        var orders = sampledOrders.Select(od => od.Order).ToList();
        await OutputWriter.WriteJsonAsync(orders, output);

        Console.Error.WriteLine("Sampling completed successfully.");
    }

    private static async Task<List<OrderData>> SampleOrdersAsync(
        FileInfo input,
        int seed,
        int? count,
        double? fraction,
        StratificationMode stratificationMode,
        StatsData? targetStats
    )
    {
        await using var inStream = OrderInput.OpenJsonStream(input);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var allOrders = new List<OrderData>();

        // First pass: read all orders and compute their characteristics
        await foreach (
            var order in JsonSerializer.DeserializeAsyncEnumerable<OrderDto>(inStream, options)
        )
        {
            if (order?.Items == null)
                continue;

            var orderData = new OrderData
            {
                Order = order,
                TotalItems = order.Items.Sum(i => i?.Quantity ?? 0),
                DistinctItems = order
                    .Items.Where(i => i != null)
                    .Select(i => i!.Id)
                    .Distinct()
                    .Count(),
                TotalVolumeBucketMm3 = OrderStatistics.CalculateVolumeBucket(order.Items),
            };

            allOrders.Add(orderData);
        }

        if (allOrders.Count == 0)
        {
            return new List<OrderData>();
        }

        // Calculate target sample size
        var targetSize = count ?? (int)Math.Ceiling(allOrders.Count * fraction!.Value);
        targetSize = Math.Min(targetSize, allOrders.Count);

        Console.Error.WriteLine(
            $"Sampling {targetSize} orders from {allOrders.Count} total orders..."
        );

        // Perform sampling based on strategy
        var random = new Random(seed);
        var sampledOrders = stratificationMode.PerformSampling(
            allOrders,
            targetSize,
            targetStats,
            random
        );

        return sampledOrders;
    }

    private static void ValidateInputs(int? count, double? fraction)
    {
        if (!count.HasValue && !fraction.HasValue)
        {
            throw new ArgumentException("Either --count or --fraction must be specified");
        }

        if (count.HasValue && fraction.HasValue)
        {
            throw new ArgumentException("--count and --fraction are mutually exclusive");
        }

        if (count.HasValue && count.Value <= 0)
        {
            throw new ArgumentException("--count must be positive");
        }

        if (fraction.HasValue && (fraction.Value <= 0 || fraction.Value > 1))
        {
            throw new ArgumentException("--fraction must be in range (0, 1]");
        }
    }
}
