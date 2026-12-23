public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(1->2 = 4, 2->3 = 5)", Dijkstra(3, new[] { (1, 2, 4L), (2, 3, 5L) }, 1), "0, 4, 9");
        Console.WriteLine("-----------------");
        Test("Task 2:(negative edge)", BellmanFord(3, new[] { (1, 2, 4L), (2, 3, -2L) }, 1), "0, 4, 2");
        Console.WriteLine("-----------------");
        Test("Task 3:(help point 1)", NearestHelp(3, new[] { (1, 2, 3L), (2, 3, 2L) }, new[] { 1 }), "1:0|1:3|1:5");
        Console.WriteLine("-----------------");
        Test("Task 4:(coupon on edge 2 -> 3)", CouponPath(3, new[] { (1, 2, 10L), (2, 3, 10L) }, 1, 3), 15L);
        Console.WriteLine("-----------------");
        Test("Task 5:(negative cycle)", NegativeStatus(3, new[] { (1, 2, 1L), (2, 3, -2L), (3, 2, 0L) }, 1), "0,-,-");
        Console.WriteLine("-----------------");
        Test("Task 6:(at most 2 edges)", LimitedPath(3, new[] { (1, 2, 3L), (2, 3, 4L), (1, 3, 10L) }, 1, 3, 2), "7, 1");
        Test("Task 6:(две равные дороги)", LimitedPath(4, new[] { (1, 2, 1L), (1, 3, 1L), (2, 4, 1L), (3, 4, 1L) }, 1, 4, 2), "2, 2");
    }

    private static string Dijkstra(int count, (int from, int to, long cost)[] edges, int start)
    {
        var graph = BuildGraph(count, edges);
        var distance = Enumerable.Repeat(long.MaxValue / 4, count + 1).ToArray();
        distance[start] = 0;
        var queue = new PriorityQueue<int, long>();
        queue.Enqueue(start, 0);
        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            foreach (var edge in graph[current]) if (distance[edge.to] > distance[current] + edge.cost) { distance[edge.to] = distance[current] + edge.cost; queue.Enqueue(edge.to, distance[edge.to]); }
        }
        return string.Join(", ", distance.Skip(1));
    }

    private static string BellmanFord(int count, (int from, int to, long cost)[] edges, int start)
    {
        var distance = Enumerable.Repeat(long.MaxValue / 4, count + 1).ToArray();
        distance[start] = 0;
        for (int i = 1; i < count; i++) foreach (var edge in edges) if (distance[edge.from] < long.MaxValue / 4) distance[edge.to] = Math.Min(distance[edge.to], distance[edge.from] + edge.cost);
        return string.Join(", ", distance.Skip(1));
    }

    private static string NearestHelp(int count, (int from, int to, long cost)[] edges, int[] helps)
    {
        var graph = Enumerable.Range(0, count + 1).Select(_ => new List<(int to, long cost)>()).ToArray();
        foreach (var edge in edges) { graph[edge.from].Add((edge.to, edge.cost)); graph[edge.to].Add((edge.from, edge.cost)); }
        const long infinity = long.MaxValue / 4;
        var distance = Enumerable.Repeat(infinity, count + 1).ToArray();
        var source = Enumerable.Repeat(-1, count + 1).ToArray();
        var queue = new PriorityQueue<(int vertex, int source), (long distance, int source)>();
        foreach (int help in helps) { distance[help] = 0; source[help] = help; queue.Enqueue((help, help), (0, help)); }
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var edge in graph[current.vertex])
            {
                long candidate = distance[current.vertex] + edge.cost;
                if (candidate < distance[edge.to] || candidate == distance[edge.to] && current.source < source[edge.to])
                {
                    distance[edge.to] = candidate;
                    source[edge.to] = current.source;
                    queue.Enqueue((edge.to, current.source), (candidate, current.source));
                }
            }
        }
        return string.Join("|", Enumerable.Range(1, count).Select(i => distance[i] == infinity ? "-1:-1" : $"{source[i]}:{distance[i]}"));
    }

    private static long CouponPath(int count, (int from, int to, long cost)[] edges, int start, int finish)
    {
        var graph = BuildGraph(count, edges);
        var reverse = Enumerable.Range(0, count + 1).Select(_ => new List<(int, long)>()).ToArray();
        foreach (var edge in edges) reverse[edge.to].Add((edge.from, edge.cost));
        long[] Run(int source, List<(int, long)>[] currentGraph)
        {
            const long infinity = long.MaxValue / 4;
            var distance = Enumerable.Repeat(infinity, count + 1).ToArray();
            distance[source] = 0;
            var queue = new PriorityQueue<int, long>();
            queue.Enqueue(source, 0);
            while (queue.Count > 0)
            {
                int vertex = queue.Dequeue();
                foreach (var edge in currentGraph[vertex]) if (distance[edge.Item1] > distance[vertex] + edge.Item2) { distance[edge.Item1] = distance[vertex] + edge.Item2; queue.Enqueue(edge.Item1, distance[edge.Item1]); }
            }
            return distance;
        }
        long[] fromStart = Run(start, graph);
        long[] toFinish = Run(finish, reverse);
        long answer = fromStart[finish];
        foreach (var edge in edges) if (fromStart[edge.from] < long.MaxValue / 4 && toFinish[edge.to] < long.MaxValue / 4) answer = Math.Min(answer, fromStart[edge.from] + edge.cost / 2 + toFinish[edge.to]);
        return answer;
    }

    private static string NegativeStatus(int count, (int from, int to, long cost)[] edges, int start)
    {
        var distance = Enumerable.Repeat(long.MaxValue / 4, count + 1).ToArray();
        distance[start] = 0;
        for (int i = 1; i < count; i++) foreach (var edge in edges) if (distance[edge.from] < long.MaxValue / 4) distance[edge.to] = Math.Min(distance[edge.to], distance[edge.from] + edge.cost);
        var bad = new bool[count + 1];
        foreach (var edge in edges) if (distance[edge.from] < long.MaxValue / 4 && distance[edge.to] > distance[edge.from] + edge.cost) bad[edge.to] = true;
        for (int i = 0; i < count; i++) foreach (var edge in edges) if (bad[edge.from]) bad[edge.to] = true;
        return string.Join(",", Enumerable.Range(1, count).Select(i => distance[i] >= long.MaxValue / 4 ? "*" : bad[i] ? "-" : distance[i].ToString()));
    }

    private static string LimitedPath(int count, (int from, int to, long cost)[] edges, int start, int finish, int maxEdges)
    {
        const long mod = 1_000_000_007;
        const long infinity = long.MaxValue / 4;
        var distance = Enumerable.Repeat(infinity, count + 1).ToArray();
        var ways = new long[count + 1];
        distance[start] = 0;
        ways[start] = 1;
        for (int step = 0; step < maxEdges; step++)
        {
            var next = (long[])distance.Clone();
            var nextWays = (long[])ways.Clone();
            foreach (var edge in edges) if (distance[edge.from] < infinity)
            {
                long candidate = distance[edge.from] + edge.cost;
                if (candidate < next[edge.to]) { next[edge.to] = candidate; nextWays[edge.to] = ways[edge.from]; }
                else if (candidate == next[edge.to]) nextWays[edge.to] = (nextWays[edge.to] + ways[edge.from]) % mod;
            }
            distance = next;
            ways = nextWays;
        }
        return distance[finish] >= infinity ? "IMPOSSIBLE" : $"{distance[finish]}, {ways[finish]}";
    }

    private static List<(int to, long cost)>[] BuildGraph(int count, (int from, int to, long cost)[] edges)
    {
        var graph = Enumerable.Range(0, count + 1).Select(_ => new List<(int, long)>()).ToArray();
        foreach (var edge in edges) graph[edge.from].Add((edge.to, edge.cost));
        return graph;
    }

    private static long ShortestUndirected(int count, (int from, int to, long cost)[] edges, int start, int finish)
    {
        var graph = BuildGraph(count, edges);
        foreach (var edge in edges) graph[edge.to].Add((edge.from, edge.cost));
        var distance = Enumerable.Repeat(long.MaxValue / 4, count + 1).ToArray();
        distance[start] = 0;
        var queue = new PriorityQueue<int, long>();
        queue.Enqueue(start, 0);
        while (queue.Count > 0) { int current = queue.Dequeue(); foreach (var edge in graph[current]) if (distance[edge.to] > distance[current] + edge.cost) { distance[edge.to] = distance[current] + edge.cost; queue.Enqueue(edge.to, distance[edge.to]); } }
        return distance[finish];
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}
