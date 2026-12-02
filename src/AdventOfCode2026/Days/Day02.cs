using AdventOfCode2026.Common;

namespace AdventOfCode2026.Days;

public static class Day02
{
    public static void Run()
    {
        var day = 2;
        var lines = InputReader.ReadLines(day);
        Console.WriteLine($"line: {lines[0]}");

        int prev = 0;
        int wraps = 0;

        foreach(char ch in lines[0])
        {
            var idx = Index(ch);

            if (idx <= prev)
            {
                wraps++;
            }

            prev = idx;

        }

        Console.WriteLine($"--> {prev + 6 * wraps}");

        Console.WriteLine($"Part 2 -->");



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
}
