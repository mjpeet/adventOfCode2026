namespace AdventOfCode2026.Days;

public static class Day01
{
    public static void Run()
    {
        var day = 1;
        var path = Path.Combine(AppContext.BaseDirectory, "Inputs", $"Day{day:D2}.txt");
        var lines = File.ReadLines(path);

        // 1. Count frequencies
        var numFrequency = new Dictionary<int, int>();

        foreach (var line in lines)
        {
            var num = int.Parse(line);
            numFrequency[num] = numFrequency.GetValueOrDefault(num, 0) + 1;
        }

        // 2. Use a Min-Heap of size 3 (Element = number, Priority = frequency)
        var minHeap = new PriorityQueue<int, int>();
        var maxHeap = new PriorityQueue<int, int>();
        foreach(var kvp in numFrequency)
        {
            minHeap.Enqueue(kvp.Key, kvp.Value);
            if(minHeap.Count > 3)
            {
                minHeap.Dequeue();// Removes the number with the lowest frequency
            }

            maxHeap.Enqueue(kvp.Key, -kvp.Value);
            if(maxHeap.Count > 3)
            { 
                maxHeap.Dequeue();// Removes the item with the highest frequency
            }
        }

        var resultMax = new int[minHeap.Count];
        for(int i = resultMax.Length - 1;  i >= 0; i--)
        {
            resultMax[i] = minHeap.Dequeue();
        }

        Console.WriteLine($"3 most common IDs: [{string.Join(", ", resultMax)}] - product: {resultMax[0] * resultMax[1] * resultMax[2]}");

        var resultMin = new int[maxHeap.Count];
        for (int i = resultMin.Length - 1; i >= 0; i--)
        {
            resultMin[i] = maxHeap.Dequeue();
        }

        Console.WriteLine($"3 least common IDs: [{string.Join(", ", resultMin)}] - product: {resultMin[0] * resultMin[1] * resultMin[2]}");

    }
}
