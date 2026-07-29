using Question4;

Console.WriteLine("1. Integer to Roman");
Console.WriteLine("2. Roman to Integer");
Console.Write("Choose: ");

string? choice = Console.ReadLine()?.Trim();

try
{
    if (choice == "1")
    {
        Console.Write("Integer (1-3999): ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Invalid integer.");
            return;
        }

        Console.WriteLine(
            RomanNumeralConverter.IntToRoman(number));
    }
    else if (choice == "2")
    {
        Console.Write("Roman numeral: ");
        string roman = Console.ReadLine() ?? string.Empty;

        Console.WriteLine(
            RomanNumeralConverter.RomanToInt(roman));
    }
    else
    {
        Console.WriteLine("Please choose 1 or 2.");
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid input: {ex.Message}");
}
