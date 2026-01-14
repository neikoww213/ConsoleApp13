using System;

class Program
{
    static void Main()
    {
        // Четем броя на векторите
        Console.Write("Въведете брой 3D вектори: ");
        int n = int.Parse(Console.ReadLine());

        double minLength = double.MaxValue;
        double[] shortestVector = new double[3];

        // Обхождаме всички вектори
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Въведете координати x y z:");
            string[] input = Console.ReadLine().Split(' ');

            double x = double.Parse(input[0]);
            double y = double.Parse(input[1]);
            double z = double.Parse(input[2]);

            // Дължина на вектор:
            double length = Math.Sqrt(x * x + y * y + z * z);

            // Проверяваме дали този вектор е най-късият досега
            if (length < minLength)
            {
                minLength = length;
                shortestVector[0] = x;
                shortestVector[1] = y;
                shortestVector[2] = z;
            }
        }

        Console.WriteLine($"Най-късият вектор е ({shortestVector[0]}, {shortestVector[1]}, {shortestVector[2]})");
        Console.WriteLine($"Дължина = {minLength}");
    }
}
