using Packman.Algorithm;
using Shouldly;

namespace Packman.Testing.UnitTests;

public class UtilExtensionsShould
{
    [Fact]
    public void EnumerableExtensions_MinOrDefault_ReturnMinimumValue()
    {
        var numbers = new[] { 5, 2, 8, 1, 9 };
        var comparer = Comparer<int>.Default;

        var result = numbers.MinOrDefault(comparer);

        result.ShouldBe(1);
    }

    [Fact]
    public void EnumerableExtensions_MinOrDefault_ReturnDefaultForEmptySequence()
    {
        var numbers = Array.Empty<int>();
        var comparer = Comparer<int>.Default;

        var result = numbers.MinOrDefault(comparer);

        result.ShouldBe(default(int));
    }

    [Fact]
    public void EnumerableExtensions_MinOrDefault_WorkWithStrings()
    {
        var strings = new[] { "banana", "apple", "cherry" };
        var comparer = StringComparer.Ordinal;

        var result = strings.MinOrDefault(comparer);

        result.ShouldBe("apple");
    }

    [Fact]
    public void EnumerableExtensions_MinOrDefault_ReturnDefaultForEmptyStrings()
    {
        var strings = Array.Empty<string>();
        var comparer = StringComparer.Ordinal;

        var result = strings.MinOrDefault(comparer);

        result.ShouldBeNull();
    }

    [Fact]
    public void EnumerableExtensions_MinOrDefault_WorkWithCustomComparer()
    {
        var items = new[]
        {
            new Item(new Dimensions(10.cm(), 20.cm(), 30.cm())),
            new Item(new Dimensions(5.cm(), 10.cm(), 15.cm())),
            new Item(new Dimensions(15.cm(), 5.cm(), 25.cm())),
        };

        // Compare by width
        var comparer = Comparer<Item>.Create(
            (a, b) => a.Dimensions.Width.CompareTo(b.Dimensions.Width)
        );

        var result = items.MinOrDefault(comparer);

        result.ShouldNotBeNull();
        result!.Dimensions.Width.ShouldBe(5.cm());
    }

    [Theory]
    [InlineData(new[] { 1 }, 1)]
    [InlineData(new[] { 5, 3, 7, 1, 9 }, 1)]
    [InlineData(new[] { -1, -5, -2 }, -5)]
    public void EnumerableExtensions_MinOrDefault_HandleVariousScenarios(int[] input, int expected)
    {
        var comparer = Comparer<int>.Default;
        var result = input.MinOrDefault(comparer);
        result.ShouldBe(expected);
    }
}
