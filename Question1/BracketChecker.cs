namespace Question1;

public static class BracketChecker
{
    public static bool AreBracketsBalanced(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        Stack<char> stack = new();

        Dictionary<char, char> pairs = new()
        {
            [')'] = '(',
            [']'] = '[',
            ['}'] = '{'
        };

        foreach (char current in input)
        {
            if (current is '(' or '[' or '{')
            {
                stack.Push(current);
            }
            else if (pairs.TryGetValue(current, out char expectedOpening))
            {
                if (stack.Count == 0 || stack.Pop() != expectedOpening)
                {
                    return false;
                }
            }
            else
            {
                throw new ArgumentException(
                    "Only (, ), [, ], { and } are allowed.",
                    nameof(input));
            }
        }

        return stack.Count == 0;
    }
}
