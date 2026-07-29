namespace Question3;

public static class AutocompleteService
{
    public static string[] Autocomplete(
        string search,
        IEnumerable<string> items,
        int maxResult)
    {
        ArgumentNullException.ThrowIfNull(search);
        ArgumentNullException.ThrowIfNull(items);

        if (maxResult < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxResult));
        }

        if (search.Length == 0 || maxResult == 0)
        {
            return Array.Empty<string>();
        }

        return items
            .Select((item, originalIndex) =>
            {
                int matchIndex = item.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase);

                return new
                {
                    Item = item,
                    OriginalIndex = originalIndex,
                    MatchIndex = matchIndex,
                    Priority = GetPriority(
                        item,
                        search,
                        matchIndex)
                };
            })
            .Where(result => result.MatchIndex >= 0)
            .OrderBy(result => result.Priority)
            .ThenBy(result => result.MatchIndex)
            .ThenBy(result => result.OriginalIndex)
            .Take(maxResult)
            .Select(result => result.Item)
            .ToArray();
    }

    private static int GetPriority(
        string item,
        string search,
        int matchIndex)
    {
        if (matchIndex < 0)
        {
            return int.MaxValue;
        }

        if (matchIndex == 0)
        {
            return 0;
        }

        bool matchIsAtEnd =
            matchIndex + search.Length == item.Length;

        return matchIsAtEnd ? 2 : 1;
    }
}
