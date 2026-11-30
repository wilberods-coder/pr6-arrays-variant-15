using System;
using System.Numerics;

class Tasks3_4
{
    static void Main()
    {
        Console.WriteLine("3 — произведение отрицательных элементов до первого максимума");
        Console.WriteLine("4 — суммы от каждого индекса до конца массива");
        Console.Write("Номер задачи: ");
        string? choice = Console.ReadLine();
        if (choice != "3" && choice != "4")
        {
            Console.WriteLine("Введите 3 или 4.");
            return;
        }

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
        if (choice == "3")
            PrintProductBeforeMax(a);
        else
            PrintSuffixSums(a);
    }

    static void PrintProductBeforeMax(int[] a)
    {
        if (a.Length == 0)
        {
            Console.WriteLine("Массив пуст, максимума нет.");
            return;
        }

        int maxIndex = 0;
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] > a[maxIndex])
                maxIndex = i;
        }

        Console.WriteLine($"Первый максимум: a[{maxIndex}] = {a[maxIndex]}");
        BigInteger product = 1;
        bool found = false;
        for (int i = 0; i < maxIndex; i++)
        {
            if (a[i] < 0)
            {
                product *= a[i];
                found = true;
            }
        }

        if (found)
            Console.WriteLine($"Произведение: {product}");
        else
            Console.WriteLine("Перед максимумом нет отрицательных элементов.");
    }

    static void PrintSuffixSums(int[] a)
    {
        long[] b = new long[a.Length];
        long sum = 0;
        for (int k = a.Length - 1; k >= 0; k--)
        {
            sum += a[k];
            b[k] = sum;
        }

        Console.WriteLine("Массив B: [" + string.Join(", ", b) + "]");
    }
}
