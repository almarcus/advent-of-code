namespace AdventOfCode2026;

public class Day1(string input)
{
    private readonly List<int> _ids = [.. input.Split(Environment.NewLine).Select(int.Parse)];

    public int SolvePart1() => _ids
        .CountBy(c => c)
        .OrderByDescending(id => id.Value)
        .Take(3)
        .Select(i => i.Key)
        .Aggregate((a, b) => a * b);

    public int SolvePart2() => _ids
        .CountBy(c => c)
        .OrderBy(id => id.Value)
        .Take(3)
        .Select(i => i.Key)
        .Aggregate((a, b) => a * b);
}