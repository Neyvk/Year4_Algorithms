public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(tree levels 1, 2, 3)", LevelSums(new[] { (1L, 1, 2), (2L, -1, -1), (3L, -1, -1) }), "1|5");
        Console.WriteLine("-----------------");
        Test("Task 2:(1, 1, 2, 2, 2, 3)", TopFrequent(new[] { 1, 1, 2, 2, 2, 3 }, 2), "2, 1");
        Console.WriteLine("-----------------");
        Test("Task 3:(1, 2, 3, 4)", StreamMedian(new[] { 1, 2, 3, 4 }), "1.0, 1.5, 2.0, 2.5");
        Console.WriteLine("-----------------");
        Test("Task 4:(tree 1, 2, 3)", MaxPath(new[] { (1L, 1, 2), (2L, -1, -1), (3L, -1, -1) }), 6L);
        Console.WriteLine("-----------------");
        Test("Task 5:([1, 3], [2, 4], k = 3)", KthPairSum(new[] { 1, 3 }, new[] { 2, 4 }, 3), 5L);
        Console.WriteLine("-----------------");
        Test("Task 6:([1, 3, -1, -3, 5], k = 3)", SlidingMedian(new[] { 1, 3, -1, -3, 5 }, 3), "1.0, -1.0, -1.0");
    }

    private static string LevelSums((long value, int left, int right)[] nodes)
    {
        var result = new List<long>();
        var queue = new Queue<(int index, int level)>();
        queue.Enqueue((0, 0));
        while (queue.Count > 0)
        {
            int level = queue.Peek().level;
            long sum = 0;
            while (queue.Count > 0 && queue.Peek().level == level)
            {
                var current = queue.Dequeue();
                sum += nodes[current.index].value;
                if (nodes[current.index].left >= 0) queue.Enqueue((nodes[current.index].left, level + 1));
                if (nodes[current.index].right >= 0) queue.Enqueue((nodes[current.index].right, level + 1));
            }
            result.Add(sum);
        }
        return string.Join("|", result);
    }

    private static string TopFrequent(int[] numbers, int k)
    {
        return string.Join(", ", numbers.GroupBy(x => x).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).Take(k).Select(x => x.Key));
    }

    private static string StreamMedian(int[] numbers)
    {
        var median = new MedianCollection();
        var result = new List<string>();
        foreach (int number in numbers)
        {
            median.Add(number);
            result.Add(median.Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture));
        }
        return string.Join(", ", result);
    }

    private static long MaxPath((long value, int left, int right)[] nodes)
    {
        long best = long.MinValue;
        long Walk(int index)
        {
            if (index < 0) return 0;
            long left = Math.Max(0, Walk(nodes[index].left));
            long right = Math.Max(0, Walk(nodes[index].right));
            best = Math.Max(best, nodes[index].value + left + right);
            return nodes[index].value + Math.Max(left, right);
        }
        Walk(0);
        return best;
    }

    private static long KthPairSum(int[] first, int[] second, int k)
    {
        Array.Sort(first);
        Array.Sort(second);
        long left = (long)first[0] + second[0];
        long right = (long)first[^1] + second[^1];
        while (left < right)
        {
            long middle = left + (right - left) / 2;
            long count = 0;
            int secondIndex = second.Length - 1;
            foreach (int value in first)
            {
                while (secondIndex >= 0 && (long)value + second[secondIndex] > middle) secondIndex--;
                count += secondIndex + 1L;
            }
            if (count >= k) right = middle;
            else left = middle + 1;
        }
        return left;
    }

    private static string SlidingMedian(int[] numbers, int size)
    {
        var median = new MedianCollection();
        for (int i = 0; i < size; i++) median.Add(numbers[i]);
        var result = new List<string>();
        for (int start = 0; start + size <= numbers.Length; start++)
        {
            result.Add(median.Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture));
            if (start + size < numbers.Length)
            {
                median.Remove(numbers[start]);
                median.Add(numbers[start + size]);
            }
        }
        return string.Join(", ", result);
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}

public sealed class MedianCollection
{
    private readonly SortedSet<long> lowerValues = new();
    private readonly SortedSet<long> upperValues = new();
    private readonly Dictionary<long, int> lowerCounts = new();
    private readonly Dictionary<long, int> upperCounts = new();
    private int lowerSize;
    private int upperSize;

    public double Value => lowerSize == upperSize
        ? (lowerValues.Max + upperValues.Min) / 2.0
        : lowerValues.Max;

    public void Add(long value)
    {
        if (lowerSize == 0 || value <= lowerValues.Max) AddValue(lowerValues, lowerCounts, value, ref lowerSize);
        else AddValue(upperValues, upperCounts, value, ref upperSize);
        Balance();
    }

    public void Remove(long value)
    {
        if (lowerCounts.ContainsKey(value)) RemoveValue(lowerValues, lowerCounts, value, ref lowerSize);
        else RemoveValue(upperValues, upperCounts, value, ref upperSize);
        Balance();
    }

    private void Balance()
    {
        while (lowerSize > upperSize + 1)
        {
            long value = lowerValues.Max;
            RemoveValue(lowerValues, lowerCounts, value, ref lowerSize);
            AddValue(upperValues, upperCounts, value, ref upperSize);
        }
        while (upperSize > lowerSize)
        {
            long value = upperValues.Min;
            RemoveValue(upperValues, upperCounts, value, ref upperSize);
            AddValue(lowerValues, lowerCounts, value, ref lowerSize);
        }
    }

    private static void AddValue(SortedSet<long> values, Dictionary<long, int> counts, long value, ref int size)
    {
        values.Add(value);
        counts[value] = counts.GetValueOrDefault(value) + 1;
        size++;
    }

    private static void RemoveValue(SortedSet<long> values, Dictionary<long, int> counts, long value, ref int size)
    {
        if (--counts[value] == 0)
        {
            counts.Remove(value);
            values.Remove(value);
        }
        size--;
    }
}
