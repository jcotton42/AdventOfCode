namespace AdventOfCode.Puzzles._2025;

[Puzzle(2025, 01, CodeType.Original)]
public class Day01Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		return (Part1(input), Part2(input));
	}

	private static string Part1(PuzzleInput input)
	{
		var position = 50;
		var count = 0;

		foreach (var line in input.Lines)
		{
			var sign = line[0] switch
			{
				'L' => -1,
				'R' => 1,
				_ => throw new InvalidOperationException(),
			};

			var num = sign * int.Parse(line.AsSpan(1..));
			position = (position + num + 100) % 100;
			if (position == 0)
			{
				count++;
			}
		}

		return count.ToString();
	}

	private static string Part2(PuzzleInput input)
	{
		return "";
	}
}
