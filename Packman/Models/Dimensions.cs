namespace Packman;

public readonly record struct Dimensions(Length Width, Length Height, Length Depth)
{
    public int VolumeInMm3 => Width.Millimeters * Height.Millimeters * Depth.Millimeters;

    public Dimensions With(Length? width = null, Length? height = null, Length? depth = null)
    {
        return new Dimensions(width ?? Width, height ?? Height, depth ?? Depth);
    }
}
