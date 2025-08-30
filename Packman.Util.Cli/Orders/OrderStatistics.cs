namespace Packman.Util.Cli.Orders;

internal static class OrderStatistics
{
    public const long VolumeBucketSizeMm3 = 1_000_000L; // 1 liter

    public static long CalculateItemVolume(ItemDto item)
    {
        if (item?.Dimensions == null) return 0L;
        
        var qty = item.Quantity;
        var vol = item.Dimensions.VolumeMm3;
        
        if (vol > 0)
        {
            return vol * qty;
        }
        
        return 0L;
    }

    public static long CalculateVolumeBucket(List<ItemDto>? items)
    {
        if (items == null) return 0L;
        
        var totalVolume = 0L;
        
        foreach (var item in items)
        {
            totalVolume += CalculateItemVolume(item);
        }
        
        return (totalVolume / VolumeBucketSizeMm3) * VolumeBucketSizeMm3;
    }
}