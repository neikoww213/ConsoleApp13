using System;

class Program
{
    static long Factorial(int n)
    {
        long result = 1;

        // Изчисляваме факториел
        for (int i = 1; i <= n; i++)
            result *= i;

        return result;
    }

    static void Main()
    {
        Console.Write("Въведете n: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Въведете k: ");
        int k = int.Parse(Console.ReadLine());

        // Пермутации 
        long permutations = Factorial(n);

        // Комбинации 
        long combinations = Factorial(n) / (Factorial(k) * Factorial(n - k));

        // Вариации 
        long variations = Factorial(n) / Factorial(n - k);

        Console.WriteLine($"Пермутации: {permutations}");
        Console.WriteLine($"Комбинации: {combinations}");
        Console.WriteLine($"Вариации: {variations}");
    }
}
