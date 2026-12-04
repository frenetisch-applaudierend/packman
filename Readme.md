# Packman 3D Container Packing in C#

[![NuGet](https://img.shields.io/nuget/v/Packman.svg)](https://www.nuget.org/packages/Packman)

Packman is an implementation of the 3D bin packing algorithm described by Erhan Baltacıoğlu in their paper "The Distributer's Three-Dimensional Pallet-Packing Problem: A Human Intelligence-Based Heuristic Approach" published in 2001 ([MS thesis, Air Force Institute of Technology](https://apps.dtic.mil/sti/citations/ADA391201)).

## Installation

```shell
dotnet add package Packman
```

Packman supports .NET 10 and later.

## Usage

```csharp
// Create items to pack
var items = new[]
{
    new PackablePosition<Item>(
        new Item(new Dimensions(
        Length.FromCentimeters(10), 
        Length.FromCentimeters(5), 
        Length.FromCentimeters(8))), Quantity: 2),
    new PackablePosition<Item>(new Item(new Dimensions(
        Length.FromCentimeters(15), 
        Length.FromCentimeters(10), 
        Length.FromCentimeters(12))), Quantity: 1)
};

// Create container
var container = new Container(new Dimensions(
    Length.FromCentimeters(100), 
    Length.FromCentimeters(50), 
    Length.FromCentimeters(80)));

// Pack items
var result = Packer.PackOptimal(items, container);

// Access results
Console.WriteLine($"Packed {result.PackedItems.Count} items");
Console.WriteLine($"Unpacked {result.UnpackedPositions.Count} items remaining");

foreach (var packedItem in result.PackedItems)
{
    Console.WriteLine($"Item at location {packedItem.Location} with orientation {packedItem.Orientation}");
}
```

### Packing goals

`PackOptimal`, `PackAll` and `FindFirstFittingContainer` take optional `PackingOptions`. Its `Goal`
trades search time for packing density:

| Goal | Search | Work |
|---|---|---|
| `Speed` | One packing per container orientation and initial layer height | 1× |
| `Balanced` (default) | As `Speed`, then repacks the packings within 2% of the best one with the other alignment | about 1.07× |
| `Quality` | Every packing with both alignments | 2× |
| `Compatibility` | As `Speed`, filling gaps like davidmchapman/3DContainerPacking, best by volume | 1× |

A more thorough goal never packs fewer items than a faster one for the same input. `Balanced`
runs its second pass after the first, so on machines with many cores its wall time grows by more
than its work does.

```csharp
var result = Packer.PackOptimal(
    items,
    container,
    options: new PackingOptions { Goal = PackingGoal.Quality });
```

#### Compatibility with davidmchapman/3DContainerPacking

`Compatibility` packs as many items, and as much volume, as
[davidmchapman/3DContainerPacking](https://github.com/davidmchapman/3DContainerPacking/) does for
the same input, for callers moving from that library who need to keep getting the same amount
packed. It runs Packman's own algorithm with that implementation's rules for filling gaps, and
`PackOptimal` keeps the packing with the largest volume, as it does, unless given another
comparer. Give the container's length, width and height as `Width`, `Height` and `Depth`, and
each item's three dimensions in the same order as before.

The packing itself can still differ, for instance in which of two equally good positions an item
takes. It packs fewer items than `Speed` on most inputs, so it is not a goal for density.

## Other Implementations

There are previous implementations of this algorithm in various languages:
- [C](https://github.com/wknechtel/3d-bin-pack/)
- [JavaScript](https://github.com/keremdemirer/3dbinpackingjs)
- [C#](https://github.com/davidmchapman/3DContainerPacking/)

Both the JavaScript and C# implementation are close to the reference implementation in C and have not been updated significantly in the last few years. This implementation is a complete rewrite based on the algorithm described in the paper, and is intended to be a more modern and efficient implementation.

Notably this implementation outperforms davidmchapman/3DContainerPacking in both execution speed and packing efficiency in most of the reference tests.

## License

Packman is licensed under the [MIT License](https://github.com/frenetisch-applaudierend/packman/blob/main/LICENSE).
