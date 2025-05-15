using System;

namespace Packman.Algorithm;

internal sealed class Layer<TItem>
{
    public IReadOnlyList<PackedItem<TItem>> PackedItems { get; }

    public Length Height { get; }
}
