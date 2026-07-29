using Xunit;
using Question4;

namespace Question4.Tests;

public class RomanNumeralConverterTests
{
    [Theory]
    [InlineData(1989, "MCMLXXXIX")]
    [InlineData(2000, "MM")]
    [InlineData(68, "LXVIII")]
    [InlineData(109, "CIX")]
    public void IntToRoman_ExamplesFromQuestion_ReturnExpectedRoman(
        int input,
        string expected)
    {
        string actual =
            RomanNumeralConverter.IntToRoman(input);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("MCMLXXXIX", 1989)]
    [InlineData("MM", 2000)]
    [InlineData("LXVIII", 68)]
    [InlineData("CIX", 109)]
    public void RomanToInt_ExamplesFromQuestion_ReturnExpectedInteger(
        string input,
        int expected)
    {
        int actual =
            RomanNumeralConverter.RomanToInt(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IntToRoman_NumberFour_ReturnsIV()
    {
        string actual =
            RomanNumeralConverter.IntToRoman(4);

        Assert.Equal("IV", actual);
    }

    [Fact]
    public void RomanToInt_IV_ReturnsFour()
    {
        int actual =
            RomanNumeralConverter.RomanToInt("IV");

        Assert.Equal(4, actual);
    }

    [Fact]
    public void RomanToInt_LowercaseInput_IsAccepted()
    {
        int actual =
            RomanNumeralConverter.RomanToInt("cix");

        Assert.Equal(109, actual);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4000)]
    public void IntToRoman_NumberOutsideSupportedRange_Throws(
        int input)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RomanNumeralConverter.IntToRoman(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("IIII")]
    [InlineData("ABC")]
    public void RomanToInt_InvalidRoman_ThrowsArgumentException(
        string input)
    {
        Assert.Throws<ArgumentException>(
            () => RomanNumeralConverter.RomanToInt(input));
    }
}
