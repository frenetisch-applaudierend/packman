using Packman.Util.Cli.Orders;

namespace Packman.Util.Cli.Orders.Sample;

internal sealed class OrderData
{
    public required OrderDto Order { get; set; }
    public required int TotalItems { get; set; }
    public required int DistinctItems { get; set; }
    public required long TotalVolumeBucketMm3 { get; set; }
}
