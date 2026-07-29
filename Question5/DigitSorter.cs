namespace Question5;

public static class DigitSorter
{
    public static long SortDigitsDescending(long number)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(number),
                "Number must be positive.");
        }

        string sortedDigits = new(
            number
                .ToString()
                .OrderByDescending(digit => digit)
                .ToArray());

        return long.Parse(sortedDigits);
    }
}
