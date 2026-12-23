public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(aab)", PalindromeParts("aab"), 2);
        Console.WriteLine("-----------------");
        Test("Task 2:(2 x 2 без стен)", GridPaths(new[] { "..", ".." }), 2L);
        Console.WriteLine("-----------------");
        Test("Task 3:(tree 1-2, 1-3)", IndependentSet(3, new[] { 1L, 2, 3 }, new[] { (1, 2), (1, 3) }), 5L);
        Console.WriteLine("-----------------");
        Test("Task 4:(40, 30, 30, 50)", MergeCost(new[] { 40L, 30, 30, 50 }), 300L);
        Console.WriteLine("-----------------");
        Test("Task 5:(grid 1, -5, 2; k = 1)", BestPath(new[,] { { 1L, -5 }, { 2L, 3 } }, 1), 6L);
        Console.WriteLine("-----------------");
        Test("Task 6:(path 1-2-3, k = 2)", ConnectedPart(3, 2, new[] { 1L, 2, 3 }, new[] { (1, 2), (2, 3) }), 5L);
        Test("Task 6:(star with 4 vertices, k = 4)", ConnectedPart(4, 4, new[] { 1L, 1, 1, 1 }, new[] { (1, 2), (1, 3), (1, 4) }), 4L);
    }

    private static int PalindromeParts(string value)
    {
        var dp = Enumerable.Range(0, value.Length + 1).ToArray();
        for (int end = 1; end <= value.Length; end++) for (int start = 0; start < end; start++) if (value[start..end].SequenceEqual(value[start..end].Reverse())) dp[end] = Math.Min(dp[end], dp[start] + 1);
        return dp[^1];
    }

    private static long GridPaths(string[] grid)
    {
        const long mod = 1_000_000_007;
        var dp = new long[grid[0].Length];
        for (int row = 0; row < grid.Length; row++) for (int column = 0; column < grid[0].Length; column++) if (grid[row][column] == '#') dp[column] = 0; else if (row == 0 && column == 0) dp[column] = 1; else if (column > 0) dp[column] = (dp[column] + dp[column - 1]) % mod;
        return dp[^1];
    }

    private static long IndependentSet(int count, long[] values, (int first, int second)[] edges)
    {
        var graph = Enumerable.Range(0, count + 1).Select(_ => new List<int>()).ToArray();
        foreach (var edge in edges) { graph[edge.first].Add(edge.second); graph[edge.second].Add(edge.first); }
        var parent = new int[count + 1];
        var order = new List<int>();
        var stack = new Stack<int>();
        stack.Push(1);
        parent[1] = -1;
        while (stack.Count > 0)
        {
            int vertex = stack.Pop();
            order.Add(vertex);
            foreach (int next in graph[vertex]) if (next != parent[vertex]) { parent[next] = vertex; stack.Push(next); }
        }
        var take = new long[count + 1];
        var skip = new long[count + 1];
        for (int i = order.Count - 1; i >= 0; i--)
        {
            int vertex = order[i];
            take[vertex] = values[vertex - 1];
            foreach (int child in graph[vertex]) if (child != parent[vertex]) { take[vertex] += skip[child]; skip[vertex] += Math.Max(take[child], skip[child]); }
        }
        return Math.Max(0, Math.Max(take[1], skip[1]));
    }

    private static long MergeCost(long[] values)
    {
        int n = values.Length;
        var prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        var dp = new long[n, n];
        var opt = new int[n, n];
        for (int i = 0; i < n; i++) opt[i, i] = i;
        for (int length = 2; length <= n; length++) for (int left = 0; left + length <= n; left++)
        {
            int right = left + length - 1;
            dp[left, right] = long.MaxValue;
            int from = opt[left, right - 1];
            int to = Math.Min(right - 1, opt[left + 1, right]);
            for (int middle = from; middle <= to; middle++)
            {
                long candidate = dp[left, middle] + dp[middle + 1, right] + prefix[right + 1] - prefix[left];
                if (candidate < dp[left, right]) { dp[left, right] = candidate; opt[left, right] = middle; }
            }
        }
        return n == 1 ? 0 : dp[0, n - 1];
    }

    private static long BestPath(long[,] grid, int screens)
    {
        int n = grid.GetLength(0), m = grid.GetLength(1);
        var dp = new long[n, m, screens + 1];
        for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) for (int k = 0; k <= screens; k++) dp[i, j, k] = long.MinValue / 4;
        dp[0, 0, 0] = grid[0, 0];
        if (grid[0, 0] < 0 && screens > 0) dp[0, 0, 1] = 0;
        for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) for (int used = 0; used <= screens; used++) if (dp[i, j, used] > long.MinValue / 8) { long current = dp[i, j, used]; if (i + 1 < n) Move(i + 1, j, current, used); if (j + 1 < m) Move(i, j + 1, current, used); }
        void Move(int i, int j, long current, int used) { dp[i, j, used] = Math.Max(dp[i, j, used], current + grid[i, j]); if (grid[i, j] < 0 && used < screens) dp[i, j, used + 1] = Math.Max(dp[i, j, used + 1], current); }
        return Enumerable.Range(0, screens + 1).Max(k => dp[n - 1, m - 1, k]);
    }

    private static long ConnectedPart(int count, int size, long[] values, (int first, int second)[] edges)
    {
        var graph = Enumerable.Range(0, count + 1).Select(_ => new List<int>()).ToArray();
        foreach (var edge in edges) { graph[edge.first].Add(edge.second); graph[edge.second].Add(edge.first); }
        var answer = long.MinValue;
        var subtree = new long[count + 1][];

        void Dfs(int vertex, int parent)
        {
            var dp = Enumerable.Repeat(long.MinValue, size + 1).ToArray();
            dp[1] = values[vertex - 1];
            int currentSize = 1;

            foreach (int child in graph[vertex].Where(x => x != parent))
            {
                Dfs(child, vertex);
                var childDp = subtree[child];
                var next = Enumerable.Repeat(long.MinValue, size + 1).ToArray();
                for (int own = 1; own <= currentSize; own++) if (dp[own] != long.MinValue)
                    for (int take = 0; take + own <= size && take < childDp.Length; take++) if (take == 0 || childDp[take] != long.MinValue)
                        next[own + take] = Math.Max(next[own + take], dp[own] + (take == 0 ? 0 : childDp[take]));
                dp = next;
                currentSize = Math.Min(size, currentSize + childDp.Length - 1);
            }

            subtree[vertex] = dp;
            if (dp[size] > answer) answer = dp[size];
        }

        Dfs(1, 0);
        return answer;
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}
