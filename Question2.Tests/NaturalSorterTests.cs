using Xunit;
using Question2;

namespace Question2.Tests;

public class NaturalSorterTests
{
    [Fact]
    public void SortNaturally_FirstExample_ReturnsExpectedOrder()
    {
        string[] input = { "TH19", "SG20", "TH2" };
        string[] expected = { "SG20", "TH2", "TH19" };

        string[] actual = NaturalSorter.SortNaturally(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SortNaturally_SecondExample_ReturnsExpectedOrder()
    {
        string[] input =
        {
            "TH10",
            "TH3Netflix",
            "TH1",
            "TH7"
        };

        string[] expected =
        {
            "TH1",
            "TH3Netflix",
            "TH7",
            "TH10"
        };

        string[] actual = NaturalSorter.SortNaturally(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SortNaturally_EmptyArray_ReturnsEmptyArray()
    {
        string[] actual =
            NaturalSorter.SortNaturally(Array.Empty<string>());

        Assert.Empty(actual);
    }

    [Fact]
    public void SortNaturally_NumbersAreComparedByNumericValue()
    {
        string[] input = { "A10", "A2", "A1" };
        string[] expected = { "A1", "A2", "A10" };

        string[] actual = NaturalSorter.SortNaturally(input);

        Assert.Equal(expected, actual);
    }
}
