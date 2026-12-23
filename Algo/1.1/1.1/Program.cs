using System.Globalization;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var list = new SinglyLinkedList<int>();
        Test("Часть 1:(пустой список, size)", list.Size, 0);
        list.AddFirst(1);
        list.AddFirst(2);
        list.AddFirst(3);
        Test("Часть 1:(addFirst 1, 2, 3)", string.Join(", ", list), "3, 2, 1");
        Test("Часть 1:(contains 2)", list.Contains(2), true);
        list.AddLast(4);
        Test("Часть 1:(addLast 4)", string.Join(", ", list), "3, 2, 1, 4");
        list.RemoveFirst();
        Test("Часть 1:(removeFirst)", string.Join(", ", list), "2, 1, 4");
        TestThrows<InvalidOperationException>("Часть 1:(removeFirst у пустого списка)", () =>
        {
            var empty = new SinglyLinkedList<int>();
            empty.RemoveFirst();
        });

        var stack = new MyStack<int>();
        stack.Push(10);
        stack.Push(20);
        Console.WriteLine("-----------------");
        Test("Часть 2:(push 10, 20; peek)", stack.Peek(), 20);
        Test("Часть 2:(pop)", stack.Pop(), 20);
        Test("Часть 2:(size после pop)", stack.Size, 1);
        Test("Часть 2:(isEmpty)", stack.IsEmpty, false);

        Console.WriteLine("-----------------");
        Test("Часть 3:(обычные скобки)", IsBalanced("(a + b) * [c - d]"), true);
        Test("Часть 3:({[()()]})", IsBalanced("{[()()]}"), true);
        Test("Часть 3:([)]", IsBalanced("([)]"), false);
        Test("Часть 3:((a + b)", IsBalanced("((a + b)"), false);
        Test("Часть 3:(пустая строка)", IsBalanced(""), true);

        Console.WriteLine("-----------------");
        Test("Часть 4:(3 + 4 * 2)", Evaluate("3 + 4 * 2"), 11.0);
        Test("Часть 4:((3 + 4) * 2)", Evaluate("(3 + 4) * 2"), 14.0);
        Test("Часть 4:(10 / 2 - 3)", Evaluate("10 / 2 - 3"), 2.0);
        Test("Часть 4:(2 * (3 + (4 - 1)))", Evaluate("2 * (3 + (4 - 1))"), 12.0);
        TestThrows<ArithmeticException>("Часть 4:(5 / 0)", () => Evaluate("5 / 0"));
    }

    private static bool IsBalanced(string expression)
    {
        var stack = new MyStack<char>();
        var pairs = new Dictionary<char, char> { [')'] = '(', [']'] = '[', ['}'] = '{' };
        foreach (char symbol in expression)
        {
            if (symbol is '(' or '[' or '{') stack.Push(symbol);
            else if (pairs.TryGetValue(symbol, out char opening))
            {
                if (stack.IsEmpty || stack.Pop() != opening) return false;
            }
        }
        return stack.IsEmpty;
    }

    private static double Evaluate(string expression)
    {
        var numbers = new MyStack<double>();
        var operators = new MyStack<char>();
        int index = 0;
        while (index < expression.Length)
        {
            if (char.IsWhiteSpace(expression[index])) { index++; continue; }
            if (char.IsDigit(expression[index]) || expression[index] == '.')
            {
                int start = index;
                while (index < expression.Length && (char.IsDigit(expression[index]) || expression[index] == '.')) index++;
                numbers.Push(double.Parse(expression[start..index], CultureInfo.InvariantCulture));
                continue;
            }
            char symbol = expression[index++];
            if (symbol == '(') operators.Push(symbol);
            else if (symbol == ')')
            {
                while (!operators.IsEmpty && operators.Peek() != '(') ApplyOperation(numbers, operators.Pop());
                if (operators.IsEmpty) throw new FormatException("Неверные скобки");
                operators.Pop();
            }
            else if (symbol is '+' or '-' or '*' or '/')
            {
                while (!operators.IsEmpty && operators.Peek() != '(' && Priority(operators.Peek()) >= Priority(symbol)) ApplyOperation(numbers, operators.Pop());
                operators.Push(symbol);
            }
            else throw new FormatException("Неизвестный символ в выражении");
        }
        while (!operators.IsEmpty)
        {
            if (operators.Peek() == '(') throw new FormatException("Неверные скобки");
            ApplyOperation(numbers, operators.Pop());
        }
        if (numbers.IsEmpty) throw new FormatException("Пустое выражение");
        return numbers.Pop();
    }

    private static int Priority(char symbol) => symbol is '*' or '/' ? 2 : 1;

    private static void ApplyOperation(MyStack<double> numbers, char operation)
    {
        if (numbers.Size < 2) throw new FormatException("Недостаточно чисел");
        double right = numbers.Pop();
        double left = numbers.Pop();
        if (operation == '/' && right == 0) throw new ArithmeticException("Деление на ноль");
        numbers.Push(operation switch
        {
            '+' => left + right,
            '-' => left - right,
            '*' => left * right,
            '/' => left / right,
            _ => throw new FormatException("Неизвестная операция")
        });
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (actual is double actualDouble && expected is double expectedDouble)
        {
            if (Math.Abs(actualDouble - expectedDouble) > 0.000001) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        }
        else if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }

    private static void TestThrows<TException>(string description, Action action) where TException : Exception
    {
        try { action(); }
        catch (TException) { Console.WriteLine($"{description} -> ({typeof(TException).Name})"); return; }
        throw new InvalidOperationException($"{description}: исключение не было выброшено");
    }
}

public sealed class SinglyLinkedList<T> : IEnumerable<T>
{
    private sealed class Node(T value)
    {
        public T Value { get; } = value;
        public Node? Next { get; set; }
    }

    private Node? head;
    private Node? tail;
    public int Size { get; private set; }

    public void AddFirst(T value)
    {
        var node = new Node(value) { Next = head };
        head = node;
        tail ??= node;
        Size++;
    }

    public void AddLast(T value)
    {
        var node = new Node(value);
        if (tail == null) head = tail = node;
        else { tail.Next = node; tail = node; }
        Size++;
    }

    public void RemoveFirst()
    {
        if (head == null) throw new InvalidOperationException("Список пуст");
        head = head.Next;
        Size--;
        if (Size == 0) tail = null;
    }

    public bool Contains(T value)
    {
        return this.Any(item => EqualityComparer<T>.Default.Equals(item, value));
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (Node? node = head; node != null; node = node.Next) yield return node.Value;
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class MyStack<T>
{
    private readonly SinglyLinkedList<T> items = new();
    public int Size => items.Size;
    public bool IsEmpty => Size == 0;

    public void Push(T value) => items.AddFirst(value);

    public T Pop()
    {
        T value = Peek();
        items.RemoveFirst();
        return value;
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        foreach (T value in items) return value;
        throw new InvalidOperationException("Стек пуст");
    }
}
