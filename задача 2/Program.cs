using System;
using System.Linq;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("Въведете числа, разделени с интервал:");
        string input = Console.ReadLine();

        double[] numbers = input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(double.Parse)
            .ToArray();

        // средно аритметично
        double average = numbers.Average();

        // медиана
        double median;
        var sorted = numbers.OrderBy(x => x).ToArray();
        int n = sorted.Length;

        if (n % 2 == 0)
            median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2;
        else
            median = sorted[n / 2];

        // мода
        var mode = numbers
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;

        Console.WriteLine($"Средно аритметично: {average:F2}");
        Console.WriteLine($"Медиана: {median}");
        Console.WriteLine($"Мода: {mode}");
    }
}

