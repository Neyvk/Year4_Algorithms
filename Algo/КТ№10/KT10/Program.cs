public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:([1, 3], [2, 4], [3, 5])", MaxRequests(new[] { (1, 3), (2, 4), (3, 5) }), 2);
        Console.WriteLine("-----------------");
        Test("Task 2:(PUSH 3, PUSH 1, MIN, MAX)", StackCommands(new[] { "PUSH 3", "PUSH 1", "MIN", "MAX" }), "1, 3");
        Console.WriteLine("-----------------");
        Test("Task 3:(3, 1, 2; k = 2)", KthValue(new[] { 3, 1, 2 }, 2), 2);
        Console.WriteLine("-----------------");
        Test("Task 4:(deadlines 1, 2; profits 10, 20)", JobProfit(new[] { (1, 10L), (2, 20L) }), 30L);
        Console.WriteLine("-----------------");
        Test("Task 5:(capacity 2)", LfuCacheDemo(), "10,-1,30");
        Console.WriteLine("-----------------");
        Test("Task 6:((3, 4), (0, 0), k = 2)", ClosestPoints(new[] { (3L, 4L), (0L, 0L), (1L, 1L) }, 2), "0,0,2|1,1,3");
    }

    private static int MaxRequests((int start, int end)[] requests)
    {
        Array.Sort(requests, (a, b) => a.end.CompareTo(b.end));
        int lastEnd = int.MinValue, answer = 0;
        foreach (var request in requests) if (request.start >= lastEnd) { answer++; lastEnd = request.end; }
        return answer;
    }

    private static string StackCommands(string[] commands)
    {
        var stack = new Stack<(int value, int min, int max)>();
        var output = new List<int>();
        foreach (string command in commands)
        {
            var parts = command.Split(' ');
            if (parts[0] == "PUSH") { int value = int.Parse(parts[1]); stack.Push((value, stack.Count == 0 ? value : Math.Min(value, stack.Peek().min), stack.Count == 0 ? value : Math.Max(value, stack.Peek().max))); }
            else if (parts[0] == "MIN") output.Add(stack.Peek().min);
            else if (parts[0] == "MAX") output.Add(stack.Peek().max);
            else stack.Pop();
        }
        return string.Join(", ", output);
    }

    private static int KthValue(int[] values, int k)
    {
        QuickSelect(values, k - 1, Comparer<int>.Default.Compare);
        return values[k - 1];
    }

    private static long JobProfit((int deadline, long profit)[] jobs)
    {
        Array.Sort(jobs, (a, b) => a.deadline.CompareTo(b.deadline));
        var selected = new PriorityQueue<long, long>();
        long result = 0;
        foreach (var job in jobs) { selected.Enqueue(job.profit, job.profit); result += job.profit; if (selected.Count > job.deadline) result -= selected.Dequeue(); }
        return result;
    }

    private static string LfuCacheDemo()
    {
        var cache = new LfuCache(2);
        cache.Put(1, 10);
        cache.Put(2, 20);
        int first = cache.Get(1);
        cache.Put(3, 30);
        int removed = cache.Get(2);
        int last = cache.Get(3);
        return $"{first},{removed},{last}";
    }

    private static string ClosestPoints((long x, long y)[] points, int count)
    {
        var values = points.Select((point, index) => (point.x, point.y, id: index + 1, distance: point.x * point.x + point.y * point.y)).ToArray();
        Comparison<(long x, long y, int id, long distance)> comparison = (first, second) =>
            first.distance != second.distance ? first.distance.CompareTo(second.distance) :
            first.x != second.x ? first.x.CompareTo(second.x) :
            first.y != second.y ? first.y.CompareTo(second.y) : first.id.CompareTo(second.id);
        QuickSelect(values, count - 1, comparison);
        Array.Sort(values, 0, count, Comparer<(long x, long y, int id, long distance)>.Create(comparison));
        return string.Join("|", values.Take(count).Select(x => $"{x.x},{x.y},{x.id}"));
    }

    private static void QuickSelect<T>(T[] values, int target, Comparison<T> comparison)
    {
        int left = 0, right = values.Length - 1;
        while (left < right)
        {
            int pivot = Partition(values, left, right, comparison);
            if (pivot == target) return;
            if (pivot < target) left = pivot + 1;
            else right = pivot - 1;
        }
    }

    private static int Partition<T>(T[] values, int left, int right, Comparison<T> comparison)
    {
        T pivot = values[right];
        int smaller = left;
        for (int i = left; i < right; i++) if (comparison(values[i], pivot) <= 0) (values[smaller++], values[i]) = (values[i], values[smaller]);
        (values[smaller], values[right]) = (values[right], values[smaller]);
        return smaller;
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}

public sealed class LfuCache
{
    private readonly int capacity;
    private int time;
    private readonly Dictionary<int, (int value, int frequency, int lastUse)> values = new();

    public LfuCache(int capacity)
    {
        this.capacity = capacity;
    }

    public int Get(int key)
    {
        if (!values.TryGetValue(key, out var item)) return -1;
        values[key] = (item.value, item.frequency + 1, ++time);
        return item.value;
    }

    public void Put(int key, int value)
    {
        if (values.ContainsKey(key))
        {
            var item = values[key];
            values[key] = (value, item.frequency + 1, ++time);
            return;
        }

        if (values.Count == capacity)
        {
            int removeKey = values.OrderBy(x => x.Value.frequency).ThenBy(x => x.Value.lastUse).First().Key;
            values.Remove(removeKey);
        }

        values[key] = (value, 1, ++time);
    }
}
