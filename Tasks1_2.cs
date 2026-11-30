using System;
using System.Numerics;

class Tasks1_2
{
    static void Main()
    {
        Console.WriteLine("1 — произведение положительных элементов на чётных индексах");
        Console.WriteLine("2 — поиск двух ближайших по значению элементов");
        Console.Write("Номер задачи: ");
        string? choice = Console.ReadLine();
        if (choice != "1" && choice != "2")
        {
            Console.WriteLine("Введите 1 или 2.");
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
        if (choice == "1")
            PrintProduct(a);
        else
            FindClosestPair(a);
    }

    static void PrintProduct(int[] a)
    {
        BigInteger product = 1;
        bool found = false;
        for (int i = 0; i < a.Length; i += 2)
        {
            if (a[i] > 0)
            {
                product *= a[i];
                found = true;
            }
        }

        if (found)
            Console.WriteLine($"Произведение: {product}");
        else
            Console.WriteLine("На чётных индексах нет положительных элементов.");
    }

    static void FindClosestPair(int[] a)
    {
        if (a.Length < 2)
        {
            Console.WriteLine("Для поиска пары нужны хотя бы два элемента.");
            return;
        }

        long minDifference = long.MaxValue;
        int first = 0;
        int second = 1;
        for (int i = 0; i < a.Length - 1; i++)
        {
            for (int j = i + 1; j < a.Length; j++)
            {
                long difference = Math.Abs((long)a[i] - a[j]);
                if (difference < minDifference)
                {
                    minDifference = difference;
                    first = i;
                    second = j;
                }
            }
        }

        Console.WriteLine($"Ближайшая пара: a[{first}] = {a[first]}, a[{second}] = {a[second]}");
        Console.WriteLine($"Модуль разности: {minDifference}");
    }
}
