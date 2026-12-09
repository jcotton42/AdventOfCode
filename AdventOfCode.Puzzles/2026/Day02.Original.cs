namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 2, CodeType.Original)]
public class Day02Original : IPuzzle
{
	public (string part1, string part2) Solve(PuzzleInput input)
	{
		var total = 0;
		var pos = 'r';
		foreach (var jump in input.Text.Trim())
		{
			var diff = Index(jump) - Index(pos);
			var distance = diff switch
			{
				> 0 => diff,
				_ => diff + 6,
			};
			total += distance;
			pos = jump;
		}

		return (total.ToString(), "");
	}

	private static int Index(char c) => c switch
	{
		'r' => 0,
		'o' => 1,
		'y' => 2,
		'g' => 3,
		'b' => 4,
		'v' => 5,
		_ => throw new ArgumentOutOfRangeException(),
	};
}
