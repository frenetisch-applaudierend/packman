namespace Packman;

public readonly record struct Dimensions(Length Width, Length Height, Length Depth)
{
    public int VolumeInMm3 => Width.Millimeters * Height.Millimeters * Depth.Millimeters;
}
