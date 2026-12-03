# Advent of Code 2026

https://adventofcode.com/2026

## Structure

```
src/AdventOfCode2026/
  Program.cs       entry point, dispatches by day number
  Days/DayNN.cs     one static class per day, with Part1/Part2
  Common/           shared helpers (input reading, parsing, etc.)
  Inputs/DayNN.txt  puzzle inputs (gitignored — personal per account)
src/AdventOfCode2026.Tests/
  DayNNTests.cs     unit tests for each day's Part1/Part2, against sample input
```

## Running

```
cd src/AdventOfCode2026
dotnet run -- 1      # runs Day 1
dotnet run           # runs today's day
```

## Testing

```
cd src/AdventOfCode2026.Tests
dotnet test
```

Each day's `Part1`/`Part2` are static functions taking `string[] lines` and returning the answer, so they can be tested directly with the sample input from the puzzle description, without touching file I/O.

## Adding a new day

1. Drop your puzzle input in `Inputs/DayNN.txt`.
2. Add `Days/DayNN.cs` following the `Day01.cs` pattern.
3. Add a case for it in the `switch` in `Program.cs`.
4. Add `DayNNTests.cs` in the test project with the sample input from the puzzle description.
