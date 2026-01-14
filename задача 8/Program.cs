using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int[] counts = new int[6];

        // Симулираме 100 000 хвърляния
        for (int i = 0; i < 100000; i++)
        {
            // числа от 1 до 6
            int roll = random.Next(1, 7);  
            counts[roll - 1]++;
        }

        // Изчисляваме вероятностите
        for (int i = 0; i < 6; i++)
        {
            double probability = counts[i] / 100000.0;
            Console.WriteLine($"Вероятност за {i + 1}: {probability}");
        }
    }
}

