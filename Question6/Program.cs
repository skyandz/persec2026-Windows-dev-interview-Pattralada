using Question6;

Console.Write(
    "Enter 0-3 starting values separated by commas " +
    "(blank is allowed): ");

string input = Console.ReadLine() ?? string.Empty;

int[] seed;

try
{
    seed = ParseSeed(input);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid input: {ex.Message}");
    return;
}

Console.Write("Enter the required result count: ");

if (!int.TryParse(Console.ReadLine(), out int count) ||
    count < 0)
{
    Console.WriteLine(
        "Count must be a non-negative integer.");

    return;
}

try
{
    long[] result =
        TribonacciGenerator.Generate(seed, count);

    Console.WriteLine($"[{string.Join(", ", result)}]");
}
catch (Exception ex)
    when (ex is ArgumentException or OverflowException)
{
    Console.WriteLine($"Error: {ex.Message}");
}

static int[] ParseSeed(string input)
{
    if (string.IsNullOrWhiteSpace(input))
    {
        return Array.Empty<int>();
    }

    string[] parts = input.Split(
        ',',
        StringSplitOptions.TrimEntries |
        StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length > 3)
    {
        throw new ArgumentException(
            "The seed must contain no more than 3 values.");
    }

    int[] result = new int[parts.Length];

    for (int i = 0; i < parts.Length; i++)
    {
        if (!int.TryParse(parts[i], out result[i]))
        {
            throw new ArgumentException(
                $"'{parts[i]}' is not an integer.");
        }
    }

    return result;
}
