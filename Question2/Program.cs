using Question2;

Console.Write("Enter values separated by commas: ");

string[] input = (Console.ReadLine() ?? string.Empty)
    .Split(
        ',',
        StringSplitOptions.TrimEntries |
        StringSplitOptions.RemoveEmptyEntries);

string[] result = NaturalSorter.SortNaturally(input);

Console.WriteLine(
    $"[{string.Join(", ", result.Select(value => $"\"{value}\""))}]");
