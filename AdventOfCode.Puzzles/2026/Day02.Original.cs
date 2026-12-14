namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 2, CodeType.Original)]
public class Day02Original : IPuzzle
{
	public (string part1, string part2) Solve(PuzzleInput input)
	{
		var total1 = 0;
		var pos = 'r';
		var counts = new int[6];
		var length = 0;
		foreach (var jump in input.Text.Trim())
		{
			length++;
			counts[Index(jump)]++;
			var diff = Index(jump) - Index(pos);
			var distance = diff switch
			{
				> 0 => diff,
				_ => diff + 6,
			};
			total1 += distance;
			pos = jump;
		}

		var point = 0;
		var total2 = 0;
		for (var i = 0; i < length; i++)
		{
			var j = point;
			while (true)
			{
				j = (j + 5) % 6;
				if (counts[j] > 0)
				{
					var diff = j - point;
					var distance = diff switch
					{
						> 0 => diff,
						_ => diff + 6,
					};
					total2 += distance;
					point = j;
					counts[j]--;
					break;
				}
			}
		}

		return (total1.ToString(), total2.ToString());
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
