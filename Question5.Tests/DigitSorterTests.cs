using Xunit;
using Question5;

namespace Question5.Tests;

public class DigitSorterTests
{
    [Theory]
    [InlineData(3008, 8300)]
    [InlineData(1989, 9981)]
    [InlineData(2679, 9762)]
    [InlineData(9163, 9631)]
    public void SortDigitsDescending_ExamplesFromQuestion_ReturnExpectedResult(
        long input,
        long expected)
    {
        long actual =
            DigitSorter.SortDigitsDescending(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SortDigitsDescending_SingleDigit_ReturnsSameDigit()
    {
        long actual =
            DigitSorter.SortDigitsDescending(7);

        Assert.Equal(7, actual);
    }

    [Fact]
    public void SortDigitsDescending_RepeatedDigits_KeepsAllDigits()
    {
        long actual =
            DigitSorter.SortDigitsDescending(1221);

        Assert.Equal(2211, actual);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-123)]
    public void SortDigitsDescending_NotPositive_Throws(
        long input)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DigitSorter.SortDigitsDescending(input));
    }
}
