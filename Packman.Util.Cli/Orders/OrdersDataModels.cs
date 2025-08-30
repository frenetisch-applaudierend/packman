namespace Packman.Util.Cli.Orders;

internal sealed class OrderDto
{
    public int? Id { get; set; }
    public List<ItemDto>? Items { get; set; }
}

internal sealed class ItemDto
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public DimensionsDto? Dimensions { get; set; }
}

internal sealed class DimensionsDto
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
