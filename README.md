# Advent of Code 2026

C# solutions, one console app per year.

## Structure

```
src/AdventOfCode2026/
  Program.cs       entry point, dispatches by day number
  Days/DayNN.cs     one static class per day, with Part1/Part2
  Common/           shared helpers (input reading, parsing, etc.)
  Inputs/DayNN.txt  puzzle inputs (gitignored — personal per account)
```

## Running

```
cd src/AdventOfCode2026
dotnet run -- 1      # runs Day 1
dotnet run           # runs today's day
```

## Adding a new day

1. Drop your puzzle input in `Inputs/DayNN.txt`.
2. Add `Days/DayNN.cs` following the `Day01.cs` pattern.
3. Add a case for it in the `switch` in `Program.cs`.
