namespace AdventOfCode2026.Common;

public static class InputReader
{
    public static string ReadRaw(int day)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Inputs", $"Day{day:D2}.txt");
        if (!File.Exists(path))
        {
            path = Path.Combine(FindProjectRoot(), "Inputs", $"Day{day:D2}.txt");
        }

        return File.ReadAllText(path);
    }

    public static string[] ReadLines(int day) =>
        ReadRaw(day).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');

    private static string FindProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !dir.GetFiles("*.csproj").Any())
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? AppContext.BaseDirectory;
    }
}
