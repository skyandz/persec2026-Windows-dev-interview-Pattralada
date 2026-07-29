namespace Question6;

public static class TribonacciGenerator
{
    public static long[] Generate(
        IEnumerable<int> seed,
        int count)
    {
        ArgumentNullException.ThrowIfNull(seed);

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Count must be non-negative.");
        }

        List<long> initialValues =
            seed.Select(value => (long)value).ToList();

        if (initialValues.Count > 3)
        {
            throw new ArgumentException(
                "The seed must contain 0-3 values.",
                nameof(seed));
        }

        if (count == 0)
        {
            return Array.Empty<long>();
        }

        List<long> result =
            initialValues.Take(count).ToList();

        // Assumption: an empty seed starts from zero.
        if (result.Count == 0)
        {
            result.Add(0);
        }

        while (result.Count < count)
        {
            long next = 0;
            int startIndex =
                Math.Max(0, result.Count - 3);

            for (int i = startIndex; i < result.Count; i++)
            {
                checked
                {
                    next += result[i];
                }
            }

            result.Add(next);
        }

        return result.ToArray();
    }
}
