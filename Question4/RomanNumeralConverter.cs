// This implementation follows the standard Roman numeral notation
// and supports numbers from 1 to 3999.

using System.Text;

namespace Question4;

public static class RomanNumeralConverter
{
    private static readonly (int Value, string Symbol)[] RomanTable =
    {
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
        (100, "C"),  (90, "XC"),  (50, "L"),  (40, "XL"),
        (10, "X"),   (9, "IX"),   (5, "V"),   (4, "IV"),
        (1, "I")
    };

    public static string IntToRoman(int number)
    {
        if (number is < 1 or > 3999)
        {
            throw new ArgumentOutOfRangeException(
                nameof(number),
                "The supported range is 1-3999.");
        }

        StringBuilder result = new();
        int remaining = number;

        foreach ((int value, string symbol) in RomanTable)
        {
            while (remaining >= value)
            {
                result.Append(symbol);
                remaining -= value;
            }
        }

        return result.ToString();
    }

    public static int RomanToInt(string roman)
    {
        if (string.IsNullOrWhiteSpace(roman))
        {
            throw new ArgumentException(
                "Roman numeral cannot be empty.",
                nameof(roman));
        }

        string normalized = roman.Trim().ToUpperInvariant();

        Dictionary<char, int> values = new()
        {
            ['I'] = 1,
            ['V'] = 5,
            ['X'] = 10,
            ['L'] = 50,
            ['C'] = 100,
            ['D'] = 500,
            ['M'] = 1000
        };

        int total = 0;

        for (int i = 0; i < normalized.Length; i++)
        {
            if (!values.TryGetValue(
                    normalized[i],
                    out int current))
            {
                throw new ArgumentException(
                    $"'{normalized[i]}' is not a Roman symbol.",
                    nameof(roman));
            }

            if (i + 1 < normalized.Length)
            {
                if (!values.TryGetValue(
                        normalized[i + 1],
                        out int next))
                {
                    throw new ArgumentException(
                        $"'{normalized[i + 1]}' is not a Roman symbol.",
                        nameof(roman));
                }

                total += current < next ? -current : current;
            }
            else
            {
                total += current;
            }
        }

        if (total is < 1 or > 3999 ||
            IntToRoman(total) != normalized)
        {
            throw new ArgumentException(
                "The Roman numeral is not in standard form.",
                nameof(roman));
        }

        return total;
    }
}
