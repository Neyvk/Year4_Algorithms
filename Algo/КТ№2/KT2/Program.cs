public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(1, 3, 3, 5; target = 3)", LowerBound(new[] { 1, 3, 3, 5 }, 3), 1);
        Console.WriteLine("-----------------");
        Test("Task 2:([2, 4, 6, 8], [1, 2])", RangeSum(new[] { 2, 4, 6, 8 }, 1, 2), 10L);
        Console.WriteLine("-----------------");
        Test("Task 3:([1, 3], [2, 6], [8, 10])", MergeIntervals(new[] { (1, 3), (2, 6), (8, 10) }), "1-6|8-10");
        Console.WriteLine("-----------------");
        Test("Task 4:([1, 2, 3, 1, 1], days = 3)", ShipCapacity(new[] { 1, 2, 3, 1, 1 }, 3), 3L);
        Console.WriteLine("-----------------");
        Test("Task 5:([1, 1, 1], k = 2)", SubarraySum(new[] { 1, 1, 1 }, 2), 2L);
        Console.WriteLine("-----------------");
        Test("Task 6:([0, 30], [5, 10])", MeetingRooms(new[] { (0, 30), (5, 10) }), 2);
    }

    private static int LowerBound(int[] numbers, int target)
    {
        int left = 0, right = numbers.Length;
        while (left < right)
        {
            int middle = (left + right) / 2;
            if (numbers[middle] < target) left = middle + 1;
            else right = middle;
        }
        return left;
    }

    private static long RangeSum(int[] numbers, int left, int right)
    {
        var prefix = new long[numbers.Length + 1];
        for (int i = 0; i < numbers.Length; i++) prefix[i + 1] = prefix[i] + numbers[i];
        return prefix[right + 1] - prefix[left];
    }

    private static string MergeIntervals((int start, int end)[] intervals)
    {
        Array.Sort(intervals, (a, b) => a.start.CompareTo(b.start));
        var result = new List<(int, int)>();
        foreach (var interval in intervals)
        {
            if (result.Count == 0 || interval.start > result[^1].Item2) result.Add(interval);
            else result[^1] = (result[^1].Item1, Math.Max(result[^1].Item2, interval.end));
        }
        return string.Join("|", result.Select(x => $"{x.Item1}-{x.Item2}"));
    }

    private static long ShipCapacity(int[] weights, int days)
    {
        long left = weights.Max(), right = weights.Sum(x => (long)x);
        while (left < right)
        {
            long middle = (left + right) / 2;
            int usedDays = 1;
            long current = 0;
            foreach (int weight in weights)
            {
                if (current + weight > middle)
                {
                    usedDays++;
                    current = 0;
                }
                current += weight;
            }
            if (usedDays <= days) right = middle;
            else left = middle + 1;
        }
        return left;
    }

    private static long SubarraySum(int[] numbers, long target)
    {
        var counts = new Dictionary<long, long> { [0] = 1 };
        long prefix = 0, result = 0;
        foreach (int number in numbers)
        {
            prefix += number;
            result += counts.GetValueOrDefault(prefix - target);
            counts[prefix] = counts.GetValueOrDefault(prefix) + 1;
        }
        return result;
    }

    private static int MeetingRooms((int start, int end)[] meetings)
    {
        var starts = meetings.Select(x => x.start).Order().ToArray();
        var ends = meetings.Select(x => x.end).Order().ToArray();
        int start = 0, end = 0, current = 0, result = 0;
        while (start < starts.Length)
        {
            if (starts[start] < ends[end])
            {
                current++;
                result = Math.Max(result, current);
                start++;
            }
            else
            {
                current--;
                end++;
            }
        }
        return result;
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected))
            throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}
