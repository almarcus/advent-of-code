namespace UnitTests;
using AdventOfCode2026;
using Utilities;

public class AoC2026Tests
{
    [Theory]
    [InlineData(@"2026/Inputs/Day1Example.txt", 186276)]
    [InlineData(@"2026/Inputs/Day1.txt", 281965740)]
    public void Day1Part1Solutions(string filename, int expectedResult)
    {
        var input = Utility.ReadFile(filename);

        var problem = new Day1(input);

        var part1 = problem.SolvePart1();
        Assert.Equal(expectedResult, part1);
    }
    
    [Theory]
    [InlineData(@"2026/Inputs/Day1Example.txt", 193050)]
    [InlineData(@"2026/Inputs/Day1.txt", 143638748)]
    public void Day1Part2Solutions(string filename, int expectedResult)
    {
        var input = Utility.ReadFile(filename);

        var problem = new Day1(input);

        var part1 = problem.SolvePart2();
        Assert.Equal(expectedResult, part1);
    }

}
