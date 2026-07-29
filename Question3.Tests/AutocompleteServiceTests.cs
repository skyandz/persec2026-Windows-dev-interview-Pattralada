using Xunit;
using Question3;

namespace Question3.Tests;

public class AutocompleteServiceTests
{
    private static readonly string[] ExampleItems =
    {
        "Mother",
        "Think",
        "Worthy",
        "Apple",
        "Android"
    };

    [Fact]
    public void Autocomplete_ExampleFromQuestion_ReturnsThinkAndMother()
    {
        string[] expected = { "Think", "Mother" };

        string[] actual = AutocompleteService.Autocomplete(
            "th",
            ExampleItems,
            2);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Autocomplete_IgnoresCharacterCase()
    {
        string[] items =
        {
            "Thailand",
            "mother",
            "PATH"
        };

        string[] expected =
        {
            "Thailand",
            "mother",
            "PATH"
        };

        string[] actual = AutocompleteService.Autocomplete(
            "TH",
            items,
            10);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Autocomplete_MaxResultIsZero_ReturnsEmptyArray()
    {
        string[] actual = AutocompleteService.Autocomplete(
            "th",
            ExampleItems,
            0);

        Assert.Empty(actual);
    }

    [Fact]
    public void Autocomplete_EmptySearch_ReturnsEmptyArray()
    {
        string[] actual = AutocompleteService.Autocomplete(
            string.Empty,
            ExampleItems,
            5);

        Assert.Empty(actual);
    }

    [Fact]
    public void Autocomplete_NoMatchedItem_ReturnsEmptyArray()
    {
        string[] actual = AutocompleteService.Autocomplete(
            "xyz",
            ExampleItems,
            5);

        Assert.Empty(actual);
    }

    [Fact]
    public void Autocomplete_PrioritizesStartThenMiddleThenEnd()
    {
        string[] items =
        {
            "Path",
            "Method",
            "Thailand"
        };

        string[] expected =
        {
            "Thailand",
            "Method",
            "Path"
        };

        string[] actual = AutocompleteService.Autocomplete(
            "th",
            items,
            3);

        Assert.Equal(expected, actual);
    }
}
