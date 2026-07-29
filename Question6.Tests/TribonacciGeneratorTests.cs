using Xunit;
using Question6;

namespace Question6.Tests;

public class TribonacciGeneratorTests
{
    [Fact]
    public void Generate_FirstExample_ReturnsExpectedSequence()
    {
        int[] seed = { 1, 3, 5 };
        long[] expected = { 1, 3, 5, 9, 17 };

        long[] actual =
            TribonacciGenerator.Generate(seed, 5);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Generate_SecondExample_ReturnsOnlySeed()
    {
        int[] seed = { 2, 2, 2 };
        long[] expected = { 2, 2, 2 };

        long[] actual =
            TribonacciGenerator.Generate(seed, 3);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Generate_ThirdExample_ReturnsExpectedSequence()
    {
        int[] seed = { 10, 10, 10 };
        long[] expected = { 10, 10, 10, 30 };

        long[] actual =
            TribonacciGenerator.Generate(seed, 4);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Generate_CountIsZero_ReturnsEmptyArray()
    {
        long[] actual = TribonacciGenerator.Generate(
            new[] { 1, 2, 3 },
            0);

        Assert.Empty(actual);
    }

    [Fact]
    public void Generate_CountLessThanSeedLength_ReturnsRequestedCount()
    {
        int[] seed = { 1, 2, 3 };
        long[] expected = { 1, 2 };

        long[] actual =
            TribonacciGenerator.Generate(seed, 2);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Generate_EmptySeed_ProducesZeros()
    {
        long[] expected = { 0, 0, 0, 0 };

        long[] actual = TribonacciGenerator.Generate(
            Array.Empty<int>(),
            4);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Generate_OneStartingValue_UsesAvailablePreviousValues()
    {
        long[] expected = { 1, 1, 2, 4, 7 };

        long[] actual =
            TribonacciGenerator.Generate(
                new[] { 1 },
                5);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Generate_MoreThanThreeStartingValues_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => TribonacciGenerator.Generate(
                new[] { 1, 2, 3, 4 },
                5));
    }

    [Fact]
    public void Generate_NegativeCount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => TribonacciGenerator.Generate(
                new[] { 1, 2, 3 },
                -1));
    }
}
