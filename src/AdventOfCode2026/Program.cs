using AdventOfCode2026.Days;

var day = args.Length > 0 && int.TryParse(args[0], out var parsed)
    ? parsed
    : DateTime.Now.Day;

Console.WriteLine($"--- Day {day} ---");

Action run = day switch
{
    1 => Day01.Run,
    _ => () => Console.WriteLine($"Day {day} not implemented yet."),
};

run();
