using System;

class Task5
{
    static void Main()
    {
        Console.Write("Размер массива: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
        {
            Console.WriteLine("Размер должен быть целым неотрицательным числом.");
            return;
        }

        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"a[{i}] = ");
            if (!int.TryParse(Console.ReadLine(), out a[i]))
            {
                Console.WriteLine("Ожидалось целое число.");
                return;
            }
        }

        Console.WriteLine("Исходный массив: [" + string.Join(", ", a) + "]");
        if (n >= 2)
        {
            Console.WriteLine("Опорным берём элемент из середины участка. Его легко найти по индексу.");
            Console.WriteLine("В уже упорядоченном массиве он делит участок примерно пополам.");
            QuickSort(a, 0, n - 1);
        }
        else
        {
            Console.WriteLine("Для разделения нужны хотя бы два элемента.");
        }

        Console.WriteLine("По убыванию: [" + string.Join(", ", a) + "]");
    }

    static void QuickSort(int[] a, int left, int right)
    {
        int i = left;
        int j = right;
        int middle = left + (right - left) / 2;
        int pivot = a[middle];

        // Слева оставляем большие значения, справа — маленькие.
        while (i <= j)
        {
            while (a[i] > pivot)
                i++;
            while (a[j] < pivot)
                j--;

            if (i <= j)
            {
                int temp = a[i];
                a[i] = a[j];
                a[j] = temp;
                i++;
                j--;
            }
        }

        if (left == 0 && right == a.Length - 1)
        {
            Console.WriteLine($"Первое разделение, опорный элемент a[{middle}] до обменов = {pivot}");
            Console.WriteLine("После разделения: [" + string.Join(", ", a) + "]");
            if (left <= j)
                Console.WriteLine($"Левая часть: индексы {left}..{j}");
            if (i <= right)
                Console.WriteLine($"Правая часть: индексы {i}..{right}");
        }

        if (left < j)
            QuickSort(a, left, j);
        if (i < right)
            QuickSort(a, i, right);
    }
}
