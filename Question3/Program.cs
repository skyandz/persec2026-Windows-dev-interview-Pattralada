using Question3;

Console.Write("Search: ");
string search = Console.ReadLine() ?? string.Empty;

Console.Write("Items separated by commas: ");
string[] items = (Console.ReadLine() ?? string.Empty)
    .Split(
        ',',
        StringSplitOptions.TrimEntries |
        StringSplitOptions.RemoveEmptyEntries);

Console.Write("Max result: ");

if (!int.TryParse(Console.ReadLine(), out int maxResult) ||
    maxResult < 0)
{
    Console.WriteLine(
        "Max result must be a non-negative integer.");

    return;
}

string[] result =
    AutocompleteService.Autocomplete(search, items, maxResult);

Console.WriteLine(
    $"[{string.Join(", ", result.Select(value => $"\"{value}\""))}]");
