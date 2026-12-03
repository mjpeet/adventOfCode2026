using AdventOfCode2026.Common;
using System.Text;

namespace AdventOfCode2026.Days;

public static class Day02
{
    public static void Run()
    {
        var day = 2;
        var lines = InputReader.ReadLines(day);
        Console.WriteLine($"line: {lines[0]}");

        Console.WriteLine($"Part 1: {Part1(lines[0])}");
        Console.WriteLine($"Part 2: {Part2(lines[0])}");
    }

    static int Index(char c) => c switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new ArgumentException($"Unexpected colour '{c}'")
    };

    public static long Part1(string line)
    {
        int prev = 0;
        int wraps = 0;
        
        foreach (char ch in line)
        {
            var idx = Index(ch);

            if (idx <= prev)
            {
                wraps++;
            }

            prev = idx;
        }

        return prev + 6 * wraps;
    }

    public static long Part2(string line)
    {
        const string Colours = "roygbv";
        var count = new int[6];
        foreach (char c in line)
        {
            count[Colours.IndexOf(c)]++;
        }

        var sb = new StringBuilder();
        sb.Append('r', count[0]);
        for (int i = 5; i >= 1; i--)
        {
            sb.Append(Colours[i], count[i]);
        }

        var ret = Part1(sb.ToString());

        return ret;
    }
}
