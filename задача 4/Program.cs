using System;

class Program
{
    static void Main()
    {
        // Четем коефициентите a, b и c от конзолата
        Console.WriteLine("Въведете коефициенти a b c:");
        string[] input = Console.ReadLine().Split(' ');

        double a = double.Parse(input[0]);
        double b = double.Parse(input[1]);
        double c = double.Parse(input[2]);

        // Изчисляваме дискриминантата: 
        double discriminant = b * b - 4 * a * c;

        // Ако дискриминантата е отрицателна – няма реални корени
        if (discriminant < 0)
        {
            Console.WriteLine("Няма реални корени.");
        }
        // Ако дискриминантата е 0 – един корен
        else if (discriminant == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine($"Един корен: x = {x}");
        }
        // Ако дискриминантата е положителна – два корена
        else
        {
            double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
            double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);

            Console.WriteLine($"Корени: x1 = {x1}, x2 = {x2}");
        }
    }
}

