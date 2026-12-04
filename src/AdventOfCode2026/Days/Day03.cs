using AdventOfCode2026.Common;

namespace AdventOfCode2026.Days;

public static class Day03
{
    public static void Run()
    {
        var day = 3;
        var lines = InputReader.ReadLines(day);

        Console.WriteLine($"Part 1: {Part1(lines)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
    }

    public static long Part1(string[] lines)
    {
        var d = -1;
        var column = -1;
        var row = -1;
        var ret = 0;
        // rows
        for(int i= 0; i < lines.Length; i++)
        {
            // columns
            for(int j = 0; j < lines[i].Length; j++)
            {
                if ('#' == lines[i][j])
                {
                    // found first tree, loop to next
                    for(var k = j+1; k < lines[i].Length; k++)
                    {
                        // search the # for the square
                        if('#' == lines[i][k])
                        {
                            
                            var width = k - j;
                            if( i + width < lines.Length)
                            {
                                // checking if row exists
                                if (lines[i + width][j] == '#' && lines[i + width][k] == '#')
                                {
                                    ret++;
                                }
                            }
                        }
                    }
                }
            }
            
        }
        return ret;
    }

    public static long Part2(string[] lines)
    {
        // TODO
        return 0;
    }
}
