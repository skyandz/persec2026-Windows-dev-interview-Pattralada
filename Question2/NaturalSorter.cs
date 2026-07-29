using System.Text.RegularExpressions;

namespace Question2;

public static class NaturalSorter
{
    public static string[] SortNaturally(IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        return values
            .OrderBy(value => value, NaturalStringComparer.Instance)
            .ToArray();
    }

    private sealed class NaturalStringComparer : IComparer<string>
    {
        public static NaturalStringComparer Instance { get; } = new();

        private static readonly Regex TokenRegex =
            new(@"\d+|\D+", RegexOptions.Compiled);

        public int Compare(string? left, string? right)
        {
            if (ReferenceEquals(left, right)) return 0;
            if (left is null) return -1;
            if (right is null) return 1;

            MatchCollection leftTokens = TokenRegex.Matches(left);
            MatchCollection rightTokens = TokenRegex.Matches(right);
            int tokenCount = Math.Min(leftTokens.Count, rightTokens.Count);

            for (int i = 0; i < tokenCount; i++)
            {
                string leftToken = leftTokens[i].Value;
                string rightToken = rightTokens[i].Value;

                bool leftIsNumber = char.IsDigit(leftToken[0]);
                bool rightIsNumber = char.IsDigit(rightToken[0]);

                int comparison;

                if (leftIsNumber && rightIsNumber)
                {
                    comparison = CompareNumericTokens(leftToken, rightToken);
                }
                else
                {
                    comparison = string.Compare(
                        leftToken,
                        rightToken,
                        StringComparison.OrdinalIgnoreCase);
                }

                if (comparison != 0)
                {
                    return comparison;
                }
            }

            return leftTokens.Count.CompareTo(rightTokens.Count);
        }

        private static int CompareNumericTokens(
            string leftToken,
            string rightToken)
        {
            string normalizedLeft = leftToken.TrimStart('0');
            string normalizedRight = rightToken.TrimStart('0');

            normalizedLeft =
                normalizedLeft.Length == 0 ? "0" : normalizedLeft;

            normalizedRight =
                normalizedRight.Length == 0 ? "0" : normalizedRight;

            int comparison =
                normalizedLeft.Length.CompareTo(normalizedRight.Length);

            if (comparison == 0)
            {
                comparison = string.CompareOrdinal(
                    normalizedLeft,
                    normalizedRight);
            }

            if (comparison == 0)
            {
                comparison =
                    leftToken.Length.CompareTo(rightToken.Length);
            }

            return comparison;
        }
    }
}
