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
    public void CollectionExtensions_Project_TransformElements()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5 };
        Func<int, string> projector = x => $"Number: {x}";

        var result = numbers.Project(projector);

        result.Count.ShouldBe(5);
        result.ShouldContain("Number: 1");
        result.ShouldContain("Number: 3");
        result.ShouldContain("Number: 5");
    }

    [Fact]
    public void CollectionExtensions_Project_HandleEmptyCollection()
    {
        var numbers = new List<int>();
        Func<int, string> projector = x => $"Number: {x}";

        var result = numbers.Project(projector);

        result.Count.ShouldBe(0);
        result.ShouldBeEmpty();
    }

    [Fact]
    public void CollectionExtensions_Project_PreserveCount()
    {
        var items = new List<Item>
        {
            new(new Dimensions(10.cm(), 20.cm(), 30.cm())),
            new(new Dimensions(5.cm(), 10.cm(), 15.cm())),
            new(new Dimensions(1.cm(), 2.cm(), 3.cm())),
        };

        var result = items.Project(item => item.Dimensions);

        result.Count.ShouldBe(3);
        result.ShouldContain(new Dimensions(10.cm(), 20.cm(), 30.cm()));
        result.ShouldContain(new Dimensions(5.cm(), 10.cm(), 15.cm()));
        result.ShouldContain(new Dimensions(1.cm(), 2.cm(), 3.cm()));
    }

    [Fact]
    public void CollectionExtensions_Project_BeEnumerable()
    {
        var numbers = new List<int> { 1, 2, 3 };
        var result = numbers.Project(x => x * 2);

        var list = result.ToList();
        list.ShouldContain(2);
        list.ShouldContain(4);
        list.ShouldContain(6);
    }

    [Fact]
    public void CollectionExtensions_Project_SupportMultipleEnumerations()
    {
        var numbers = new List<int> { 1, 2, 3 };
        var result = numbers.Project(x => x * 10);

        // Enumerate multiple times
        var list1 = result.ToList();
        var list2 = result.ToList();

        list1.ShouldBe(list2);
        list1.Count.ShouldBe(3);
        list2.Count.ShouldBe(3);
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
