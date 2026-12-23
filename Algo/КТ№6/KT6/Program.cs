public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(1, 2, 3, 4)", ReverseList(new[] { 1, 2, 3, 4 }), "4, 3, 2, 1");
        Console.WriteLine("-----------------");
        Test("Task 2:(1-2, query 1-3)", Connectivity(3, new[] { (1, 1, 2), (2, 1, 3) }), "NO");
        Console.WriteLine("-----------------");
        Test("Task 3:(1 -> 2, 1 -> 3)", TopologicalSort(3, new[] { (1, 2), (1, 3) }), "1, 2, 3");
        Console.WriteLine("-----------------");
        Test("Task 4:(1, 2, 3, 4; k = 2)", ReverseGroups(new[] { 1, 2, 3, 4 }, 2), "2, 1, 4, 3");
        Console.WriteLine("-----------------");
        Test("Task 5:(1 and 2 different)", ParityChecks(2, new[] { (1, 2, 1) }), "YES");
        Console.WriteLine("-----------------");
        Test("Task 6:(baa, abcd, abca, cab, cad)", AlienOrder(new[] { "baa", "abcd", "abca", "cab", "cad" }, 4), "bdac");
        Test("Task 6:(abc, ab)", AlienOrder(new[] { "abc", "ab" }, 3), "IMPOSSIBLE");
    }

    private static string ReverseList(int[] values)
    {
        ListNode? head = null;
        foreach (int value in values) head = new ListNode(value) { Next = head };
        return string.Join(", ", Enumerate(head));
    }

    private static string Connectivity(int count, (int type, int first, int second)[] operations)
    {
        var parent = Enumerable.Range(0, count + 1).ToArray();
        int Find(int x) { while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; } return x; }
        var answers = new List<string>();
        foreach (var operation in operations)
        {
            if (operation.type == 1) parent[Find(operation.first)] = Find(operation.second);
            else answers.Add(Find(operation.first) == Find(operation.second) ? "YES" : "NO");
        }
        return string.Join(", ", answers);
    }

    private static string TopologicalSort(int count, (int from, int to)[] edges)
    {
        var graph = Enumerable.Range(0, count + 1).Select(_ => new List<int>()).ToArray();
        var degree = new int[count + 1];
        foreach (var edge in edges) { graph[edge.from].Add(edge.to); degree[edge.to]++; }
        var queue = new PriorityQueue<int, int>();
        for (int i = 1; i <= count; i++) if (degree[i] == 0) queue.Enqueue(i, i);
        var result = new List<int>();
        while (queue.Count > 0) { int current = queue.Dequeue(); result.Add(current); foreach (int next in graph[current]) if (--degree[next] == 0) queue.Enqueue(next, next); }
        return result.Count == count ? string.Join(", ", result) : "-1";
    }

    private static string ReverseGroups(int[] values, int size)
    {
        ListNode? head = null;
        ListNode? tail = null;
        foreach (int value in values)
        {
            var node = new ListNode(value);
            if (head == null) head = tail = node;
            else { tail!.Next = node; tail = node; }
        }
        head = ReverseGroups(head, size);
        return string.Join(", ", Enumerate(head));
    }

    private static IEnumerable<int> Enumerate(ListNode? node)
    {
        while (node != null) { yield return node.Value; node = node.Next; }
    }

    private static ListNode? ReverseGroups(ListNode? head, int size)
    {
        var dummy = new ListNode(0) { Next = head };
        ListNode? previousGroup = dummy;
        while (true)
        {
            ListNode? end = previousGroup;
            for (int i = 0; i < size && end != null; i++) end = end.Next;
            if (end == null) break;
            ListNode? groupStart = previousGroup.Next;
            ListNode? nextGroup = end.Next;
            ListNode? previous = nextGroup;
            ListNode? current = groupStart;
            while (current != nextGroup)
            {
                ListNode? next = current!.Next;
                current.Next = previous;
                previous = current;
                current = next;
            }
            previousGroup.Next = end;
            previousGroup = groupStart!;
        }
        return dummy.Next;
    }

    private static string ParityChecks(int count, (int first, int second, int relation)[] checks)
    {
        var parent = Enumerable.Range(0, count + 1).ToArray();
        var parity = new int[count + 1];
        int Find(int x) { if (parent[x] == x) return x; int old = parent[x]; parent[x] = Find(parent[x]); parity[x] ^= parity[old]; return parent[x]; }
        foreach (var check in checks)
        {
            int first = Find(check.first), second = Find(check.second);
            if (first == second && (parity[check.first] ^ parity[check.second]) != check.relation) return "NO";
            if (first != second) { parent[first] = second; parity[first] = parity[check.first] ^ parity[check.second] ^ check.relation; }
        }
        return "YES";
    }

    private static string AlienOrder(string[] words, int alphabetSize)
    {
        var graph = Enumerable.Range(0, alphabetSize).Select(_ => new HashSet<int>()).ToArray();
        var degree = new int[alphabetSize];
        bool impossible = false;
        for (int i = 0; i + 1 < words.Length; i++)
        {
            int position = 0;
            while (position < words[i].Length && position < words[i + 1].Length && words[i][position] == words[i + 1][position]) position++;
            if (position == words[i + 1].Length && words[i].Length > words[i + 1].Length)
            {
                impossible = true;
                break;
            }
            if (position < words[i].Length && position < words[i + 1].Length && graph[words[i][position] - 'a'].Add(words[i + 1][position] - 'a')) degree[words[i + 1][position] - 'a']++;
        }
        if (impossible) return "IMPOSSIBLE";
        var queue = new PriorityQueue<int, int>();
        for (int i = 0; i < alphabetSize; i++) if (degree[i] == 0) queue.Enqueue(i, i);
        var result = "";
        while (queue.Count > 0) { int current = queue.Dequeue(); result += (char)('a' + current); foreach (int next in graph[current]) if (--degree[next] == 0) queue.Enqueue(next, next); }
        return result.Length == alphabetSize ? result : "IMPOSSIBLE";
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}

public sealed class ListNode
{
    public ListNode(int value) => Value = value;
    public int Value { get; }
    public ListNode? Next { get; set; }
}
