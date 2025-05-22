namespace Packman;

internal sealed class Iteration<TItem, TContainer>(
    TContainer container,
    Dimensions containerOrientation,
    Length initialLayerHeight,
    UnpackedItems<TItem> unpackedItems
)
    where TItem : IItem
    where TContainer : IContainer
{
    public TContainer Container { get; } = container;
    public Dimensions ContainerOrientation { get; } = containerOrientation;
    public Length CurrentLayerHeight { get; set; } = initialLayerHeight;
    public Length RemainingPackableHeight { get; set; } = containerOrientation.Height;
    public Dimensions RemainingContainerDimensions =>
        ContainerOrientation with
        {
            Height = RemainingPackableHeight,
        };
    public UnpackedItems<TItem> UnpackedItems { get; } = unpackedItems;
}
