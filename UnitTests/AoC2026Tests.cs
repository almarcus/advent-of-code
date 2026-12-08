namespace UnitTests;
using AdventOfCode2026;
using Utilities;

public class AoC2026Tests(ITestOutputHelper output)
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

    [Theory]
    [InlineData(@"2026/Inputs/Day2Example.txt", 16)]
    [InlineData(@"2026/Inputs/Day2.txt", 3714)]
    public void Day2Part1Solutions(string filename, int expectedResult)
    {
        var input = Utility.ReadFile(filename);

        var problem = new Day2(new XunitLogger<Day2>(output));
        var actual = problem.SolvePart1(input);
        Assert.Equal(expectedResult, actual);
    }
    
    [Theory]
    [InlineData(@"2026/Inputs/Day2Example.txt", 25)]
    [InlineData(@"2026/Inputs/Day2Example2.txt", 32)]
    [InlineData(@"2026/Inputs/Day2.txt", 6097)]
    public void Day2Part2Solutions(string filename, int expectedResult)
    {
        var input = Utility.ReadFile(filename);

        var problem = new Day2(new XunitLogger<Day2>(output));
        var actual = problem.SolvePart2(input);
        Assert.Equal(expectedResult, actual);
    }    
}
