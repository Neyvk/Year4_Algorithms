public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var tree = CreateTree(new[] { 5, 3, 8, 1, 4, 7, 9 });
        Test("In-order:(5, 3, 8, 1, 4, 7, 9)", Format(tree.InOrderTraversal()), "1, 3, 4, 5, 7, 8, 9");
        Console.WriteLine("-----------------");
        Test("Pre-order:(5, 3, 8, 1, 4, 7, 9)", Format(tree.PreOrderTraversal()), "5, 3, 1, 4, 8, 7, 9");
        Console.WriteLine("-----------------");
        Test("Post-order:(5, 3, 8, 1, 4, 7, 9)", Format(tree.PostOrderTraversal()), "1, 4, 3, 7, 9, 8, 5");
        Console.WriteLine("-----------------");
        Test("Contains(7)", tree.Contains(7), true);
        Test("Contains(5)", tree.Contains(5), true);
        Test("Contains(6)", tree.Contains(6), false);
        Test("Contains(10)", tree.Contains(10), false);

        Console.WriteLine("-----------------");
        tree.Remove(1);
        CheckSorted("Remove листа 1", tree);
        Test("После remove(1)", Format(tree.InOrderTraversal()), "3, 4, 5, 7, 8, 9");

        tree.Remove(3);
        CheckSorted("Remove узла с одним потомком 3", tree);
        Test("После remove(3)", Format(tree.InOrderTraversal()), "4, 5, 7, 8, 9");

        var twoChildren = CreateTree(new[] { 5, 3, 8, 1, 4, 7, 9 });
        twoChildren.Remove(8);
        CheckSorted("Remove узла с двумя потомками 8", twoChildren);
        Test("После remove(8)", Format(twoChildren.InOrderTraversal()), "1, 3, 4, 5, 7, 9");

        twoChildren.Insert(5);
        Test("Повторная вставка 5", Format(twoChildren.InOrderTraversal()), "1, 3, 4, 5, 7, 9");
        twoChildren.Remove(100);
        Test("Удаление отсутствующего 100", Format(twoChildren.InOrderTraversal()), "1, 3, 4, 5, 7, 9");
    }

    private static BinarySearchTree CreateTree(IEnumerable<int> values)
    {
        var tree = new BinarySearchTree();
        foreach (int value in values)
        {
            tree.Insert(value);
            CheckSorted("Проверка после insert", tree);
        }
        return tree;
    }

    private static void CheckSorted(string description, BinarySearchTree tree)
    {
        var values = tree.InOrderTraversal();
        for (int i = 1; i < values.Count; i++)
            if (values[i - 1] >= values[i]) throw new InvalidOperationException($"{description}: нарушен порядок BST");
    }

    private static string Format(List<int> values) => string.Join(", ", values);

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}

public sealed class TreeNode
{
    public TreeNode(int value)
    {
        Value = value;
    }

    public int Value { get; set; }
    public TreeNode? Left { get; set; }
    public TreeNode? Right { get; set; }
}

public sealed class BinarySearchTree
{
    private TreeNode? root;

    public void Insert(int value)
    {
        root = Insert(root, value);
    }

    private static TreeNode Insert(TreeNode? node, int value)
    {
        if (node == null) return new TreeNode(value);
        if (value < node.Value) node.Left = Insert(node.Left, value);
        else if (value > node.Value) node.Right = Insert(node.Right, value);
        return node;
    }

    public bool Contains(int value)
    {
        return Contains(root, value);
    }

    private static bool Contains(TreeNode? node, int value)
    {
        if (node == null) return false;
        if (node.Value == value) return true;
        return value < node.Value ? Contains(node.Left, value) : Contains(node.Right, value);
    }

    public void Remove(int value)
    {
        root = Remove(root, value);
    }

    private static TreeNode? Remove(TreeNode? node, int value)
    {
        if (node == null) return null;
        if (value < node.Value) node.Left = Remove(node.Left, value);
        else if (value > node.Value) node.Right = Remove(node.Right, value);
        else
        {
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;
            TreeNode successor = FindMinimum(node.Right);
            node.Value = successor.Value;
            node.Right = Remove(node.Right, successor.Value);
        }
        return node;
    }

    private static TreeNode FindMinimum(TreeNode node)
    {
        while (node.Left != null) node = node.Left;
        return node;
    }

    public List<int> InOrderTraversal()
    {
        var result = new List<int>();
        InOrder(root, result);
        return result;
    }

    public List<int> PreOrderTraversal()
    {
        var result = new List<int>();
        PreOrder(root, result);
        return result;
    }

    public List<int> PostOrderTraversal()
    {
        var result = new List<int>();
        PostOrder(root, result);
        return result;
    }

    private static void InOrder(TreeNode? node, List<int> result)
    {
        if (node == null) return;
        InOrder(node.Left, result);
        result.Add(node.Value);
        InOrder(node.Right, result);
    }

    private static void PreOrder(TreeNode? node, List<int> result)
    {
        if (node == null) return;
        result.Add(node.Value);
        PreOrder(node.Left, result);
        PreOrder(node.Right, result);
    }

    private static void PostOrder(TreeNode? node, List<int> result)
    {
        if (node == null) return;
        PostOrder(node.Left, result);
        PostOrder(node.Right, result);
        result.Add(node.Value);
    }
}
