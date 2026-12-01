using AdventOfCode2026.Days;

var day = args.Length > 0 && int.TryParse(args[0], out var parsed)
    ? parsed
    : DateTime.Now.Day;

Console.WriteLine($"--- Day {day} ---");

Action run = day switch
{
    1 => Day01.Run,
    2 => Day02.Run,
    3 => Day03.Run,
    4 => Day04.Run,
    5 => Day05.Run,
    6 => Day06.Run,
    7 => Day07.Run,
    8 => Day08.Run,
    _ => () => Console.WriteLine($"Day {day} not implemented yet."),
};

run();
