public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("------------------------------");
        CheckSorting("Task 1:(пустой массив)", Array.Empty<int>(), MergeSort);
        CheckSorting("Task 1:(5)", new[] { 5 }, MergeSort);
        CheckSorting("Task 1:(3, 1, 2)", new[] { 3, 1, 2 }, MergeSort);
        CheckSorting("Task 1:(5, 4, 3, 2, 1)", new[] { 5, 4, 3, 2, 1 }, MergeSort);
        CheckSorting("Task 1:(2, 2, 1, 1, 3)", new[] { 2, 2, 1, 1, 3 }, MergeSort);

        Console.WriteLine("------------------------------");
        CheckSorting("Task 2:(пустой массив)", Array.Empty<int>(), QuickSort);
        CheckSorting("Task 2:(5)", new[] { 5 }, QuickSort);
        CheckSorting("Task 2:(3, 1, 2)", new[] { 3, 1, 2 }, QuickSort);
        CheckSorting("Task 2:(5, 4, 3, 2, 1)", new[] { 5, 4, 3, 2, 1 }, QuickSort);
        CheckSorting("Task 2:(2, 2, 1, 1, 3)", new[] { 2, 2, 1, 1, 3 }, QuickSort);
        CheckSorting("Task 2:(1, 2, 3, 4, 5, 6, 7, 8, 9, 10)", Enumerable.Range(1, 10).ToArray(), QuickSort);

        Console.WriteLine("------------------------------");
        int[] sorted = { 1, 3, 5, 7, 9, 11 };
        Console.WriteLine("-----------------");
        Test("Task 3:(target = 7)", BinarySearch(sorted, 7), 3);
        Test("Task 3:(target = 1)", BinarySearch(sorted, 1), 0);
        Test("Task 3:(target = 11)", BinarySearch(sorted, 11), 5);
        Test("Task 3:(target = 4)", BinarySearch(sorted, 4), -1);

        Console.WriteLine("------------------------------");
        int[] repeated = { 1, 2, 2, 2, 4, 5, 5, 7 };
        CheckBounds(repeated, 2, 1, 4, 3);
        Console.WriteLine("------------------------------");
        CheckBounds(repeated, 5, 5, 7, 2);
        Console.WriteLine("------------------------------");
        CheckBounds(repeated, 3, 4, 4, 0);
        Console.WriteLine("------------------------------");
        CheckBounds(repeated, 8, 8, 8, 0);
        Console.WriteLine("------------------------------");
        CheckBounds(Array.Empty<int>(), 3, 0, 0, 0);
    }

    private static void MergeSort(int[] array)
    {
        MergeSort(array, 0, array.Length - 1);
    }

    private static void MergeSort(int[] array, int left, int right)
    {
        if (left >= right) return;
        int middle = left + (right - left) / 2;
        MergeSort(array, left, middle);
        MergeSort(array, middle + 1, right);
        Merge(array, left, middle, right);
    }

    private static void Merge(int[] array, int left, int middle, int right)
    {
        var buffer = new int[right - left + 1];
        int first = left, second = middle + 1, index = 0;
        while (first <= middle && second <= right)
            buffer[index++] = array[first] <= array[second] ? array[first++] : array[second++];
        while (first <= middle) buffer[index++] = array[first++];
        while (second <= right) buffer[index++] = array[second++];
        for (int i = 0; i < buffer.Length; i++) array[left + i] = buffer[i];
    }

    private static void QuickSort(int[] array)
    {
        QuickSort(array, 0, array.Length - 1);
    }

    private static void QuickSort(int[] array, int low, int high)
    {
        if (low >= high) return;
        int pivotIndex = Partition(array, low, high);
        QuickSort(array, low, pivotIndex - 1);
        QuickSort(array, pivotIndex + 1, high);
    }

    private static int Partition(int[] array, int low, int high)
    {
        int middle = low + (high - low) / 2;
        int pivotIndex = MedianIndex(array, low, middle, high);
        (array[pivotIndex], array[high]) = (array[high], array[pivotIndex]);
        int pivot = array[high];
        int smaller = low;
        for (int current = low; current < high; current++)
        {
            if (array[current] <= pivot)
            {
                (array[smaller], array[current]) = (array[current], array[smaller]);
                smaller++;
            }
        }
        (array[smaller], array[high]) = (array[high], array[smaller]);
        return smaller;
    }

    private static int MedianIndex(int[] array, int first, int second, int third)
    {
        if (array[first] > array[second]) (first, second) = (second, first);
        if (array[second] > array[third]) (second, third) = (third, second);
        if (array[first] > array[second]) (first, second) = (second, first);
        return second;
    }

    private static int BinarySearch(int[] sortedArray, int target)
    {
        int left = 0, right = sortedArray.Length - 1;
        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            if (sortedArray[middle] == target) return middle;
            if (sortedArray[middle] < target) left = middle + 1;
            else right = middle - 1;
        }
        return -1;
    }

    private static int LowerBound(int[] sortedArray, int target)
    {
        int left = 0, right = sortedArray.Length;
        while (left < right)
        {
            int middle = left + (right - left) / 2;
            if (sortedArray[middle] < target) left = middle + 1;
            else right = middle;
        }
        return left;
    }

    private static int UpperBound(int[] sortedArray, int target)
    {
        int left = 0, right = sortedArray.Length;
        while (left < right)
        {
            int middle = left + (right - left) / 2;
            if (sortedArray[middle] <= target) left = middle + 1;
            else right = middle;
        }
        return left;
    }

    private static void CheckSorting(string description, int[] source, Action<int[]> sort)
    {
        int[] actual = (int[])source.Clone();
        int[] expected = (int[])source.Clone();
        Array.Sort(expected);
        sort(actual);
        Test(description, string.Join(", ", actual), string.Join(", ", expected));
    }

    private static void CheckBounds(int[] array, int target, int expectedLower, int expectedUpper, int expectedCount)
    {
        int lower = LowerBound(array, target);
        int upper = UpperBound(array, target);
        Test($"Task 4:({string.Join(", ", array)}; target = {target}; lowerBound)", lower, expectedLower);
        Test($"Task 4:({string.Join(", ", array)}; target = {target}; upperBound)", upper, expectedUpper);
        Test($"Task 4:(количество {target})", upper - lower, expectedCount);
    }

    private static void Test<T>(string description, T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected))
            throw new InvalidOperationException($"{description}: ожидалось {expected}, получено {actual}");
        Console.WriteLine($"{description} -> ({actual})");
    }
}
