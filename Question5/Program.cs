using Question5;

Console.Write("Enter a positive integer: ");

if (!long.TryParse(Console.ReadLine(), out long number))
{
    Console.WriteLine("Input must be an integer.");
    return;
}

try
{
    long result =
        DigitSorter.SortDigitsDescending(number);

    Console.WriteLine(result);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}
