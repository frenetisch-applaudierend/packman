using BenchmarkDotNet.Attributes;

namespace Packman.Benchmarks;

[MemoryDiagnoser]
[SimpleJob]
public class PackerBenchmark
{
    private Container _container = null!;
    private IReadOnlyCollection<PackablePosition<Item>> _positions = null!;

    [GlobalSetup]
    public void Setup()
    {
        // Container: 587x233x220 mm
        _container = new Container(
            new Dimensions(
                Length.FromMillimeters(587),
                Length.FromMillimeters(233),
                Length.FromMillimeters(220)
            )
        );

        // Items from first test case
        _positions =
        [
            new PackablePosition<Item>(
                new Item(
                    new Dimensions(
                        Length.FromMillimeters(108),
                        Length.FromMillimeters(76),
                        Length.FromMillimeters(30)
                    )
                ),
                40
            ),
            new PackablePosition<Item>(
                new Item(
                    new Dimensions(
                        Length.FromMillimeters(110),
                        Length.FromMillimeters(43),
                        Length.FromMillimeters(25)
                    )
                ),
                33
            ),
            new PackablePosition<Item>(
                new Item(
                    new Dimensions(
                        Length.FromMillimeters(92),
                        Length.FromMillimeters(81),
                        Length.FromMillimeters(55)
                    )
                ),
                39
            ),
        ];
    }

    [Benchmark]
    public object PackOptimal()
    {
        var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(10)).Token;

        return Packer.PackOptimal(_positions, _container, cancellationToken: cancellationToken);
    }
}
