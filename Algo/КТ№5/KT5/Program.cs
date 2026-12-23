public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Test("Task 1:(n = 3)", Parentheses(3), "((()))|(()())|(())()|()(())|()()()");
        Console.WriteLine("-----------------");
        Test("Task 2:(cat, car, dog; prefix ca)", PrefixCount(new[] { "cat", "car", "dog" }, "ca"), 2);
        Console.WriteLine("-----------------");
        Test("Task 3:(1, 2, 1, 3, 2, 5)", SingleNumbers(new[] { 1, 2, 1, 3, 2, 5 }), "3, 5");
        Console.WriteLine("-----------------");
        Test("Task 4:(n = 4)", Queens(4), 2);
        Console.WriteLine("-----------------");
        Test("Task 5:(apple, app, apricot; prefix ap; k = 2)", KthWord(new[] { "apple", "app", "apricot" }, "ap", 2), "apple");
        Console.WriteLine("-----------------");
        Test("Task 6:(8, 1, 2, 12)", MaxSubarrayXor(new[] { 8, 1, 2, 12 }), 15);
    }

    private static string Parentheses(int pairs)
    {
        var result = new List<string>();
        void Build(string current, int open, int close)
        {
            if (current.Length == pairs * 2) { result.Add(current); return; }
            if (open < pairs) Build(current + "(", open + 1, close);
            if (close < open) Build(current + ")", open, close + 1);
        }
        Build("", 0, 0);
        return string.Join("|", result);
    }

    private static int PrefixCount(string[] words, string prefix)
    {
        var trie = new WordTrie();
        foreach (string word in words) trie.Add(word);
        return trie.Count(prefix);
    }

    private static string SingleNumbers(int[] numbers)
    {
        var counts = numbers.GroupBy(x => x).Where(x => x.Count() == 1).Select(x => x.Key).Order().ToArray();
        return string.Join(", ", counts);
    }

    private static int Queens(int size)
    {
        int answer = 0;
        void Place(int row, int columns, int diagonals, int reverseDiagonals)
        {
            if (row == size) { answer++; return; }
            for (int column = 0; column < size; column++)
            {
                int diagonal = row - column + size - 1;
                int reverse = row + column;
                if ((columns & (1 << column)) != 0 || (diagonals & (1 << diagonal)) != 0 || (reverseDiagonals & (1 << reverse)) != 0) continue;
                Place(row + 1, columns | (1 << column), diagonals | (1 << diagonal), reverseDiagonals | (1 << reverse));
            }
        }
        Place(0, 0, 0, 0);
        return answer;
    }

    private static string KthWord(string[] words, string prefix, int k)
    {
        var trie = new WordTrie();
        foreach (string word in words) trie.Add(word);
        return trie.Kth(prefix, k);
    }

    private static int MaxSubarrayXor(int[] numbers)
    {
        int prefix = 0, answer = 0;
        var trie = new XorTrie();
        trie.Add(0);
        foreach (int number in numbers)
        {
            prefix ^= number;
            answer = Math.Max(answer, trie.Best(prefix));
            trie.Add(prefix);
        }
        return answer;
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}

public sealed class WordTrie
{
    private sealed class Node
    {
        public readonly Node?[] Children = new Node?[26];
        public int SubtreeWords;
        public bool IsWord;
    }

    private readonly Node root = new();

    public void Add(string word)
    {
        Node current = root;
        current.SubtreeWords++;
        foreach (char symbol in word)
        {
            int index = symbol - 'a';
            current.Children[index] ??= new Node();
            current = current.Children[index]!;
            current.SubtreeWords++;
        }
        current.IsWord = true;
    }

    public int Count(string prefix)
    {
        Node? node = Find(prefix);
        return node?.SubtreeWords ?? 0;
    }

    public bool Remove(string word)
    {
        if (!Contains(word)) return false;
        Remove(root, word, 0);
        return true;
    }

    private bool Remove(Node node, string word, int position)
    {
        node.SubtreeWords--;
        if (position == word.Length)
        {
            node.IsWord = false;
            return node.SubtreeWords == 0;
        }
        int index = word[position] - 'a';
        Node child = node.Children[index]!;
        if (Remove(child, word, position + 1)) node.Children[index] = null;
        return node.SubtreeWords == 0;
    }

    private bool Contains(string word)
    {
        Node? node = Find(word);
        return node?.IsWord == true;
    }

    public string Kth(string prefix, int k)
    {
        Node? node = Find(prefix);
        if (node == null || node.SubtreeWords < k) return "NONE";
        string result = prefix;
        while (true)
        {
            if (node.IsWord)
            {
                if (k == 1) return result;
                k--;
            }
            for (int i = 0; i < 26; i++)
            {
                Node? child = node.Children[i];
                if (child == null || child.SubtreeWords < k) { if (child != null) k -= child.SubtreeWords; continue; }
                result += (char)('a' + i);
                node = child;
                break;
            }
        }
    }

    private Node? Find(string prefix)
    {
        Node current = root;
        foreach (char symbol in prefix)
        {
            current = current.Children[symbol - 'a']!;
            if (current == null) return null;
        }
        return current;
    }
}

public sealed class XorTrie
{
    private sealed class Node
    {
        public Node? Zero;
        public Node? One;
    }

    private readonly Node root = new();

    public void Add(int value)
    {
        Node current = root;
        for (int bit = 30; bit >= 0; bit--)
        {
            bool one = (value & (1 << bit)) != 0;
            if (one) current.One ??= new Node();
            else current.Zero ??= new Node();
            current = one ? current.One! : current.Zero!;
        }
    }

    public int Best(int value)
    {
        Node current = root;
        int result = 0;
        for (int bit = 30; bit >= 0; bit--)
        {
            bool one = (value & (1 << bit)) != 0;
            Node? preferred = one ? current.Zero : current.One;
            if (preferred != null) { result |= 1 << bit; current = preferred; }
            else current = one ? current.One! : current.Zero!;
        }
        return result;
    }
}
