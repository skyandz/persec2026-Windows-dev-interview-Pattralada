using Xunit;
using Question1;

namespace Question1.Tests;

public class BracketCheckerTests
{
    [Theory]
    [InlineData("()", true)]
    [InlineData("([]]", false)]
    [InlineData("([{}])", true)]
    [InlineData("[[{}]]]", false)]
    [InlineData(")", false)]
    [InlineData("(]}])", false)]
    [InlineData("([)]", false)]
    [InlineData("{", false)]
    public void AreBracketsBalanced_ExamplesFromQuestion_ReturnExpectedResult(
        string input,
        bool expected)
    {
        bool actual = BracketChecker.AreBracketsBalanced(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void AreBracketsBalanced_EmptyInput_ReturnsTrue()
    {
        bool actual = BracketChecker.AreBracketsBalanced(string.Empty);

        Assert.True(actual);
    }

    [Fact]
    public void AreBracketsBalanced_UnexpectedCharacter_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => BracketChecker.AreBracketsBalanced("(a)"));
    }
}
