public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(73, 74, 75, 71, 69, 72, 76, 73)", DailyTemperatures(new[] { 73, 74, 75, 71, 69, 72, 76, 73 }), "1, 1, 4, 2, 1, 1, 0, 0");
        Console.WriteLine("-----------------");
        PrintMapTest("Task 2", new[] { "S..", ".#T" }, 3);
        Console.WriteLine("-----------------");
        Test("Task 3:(1 -> 2 -> 3 -> 2)", HasCycle(new[] { 0, 2, 3, 2 }, 1), true);
        Console.WriteLine("-----------------");
        Test("Task 4:(110 / 111)", MaxRectangle(new[] { "110", "111" }), 4);
        Console.WriteLine("-----------------");
        Test("Task 5:(S.a / .AT)", KeysPath(new[] { "S.a", ".AT" }), 3);
        Console.WriteLine("-----------------");
        Test("Task 6:(1, 3, 4, 2, 2)", FindDuplicate(new[] { 1, 3, 4, 2, 2 }), 2);
    }

    private static void PrintMapTest(string title, string[] map, int expected)
    {
        int actual = ShortestPath(map);
        Console.WriteLine($"{title}:");
        Console.WriteLine("┌───┬───┬───┐");
        foreach (string row in map) Console.WriteLine($"│ {row[0]} │ {row[1]} │ {row[2]} │");
        Console.WriteLine("└───┴───┴───┘");
        if (actual != expected) throw new InvalidOperationException($"{title}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"Результат -> ({actual})");
    }

    private static string DailyTemperatures(int[] prices)
    {
        var result = new int[prices.Length];
        var stack = new Stack<int>();
        for (int i = 0; i < prices.Length; i++)
        {
            while (stack.Count > 0 && prices[i] > prices[stack.Peek()])
            {
                int index = stack.Pop();
                result[index] = i - index;
            }
            stack.Push(i);
        }
        return string.Join(", ", result);
    }

    private static int ShortestPath(string[] map)
    {
        int n = map.Length, m = map[0].Length;
        var queue = new Queue<(int row, int column)>();
        var distance = new int[n, m];
        for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) distance[i, j] = -1;
        for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) if (map[i][j] == 'S') { queue.Enqueue((i, j)); distance[i, j] = 0; }
        int[] dr = { -1, 1, 0, 0 }, dc = { 0, 0, -1, 1 };
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            for (int z = 0; z < 4; z++)
            {
                int row = current.row + dr[z], column = current.column + dc[z];
                if (row < 0 || row >= n || column < 0 || column >= m || map[row][column] == '#' || distance[row, column] >= 0) continue;
                distance[row, column] = distance[current.row, current.column] + 1;
                queue.Enqueue((row, column));
            }
        }
        for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) if (map[i][j] == 'T') return distance[i, j];
        return -1;
    }

    private static bool HasCycle(int[] next, int start)
    {
        int slow = start, fast = start;
        while (fast != -1 && next[fast] != -1)
        {
            slow = next[slow];
            fast = next[next[fast]];
            if (slow == fast) return true;
        }
        return false;
    }

    private static int MaxRectangle(string[] matrix)
    {
        int columns = matrix[0].Length, answer = 0;
        var heights = new int[columns];
        foreach (string row in matrix)
        {
            for (int i = 0; i < columns; i++) heights[i] = row[i] == '1' ? heights[i] + 1 : 0;
            var stack = new Stack<int>();
            for (int i = 0; i <= columns; i++)
            {
                int height = i == columns ? 0 : heights[i];
                while (stack.Count > 0 && heights[stack.Peek()] > height)
                {
                    int index = stack.Pop();
                    int left = stack.Count == 0 ? 0 : stack.Peek() + 1;
                    answer = Math.Max(answer, heights[index] * (i - left));
                }
                stack.Push(i);
            }
        }
        return answer;
    }

    private static int KeysPath(string[] map)
    {
        var queue = new Queue<(int row, int column, int keys, int steps)>();
        for (int i = 0; i < map.Length; i++) for (int j = 0; j < map[0].Length; j++) if (map[i][j] == 'S') queue.Enqueue((i, j, 0, 0));
        var visited = new HashSet<(int, int, int)>();
        int[] dr = { -1, 1, 0, 0 }, dc = { 0, 0, -1, 1 };
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (map[current.row][current.column] == 'T') return current.steps;
            if (!visited.Add((current.row, current.column, current.keys))) continue;
            int keys = current.keys;
            if (map[current.row][current.column] is >= 'a' and <= 'j') keys |= 1 << (map[current.row][current.column] - 'a');
            for (int z = 0; z < 4; z++)
            {
                int row = current.row + dr[z], column = current.column + dc[z];
                if (row < 0 || row >= map.Length || column < 0 || column >= map[0].Length || map[row][column] == '#') continue;
                char cell = map[row][column];
                if (cell is >= 'A' and <= 'J' && (keys & (1 << (cell - 'A'))) == 0) continue;
                queue.Enqueue((row, column, keys, current.steps + 1));
            }
        }
        return -1;
    }

    private static int FindDuplicate(int[] numbers)
    {
        int slow = numbers[0], fast = numbers[0];
        do { slow = numbers[slow]; fast = numbers[numbers[fast]]; } while (slow != fast);
        slow = numbers[0];
        while (slow != fast) { slow = numbers[slow]; fast = numbers[fast]; }
        return slow;
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}
