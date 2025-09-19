using System;

class ArrayProcessor
{
    private int[] arr;

    // Nhập mảng
    public void Input()
    {
        Console.Write("Nhập số phần tử của mảng: ");
        int n = int.Parse(Console.ReadLine());
        arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = int.Parse(Console.ReadLine());
        }
    }

    // Hiển thị mảng
    public void Display(string message = "Mảng")
    {
        Console.WriteLine($"\n{message}: ");
        if (arr == null || arr.Length == 0)
        {
            Console.WriteLine("(Mảng rỗng)");
            return;
        }
        foreach (var item in arr)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }

    // Bubble Sort (tăng dần)
    public void BubbleSort()
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    // Hoán đổi
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    // QuickSort
    public void QuickSort(int left, int right)
    {
        int i = left, j = right;
        int pivot = arr[(left + right) / 2];

        while (i <= j)
        {
            while (arr[i] < pivot) i++;
            while (arr[j] > pivot) j--;

            if (i <= j)
            {
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
                i++;
                j--;
            }
        }

        if (left < j) QuickSort(left, j);
        if (i < right) QuickSort(i, right);
    }

    // Linear Search
    public int LinearSearch(int key)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == key) return i; // trả về vị trí đầu tiên
        }
        return -1;
    }

    // Binary Search (mảng đã sắp xếp)
    public int BinarySearch(int key)
    {
        int left = 0, right = arr.Length - 1;
        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (arr[mid] == key) return mid;
            else if (arr[mid] < key) left = mid + 1;
            else right = mid - 1;
        }
        return -1;
    }

    // Trả về độ dài mảng
    public int Length() => arr.Length;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ArrayProcessor ap = new ArrayProcessor();

        // Nhập mảng
        ap.Input();
        ap.Display("Mảng ban đầu");

        // Bubble Sort
        ap.BubbleSort();
        ap.Display("Mảng sau Bubble Sort");

        // Quick Sort
        Console.WriteLine("\nSắp xếp lại bằng Quick Sort:");
        // Nhập lại mảng mới để thử QuickSort
        ap.Input();
        ap.Display("Mảng ban đầu");
        ap.QuickSort(0, ap.Length() - 1);
        ap.Display("Mảng sau Quick Sort");

        // Tìm kiếm
        Console.Write("\nNhập giá trị cần tìm: ");
        int key = int.Parse(Console.ReadLine());

        int posLinear = ap.LinearSearch(key);
        Console.WriteLine(posLinear != -1
            ? $"Linear Search: tìm thấy {key} tại vị trí {posLinear}"
            : $"Linear Search: không tìm thấy {key}");

        int posBinary = ap.BinarySearch(key);
        Console.WriteLine(posBinary != -1
            ? $"Binary Search: tìm thấy {key} tại vị trí {posBinary}"
            : $"Binary Search: không tìm thấy {key}");
    }
}
