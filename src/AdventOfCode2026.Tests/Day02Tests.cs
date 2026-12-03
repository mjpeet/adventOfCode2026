using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day02Tests
{
    [Theory]
    [InlineData("obbvb", 16)] 
    [InlineData("roygbv", 11)] 
    [InlineData("vbgyor", 30)] 
    [InlineData("vvvvvv", 35)] 
    public void Part1_ReturnsExpectedValue(string input, long expected)
    {
        var result = Day02.Part1(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("rybryb", 32)] 
    [InlineData("vrvbvg", 33)] 
    [InlineData("groovyyoyo", 55)] 
    [InlineData("roygbvroygbvroygbv", 103)] 
    public void Part2_ReturnsExpectedValue(string input, long expected)
    {
        var result = Day02.Part2(input);

        Assert.Equal(expected, result);
    }
}
