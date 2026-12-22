string puzzleInput = File.ReadAllText("puzzle_input.txt");
List<KeyValuePair<int, int>> counts = puzzleInput
    .Split("\n", StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .CountBy(i => i)
    .ToList();

IEnumerable<KeyValuePair<int, int>> highestCounts = counts.OrderByDescending(c => c.Value).Take(3);
int mostOftenMultiplied = highestCounts.Aggregate(1, (acc, curr) => acc * curr.Key);

IEnumerable<KeyValuePair<int, int>> lowestCounts = counts.OrderBy(c => c.Value).Take(3);
int leastOftenMultiplied = lowestCounts.Aggregate(1, (acc, curr) => acc * curr.Key);

Console.WriteLine($"Part 1 - Most often multiplied: {mostOftenMultiplied}");
Console.WriteLine($"Part 2 - Least often multiplied: {leastOftenMultiplied}");
