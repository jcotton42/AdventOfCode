namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 01, CodeType.Original)]
public class Day01Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		return (Part1(input), Part2(input));
	}

	private static string Part1(PuzzleInput input)
	{
		var counts = new Dictionary<int, int>();
		foreach (var line in input.Lines)
		{
			var id = int.Parse(line);
			counts.TryAdd(id, 0);
			counts[id]++;
		}

		var product = counts.OrderByDescending(kv => kv.Value).Take(3).Aggregate(1, (x, y) => x * y.Key);
		return product.ToString();
	}

	private static string Part2(PuzzleInput input)
	{
		return "";
	}
}
