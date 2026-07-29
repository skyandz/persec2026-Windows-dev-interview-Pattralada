using Question1;

Console.Write("Enter brackets: ");
string input = Console.ReadLine() ?? string.Empty;

try
{
    bool result = BracketChecker.AreBracketsBalanced(input);
    Console.WriteLine(result.ToString().ToLowerInvariant());
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid input: {ex.Message}");
}
