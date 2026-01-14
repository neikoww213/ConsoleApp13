using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Изберете действие:");
        Console.WriteLine("1 - От 10-тична към друга бройна система");
        Console.WriteLine("2 - От друга бройна система към 10-тична");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            Console.Write("Въведете число в 10-тична система: ");
            int decimalNumber = int.Parse(Console.ReadLine());

            Console.Write("Въведете основа (2 - 36): ");
            int baseTo = int.Parse(Console.ReadLine());

            string result = Convert.ToString(decimalNumber, baseTo);
            Console.WriteLine($"Резултат: {result}");
        }
        else if (choice == 2)
        {
            Console.Write("Въведете число: ");
            string number = Console.ReadLine();

            Console.Write("Въведете основа на числото (2 - 36): ");
            int baseFrom = int.Parse(Console.ReadLine());

            int result = Convert.ToInt32(number, baseFrom);
            Console.WriteLine($"Резултат в 10-тична система: {result}");
        }
        else
        {
            Console.WriteLine("Невалиден избор!");
        }
    }
}
