namespace Packman;

public readonly record struct Dimensions(Length Width, Length Height, Length Depth)
{
    public Dimensions With(Length? width = null, Length? height = null, Length? depth = null)
    {
        return new Dimensions(width ?? Width, height ?? Height, depth ?? Depth);
    }
}
