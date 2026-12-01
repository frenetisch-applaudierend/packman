using Shouldly;

namespace Packman.Testing.UnitTests;

public class LengthShould
{
    [Fact]
    public void CreateFromMillimeters()
    {
        var length = Length.FromMillimeters(100);
        length.Millimeters.ShouldBe(100);
    }

    [Fact]
    public void CreateFromCentimeters()
    {
        var length = Length.FromCentimeters(10.5);
        length.Millimeters.ShouldBe(105);
    }

    [Fact]
    public void CreateFromMeters()
    {
        var length = Length.FromMeters(1.5);
        length.Millimeters.ShouldBe(1500);
    }

    [Fact]
    public void ThrowOnNegativeMillimeters()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Length.FromMillimeters(-1));
    }

    [Fact]
    public void AllowZeroLength()
    {
        var length = Length.FromMillimeters(0);
        length.Millimeters.ShouldBe(0);
        Length.Zero.Millimeters.ShouldBe(0);
    }

    [Fact]
    public void CompareCorrectly()
    {
        var shorter = Length.FromMillimeters(50);
        var longer = Length.FromMillimeters(100);

        shorter.CompareTo(longer).ShouldBeLessThan(0);
        longer.CompareTo(shorter).ShouldBeGreaterThan(0);
        shorter.CompareTo(shorter).ShouldBe(0);
    }

    [Fact]
    public void SupportComparisonOperators()
    {
        var shorter = Length.FromMillimeters(50);
        var longer = Length.FromMillimeters(100);
        var equal = Length.FromMillimeters(50);

        (shorter < longer).ShouldBeTrue();
        (longer > shorter).ShouldBeTrue();
        (shorter <= equal).ShouldBeTrue();
        (shorter >= equal).ShouldBeTrue();
        (shorter < equal).ShouldBeFalse();
        (shorter > equal).ShouldBeFalse();
    }

    [Fact]
    public void AddLengths()
    {
        var a = Length.FromMillimeters(50);
        var b = Length.FromMillimeters(30);
        var result = a + b;

        result.Millimeters.ShouldBe(80);
    }

    [Fact]
    public void SubtractLengths()
    {
        var a = Length.FromMillimeters(100);
        var b = Length.FromMillimeters(30);
        var result = a - b;

        result.Millimeters.ShouldBe(70);
    }

    [Fact]
    public void ThrowWhenSubtractingLargerFromSmaller()
    {
        var smaller = Length.FromMillimeters(50);
        var larger = Length.FromMillimeters(100);

        Should.Throw<ArgumentOutOfRangeException>(() => smaller - larger);
    }

    [Fact]
    public void CalculateDifference()
    {
        var a = Length.FromMillimeters(100);
        var b = Length.FromMillimeters(80);

        a.DifferenceTo(b).Millimeters.ShouldBe(20);
        b.DifferenceTo(a).Millimeters.ShouldBe(20);
    }

    [Fact]
    public void FindMinimum()
    {
        var a = Length.FromMillimeters(100);
        var b = Length.FromMillimeters(50);

        Length.Min(a, b).ShouldBe(b);
        Length.Min(b, a).ShouldBe(b);
    }

    [Fact]
    public void FindMaximum()
    {
        var a = Length.FromMillimeters(100);
        var b = Length.FromMillimeters(50);

        Length.Max(a, b).ShouldBe(a);
        Length.Max(b, a).ShouldBe(a);
    }

    [Fact]
    public void FormatToString()
    {
        var length = Length.FromMillimeters(125);
        length.ToString().ShouldBe("125mm");
    }

    [Fact]
    public void HandleZeroDifference()
    {
        var a = Length.FromMillimeters(100);
        var b = Length.FromMillimeters(100);

        a.DifferenceTo(b).ShouldBe(Length.Zero);
    }

    [Fact]
    public void HandleEdgeCasesInMinMax()
    {
        var zero = Length.Zero;
        var positive = Length.FromMillimeters(100);

        Length.Min(zero, positive).ShouldBe(zero);
        Length.Max(zero, positive).ShouldBe(positive);

        // Same lengths
        Length.Min(positive, positive).ShouldBe(positive);
        Length.Max(positive, positive).ShouldBe(positive);
    }

    [Theory]
    [InlineData(0.1, 1)]
    [InlineData(0.9, 9)]
    [InlineData(1.0, 10)]
    [InlineData(10.0, 100)]
    public void HandleCentimeterPrecision(double centimeters, int expectedMillimeters)
    {
        var length = Length.FromCentimeters(centimeters);
        length.Millimeters.ShouldBe(expectedMillimeters);
    }

    [Theory]
    [InlineData(0.001, 1)]
    [InlineData(0.999, 999)]
    [InlineData(1.0, 1000)]
    [InlineData(2.5, 2500)]
    public void HandleMeterPrecision(double meters, int expectedMillimeters)
    {
        var length = Length.FromMeters(meters);
        length.Millimeters.ShouldBe(expectedMillimeters);
    }

    [Theory]
    [InlineData(0.15, 2)] // rounds up rather than truncating to 1
    [InlineData(0.14, 1)]
    [InlineData(0.25, 3)]
    [InlineData(12.34, 123)]
    [InlineData(12.36, 124)]
    public void RoundCentimetersToNearestMillimeter(double centimeters, int expectedMillimeters)
    {
        var length = Length.FromCentimeters(centimeters);
        length.Millimeters.ShouldBe(expectedMillimeters);
    }

    [Theory]
    [InlineData(1.001, 1001)] // rounds up rather than truncating to 1000
    [InlineData(1.0004, 1000)]
    [InlineData(1.0006, 1001)]
    [InlineData(0.9999, 1000)]
    public void RoundMetersToNearestMillimeter(double meters, int expectedMillimeters)
    {
        var length = Length.FromMeters(meters);
        length.Millimeters.ShouldBe(expectedMillimeters);
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(-0.04)] // rounds to 0mm, but is still a negative length
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MaxValue)]
    [InlineData(214748364.8)] // int.MaxValue + 1 millimeters, would saturate at int.MaxValue
    public void ThrowOnInvalidCentimeters(double centimeters)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Length.FromCentimeters(centimeters));
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(-0.0004)] // rounds to 0mm, but is still a negative length
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MaxValue)]
    [InlineData(2147483.648)] // int.MaxValue + 1 millimeters, would saturate at int.MaxValue
    public void ThrowOnInvalidMeters(double meters)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Length.FromMeters(meters));
    }

    [Fact]
    public void AcceptNegativeZeroAsZero()
    {
        Length.FromCentimeters(-0.0).ShouldBe(Length.Zero);
        Length.FromMeters(-0.0).ShouldBe(Length.Zero);
    }

    [Fact]
    public void AcceptTheLargestRepresentableLength()
    {
        Length.FromCentimeters(214748364.7).Millimeters.ShouldBe(int.MaxValue);
        Length.FromMeters(2147483.647).Millimeters.ShouldBe(int.MaxValue);
    }
}
