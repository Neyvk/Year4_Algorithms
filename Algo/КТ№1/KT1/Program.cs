public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("КТ№1");
    Test("Task 1:(100, 4, 200, 1, 3, 2)", LongestSequence(new[] { 100, 4, 200, 1, 3, 2 }), 4);
    Test("Task 1:(0, 3, 7, 2, 5, 8, 4, 6, 0, 1)", LongestSequence(new[] { 0, 3, 7, 2, 5, 8, 4, 6, 0, 1 }), 9);
    Test("Task 1:(Пустой список)", LongestSequence(Array.Empty<int>()), 0);
        Console.WriteLine("-----------------");
    Test("Task 2:(-1, 0, 1, 2, -1, -4)", ThreeSum(new[] { -1, 0, 1, 2, -1, -4 }), "-1,-1,2|-1,0,1");
    Test("Task 2:(0, 0, 0, 0)", ThreeSum(new[] { 0, 0, 0, 0 }), "0,0,0");
    Test("Task 2:(1, 2, -2, -1)", ThreeSum(new[] { 1, 2, -2, -1 }), "");
        Console.WriteLine("-----------------");
    Test("Task 3:(1, 2, 1)", LongestTwoTypes(new[] { 1, 2, 1 }), 3);
    Test("Task 3:(0, 1, 2, 2)", LongestTwoTypes(new[] { 0, 1, 2, 2 }), 3);
    Test("Task 3:(1, 2, 3, 2, 2)", LongestTwoTypes(new[] { 1, 2, 3, 2, 2 }), 4);
        Console.WriteLine("-----------------");
    Test("Task 4:([1, 1, 1], k = 2)", SubarraysWithSum(new[] { 1, 1, 1 }, 2), 2L);
    Test("Task 4:([1, -1, 0], k = 0)", SubarraysWithSum(new[] { 1, -1, 0 }, 0), 3L);
        Console.WriteLine("-----------------");
    Test("Task 5:(1, 8, 6, 2, 5, 4, 8, 3, 7)", MaxWater(new[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 }), 49L);
    Test("Task 5:(1, 1)", MaxWater(new[] { 1, 1 }), 1L);
        Console.WriteLine("-----------------");
    Test("Task 6:(ADOBECODEBANC, ABC)", MinWindow("ADOBECODEBANC", "ABC"), "BANC");
    Test("Task 6:(a, aa)", MinWindow("a", "aa"), "");
    Test("Task 6:(AAABBC, AABC)", MinWindow("AAABBC", "AABC"), "AABBC");
    }

static int LongestSequence(int[] numbers)
{
    var values = new HashSet<int>(numbers);
    int answer = 0;
    foreach (int value in values)
    {
        if (values.Contains(value - 1)) continue;
        int current = value;
        while (values.Contains(current)) current++;
        answer = Math.Max(answer, current - value);
    }
    return answer;
}

static string ThreeSum(int[] numbers)
{
    Array.Sort(numbers);
    var result = new List<string>();
    for (int i = 0; i < numbers.Length - 2; i++)
    {
        if (i > 0 && numbers[i] == numbers[i - 1]) continue;
        int left = i + 1, right = numbers.Length - 1;
        while (left < right)
        {
            long sum = (long)numbers[i] + numbers[left] + numbers[right];
            if (sum == 0)
            {
                result.Add($"{numbers[i]},{numbers[left]},{numbers[right]}");
                int leftValue = numbers[left], rightValue = numbers[right];
                while (left < right && numbers[left] == leftValue) left++;
                while (left < right && numbers[right] == rightValue) right--;
            }
            else if (sum < 0) left++;
            else right--;
        }
    }
    return string.Join("|", result);
}

static int LongestTwoTypes(int[] items)
{
    var counts = new Dictionary<int, int>();
    int left = 0, answer = 0;
    for (int right = 0; right < items.Length; right++)
    {
        counts[items[right]] = counts.GetValueOrDefault(items[right]) + 1;
        while (counts.Count > 2)
        {
            int value = items[left++];
            counts[value]--;
            if (counts[value] == 0) counts.Remove(value);
        }
        answer = Math.Max(answer, right - left + 1);
    }
    return answer;
}

static long SubarraysWithSum(int[] numbers, long target)
{
    var counts = new Dictionary<long, long> { [0] = 1 };
    long prefix = 0, answer = 0;
    foreach (int number in numbers)
    {
        prefix += number;
        answer += counts.GetValueOrDefault(prefix - target);
        counts[prefix] = counts.GetValueOrDefault(prefix) + 1;
    }
    return answer;
}

static long MaxWater(int[] heights)
{
    int left = 0, right = heights.Length - 1;
    long answer = 0;
    while (left < right)
    {
        answer = Math.Max(answer, (long)(right - left) * Math.Min(heights[left], heights[right]));
        if (heights[left] < heights[right]) left++;
        else right--;
    }
    return answer;
}

static string MinWindow(string source, string target)
{
    var required = new Dictionary<char, int>();
    foreach (char character in target) required[character] = required.GetValueOrDefault(character) + 1;
    var current = new Dictionary<char, int>();
    int missing = target.Length, left = 0, bestStart = 0, bestLength = int.MaxValue;
    for (int right = 0; right < source.Length; right++)
    {
        char character = source[right];
        current[character] = current.GetValueOrDefault(character) + 1;
        if (required.TryGetValue(character, out int needed) && current[character] <= needed) missing--;
        while (missing == 0)
        {
            if (right - left + 1 < bestLength)
            {
                bestLength = right - left + 1;
                bestStart = left;
            }
            char removed = source[left++];
            current[removed]--;
            if (required.TryGetValue(removed, out int requiredCount) && current[removed] < requiredCount) missing++;
        }
    }
    return bestLength == int.MaxValue ? string.Empty : source.Substring(bestStart, bestLength);
}

static void Test<T>(string name, T actual, T expected)
{
    bool passed = EqualityComparer<T>.Default.Equals(actual, expected);
    if (!passed)
    {
        throw new InvalidOperationException($"{name}: ожидалось {expected}, получено {actual}");
    }

    Console.WriteLine($"{name} -> ({actual})");
}

}
