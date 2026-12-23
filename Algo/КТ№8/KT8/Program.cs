public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(10, 30, 20)", PlatformCost(new[] { 10L, 30, 20 }), 10L);
        Console.WriteLine("-----------------");
        Test("Task 2:(weights 2, 3; W = 3)", Knapsack(new[] { (2, 10L), (3, 12L) }, 3), 12L);
        Console.WriteLine("-----------------");
        Test("Task 3:(abcde, ace)", CommonSubsequence("abcde", "ace"), 3);
        Console.WriteLine("-----------------");
        Test("Task 4:(weights 2, 3; C = 7)", UnlimitedCargo(new[] { (2, 5L), (3, 7L) }, 7), "17, 3");
        Console.WriteLine("-----------------");
        Test("Task 5:(3, 1, 2, 4)", IncreasingSubsequence(new[] { 3, 1, 2, 4 }), "3, 1");
        Test("Task 5:(1, 3, 5, 4, 7)", IncreasingSubsequence(new[] { 1, 3, 5, 4, 7 }), "4, 2");
        Console.WriteLine("-----------------");
        Test("Task 6:(ab, bc)", ShortestCommonSupersequence("ab", "bc"), "abc");
    }

    private static long PlatformCost(long[] heights)
    {
        var dp = new long[heights.Length];
        for (int i = 1; i < heights.Length; i++)
        {
            dp[i] = dp[i - 1] + Math.Abs(heights[i] - heights[i - 1]);
            if (i > 1) dp[i] = Math.Min(dp[i], dp[i - 2] + Math.Abs(heights[i] - heights[i - 2]));
        }
        return dp[^1];
    }

    private static long Knapsack((int weight, long value)[] items, int capacity)
    {
        var dp = new long[capacity + 1];
        foreach (var item in items) for (int weight = capacity; weight >= item.weight; weight--) dp[weight] = Math.Max(dp[weight], dp[weight - item.weight] + item.value);
        return dp[capacity];
    }

    private static int CommonSubsequence(string first, string second)
    {
        var dp = new int[second.Length + 1];
        foreach (char character in first)
        {
            var next = new int[second.Length + 1];
            for (int j = 1; j <= second.Length; j++) next[j] = character == second[j - 1] ? dp[j - 1] + 1 : Math.Max(dp[j], next[j - 1]);
            dp = next;
        }
        return dp[^1];
    }

    private static string UnlimitedCargo((int weight, long profit)[] items, int capacity)
    {
        var profit = Enumerable.Repeat(long.MinValue, capacity + 1).ToArray();
        var count = new int[capacity + 1];
        profit[0] = 0;
        for (int weight = 1; weight <= capacity; weight++) foreach (var item in items) if (weight >= item.weight && profit[weight - item.weight] != long.MinValue)
        {
            long value = profit[weight - item.weight] + item.profit;
            int amount = count[weight - item.weight] + 1;
            if (value > profit[weight] || value == profit[weight] && amount < count[weight]) { profit[weight] = value; count[weight] = amount; }
        }
        return $"{profit[capacity]}, {count[capacity]}";
    }

    private static string IncreasingSubsequence(int[] values)
    {
        const long mod = 1_000_000_007;
        var sorted = values.Distinct().Order().ToArray();
        var lengths = new int[sorted.Length + 1];
        var counts = new long[sorted.Length + 1];
        int bestLength = 0;
        long bestCount = 0;

        int QueryLength(int index)
        {
            int result = 0;
            while (index > 0) { result = Math.Max(result, lengths[index]); index -= index & -index; }
            return result;
        }

        long QueryCount(int index, int requiredLength)
        {
            long result = 0;
            while (index > 0)
            {
                if (lengths[index] == requiredLength) result = (result + counts[index]) % mod;
                index -= index & -index;
            }
            return result;
        }

        void Update(int index, int length, long count)
        {
            while (index < lengths.Length)
            {
                if (length > lengths[index]) { lengths[index] = length; counts[index] = count; }
                else if (length == lengths[index]) counts[index] = (counts[index] + count) % mod;
                index += index & -index;
            }
        }

        foreach (int value in values)
        {
            int rank = Array.BinarySearch(sorted, value) + 1;
            int previousLength = QueryLength(rank - 1);
            long previousCount = previousLength == 0 ? 1 : QueryCount(rank - 1, previousLength);
            int currentLength = previousLength + 1;
            Update(rank, currentLength, previousCount);
            if (currentLength > bestLength) { bestLength = currentLength; bestCount = previousCount; }
            else if (currentLength == bestLength) bestCount = (bestCount + previousCount) % mod;
        }

        return $"{bestLength}, {bestCount}";
    }

    private static string ShortestCommonSupersequence(string first, string second)
    {
        var dp = new string[first.Length + 1, second.Length + 1];
        for (int i = first.Length; i >= 0; i--) for (int j = second.Length; j >= 0; j--) dp[i, j] = i == first.Length ? second[j..] : j == second.Length ? first[i..] : first[i] == second[j] ? first[i] + dp[i + 1, j + 1] : Choose(first[i] + dp[i + 1, j], second[j] + dp[i, j + 1]);
        return dp[0, 0];

        static string Choose(string first, string second) => first.Length < second.Length || first.Length == second.Length && string.CompareOrdinal(first, second) < 0 ? first : second;
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}
