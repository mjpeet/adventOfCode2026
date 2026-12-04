using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day03Tests
{
    public static TheoryData<string[], long> Part1Cases => new()
    {
        // TODO: replace with the actual sample input(s) and expected value(s) from the puzzle description
        //{ ["sample line 1", "sample line 2"], 0 },
        { ["#####",
            "#####",
            "#####",
            "#####",
            "#####"], 30 },
        { ["#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#",], 5 },

        { ["#..#",
            ".##.",
            ".##.",
            "#..#",], 2 },

        { ["#...#",
            ".....",
            "..#.#",
            ".....",
            "#.#.#",], 2 },

        { ["#...#..",
            ".......",
            "..#...#",
            ".......",
            "#...#..",
            ".......",
            "..#...#",], 2 },

        { [".##..",
            ".##.#",
            ".....",
            "#.##.",
            "..##.",], 2 },

        { ["#...#",
            ".....",
            ".....",
            ".....",
            "#...#",], 1 },

        { [".#..#",
            ".....",
            ".....",
            ".#..#",
            ".....",
            ".....",], 1 },

        { [".....",
            ".##..",
            ".##..",
            ".....",], 1 },

        { ["#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#",], 1 },
    };

    public static TheoryData<string[], long> Part2Cases => new()
    {
        // TODO: replace with the actual sample input(s) and expected value(s) from the puzzle description
        //{ ["sample line 1", "sample line 2"], 0 },

        { ["#...#",
        ".....",
        ".....",
        ".....",
        "#...#"], 1 },

        { [".#...",
        "....#",
        ".....",
        "#....",
        "...#."], 1 },

        { ["..#..",
        ".....",
        "#...#",
        ".....",
        "..#.."], 1 },

        { ["....#..",
        ".......",
        "#......",
        ".......",
        "......#",
        ".......",
        "..#...."], 1 },

        { ["#..#..#",
        ".......",
        ".......",
        "#..#..#",
        ".......",
        ".......",
        "#..#..#"], 6 },

        { ["..#....",
            "....#..",
            ".#....#",
            "...#...",
            "#....#.",
            "..#....",
            "....#.."], 6 },

        { ["#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#"], 5 },

        { ["#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######"], 196 },

    };

    [Theory] //(Skip = "Day03 logic not implemented yet")]
    [MemberData(nameof(Part1Cases))]
    public void Part1_ReturnsExpectedValue(string[] lines, long expected)
    {
        var result = Day03.Part1(lines);

        Assert.Equal(expected, result);
    }

    [Theory(Skip = "Day03 logic not implemented yet")]
    [MemberData(nameof(Part2Cases))]
    public void Part2_ReturnsExpectedValue(string[] lines, long expected)
    {
        var result = Day03.Part2(lines);

        Assert.Equal(expected, result);
    }
}
