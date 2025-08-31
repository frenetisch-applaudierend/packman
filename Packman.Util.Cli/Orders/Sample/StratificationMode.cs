using Packman.Util.Cli.Orders;

namespace Packman.Util.Cli.Orders.Sample;

internal abstract class StratificationMode
{
    public static StratificationMode None { get; } = new NoStratificationMode();
    public static StratificationMode Items { get; } = new ItemsStratificationMode();
    public static StratificationMode ItemVolume { get; } = new ItemVolumeStratificationMode();

    public static StratificationMode FromString(string? stratify)
    {
        return stratify?.ToLowerInvariant() switch
        {
            "items" => Items,
            "item-volume" => ItemVolume,
            _ => None,
        };
    }

    public abstract List<OrderData> PerformSampling(
        List<OrderData> allOrders,
        int targetSize,
        StatsData? targetStats,
        Random random
    );

    protected static List<OrderData> AdjustSampleSize(
        List<OrderData> sampledOrders,
        List<OrderData> allOrders,
        int targetSize,
        Random random
    )
    {
        // If we don't have enough orders due to rounding, fill up with random sampling
        if (sampledOrders.Count < targetSize)
        {
            var remaining = allOrders.Except(sampledOrders).ToList();
            var additionalCount = targetSize - sampledOrders.Count;
            var additional = remaining.OrderBy(_ => random.Next()).Take(additionalCount);
            sampledOrders.AddRange(additional);
        }

        // If we have too many due to rounding, trim randomly
        if (sampledOrders.Count > targetSize)
        {
            sampledOrders = sampledOrders.OrderBy(_ => random.Next()).Take(targetSize).ToList();
        }

        return sampledOrders;
    }
}

internal sealed class NoStratificationMode : StratificationMode
{
    public override List<OrderData> PerformSampling(
        List<OrderData> allOrders,
        int targetSize,
        StatsData? targetStats,
        Random random
    )
    {
        // Simple random sampling
        return allOrders.OrderBy(_ => random.Next()).Take(targetSize).ToList();
    }
}

internal sealed class ItemsStratificationMode : StratificationMode
{
    public override List<OrderData> PerformSampling(
        List<OrderData> allOrders,
        int targetSize,
        StatsData? targetStats,
        Random random
    )
    {
        if (targetStats == null)
        {
            return allOrders.OrderBy(_ => random.Next()).Take(targetSize).ToList();
        }

        var sampledOrders = new List<OrderData>();

        // Group orders by total item count
        var ordersByItems = allOrders.GroupBy(o => o.TotalItems).ToList();

        foreach (var group in ordersByItems)
        {
            var itemCount = group.Key;
            var ordersInGroup = group.ToList();

            // Calculate target proportion for this group
            var targetProportion =
                targetStats.ByTotalItems.GetValueOrDefault(itemCount, 0)
                / (double)targetStats.OrdersCount;

            var targetCountForGroup = (int)Math.Round(targetSize * targetProportion);
            targetCountForGroup = Math.Min(targetCountForGroup, ordersInGroup.Count);

            // Sample from this group
            var groupSample = ordersInGroup.OrderBy(_ => random.Next()).Take(targetCountForGroup);
            sampledOrders.AddRange(groupSample);
        }

        return AdjustSampleSize(sampledOrders, allOrders, targetSize, random);
    }
}

internal sealed class ItemVolumeStratificationMode : StratificationMode
{
    public override List<OrderData> PerformSampling(
        List<OrderData> allOrders,
        int targetSize,
        StatsData? targetStats,
        Random random
    )
    {
        if (targetStats == null)
        {
            return allOrders.OrderBy(_ => random.Next()).Take(targetSize).ToList();
        }

        var sampledOrders = new List<OrderData>();

        // Group orders by volume bucket
        var ordersByVolume = allOrders.GroupBy(o => o.TotalVolumeBucketMm3).ToList();

        foreach (var group in ordersByVolume)
        {
            var volumeBucket = group.Key;
            var ordersInGroup = group.ToList();

            // Calculate target proportion for this group
            var targetProportion =
                targetStats.ByTotalItemVolumeBucketMm3.GetValueOrDefault(volumeBucket, 0)
                / (double)targetStats.OrdersCount;

            var targetCountForGroup = (int)Math.Round(targetSize * targetProportion);
            targetCountForGroup = Math.Min(targetCountForGroup, ordersInGroup.Count);

            // Sample from this group
            var groupSample = ordersInGroup.OrderBy(_ => random.Next()).Take(targetCountForGroup);
            sampledOrders.AddRange(groupSample);
        }

        return AdjustSampleSize(sampledOrders, allOrders, targetSize, random);
    }
}
