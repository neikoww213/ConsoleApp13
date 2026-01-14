using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // Четем първото множество
        Console.WriteLine("Въведете първо множество:");
        int[] set1 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

        // Четем второто множество
        Console.WriteLine("Въведете второ множество:");
        int[] set2 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

        // Сечение – общите елементи
        var intersection = set1.Intersect(set2);

        // Обединение – всички елементи без повторение
        var union = set1.Union(set2);

        // Разлика – елементи в първото, които не са във второто
        var difference = set1.Except(set2);

        Console.WriteLine("Сечение: " + string.Join(" ", intersection));
        Console.WriteLine("Обединение: " + string.Join(" ", union));
        Console.WriteLine("Разлика: " + string.Join(" ", difference));
    }
}

