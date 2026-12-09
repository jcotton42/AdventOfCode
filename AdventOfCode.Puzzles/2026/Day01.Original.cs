namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 01, CodeType.Original)]
public class Day01Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var counts = new Dictionary<int, int>();
		foreach (var line in input.Lines)
		{
			var id = int.Parse(line);
			counts.TryAdd(id, 0);
			counts[id]++;
		}

		var productMost = counts.OrderByDescending(kv => kv.Value).Take(3).Aggregate(1, (x, y) => x * y.Key);
		var productLeast = counts.OrderBy(kv => kv.Value).Take(3).Aggregate(1, (x, y) => x * y.Key);
		return (productMost.ToString(), productLeast.ToString());
	}
}
