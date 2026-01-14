using System;

class Program
{
    static void Main()
    {
        // Създаваме двумерен масив 3x3 за матрицата
        int[,] matrix = new int[3, 3];

        Console.WriteLine("Въведете матрица 3x3 (3 реда с по 3 числа):");

        // Четем матрицата от конзолата
        for (int i = 0; i < 3; i++)
        {
            // Прочитаме един ред и го разделяме по интервали
            string[] row = Console.ReadLine().Split(' ');

            for (int j = 0; j < 3; j++)
            {
                // Преобразуваме текста в число и го записваме в матрицата
                matrix[i, j] = int.Parse(row[j]);
            }
        }

        
         //Изчисляваме детерминантата на матрица 3x3 по формулата:
        

        int determinant =
              matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1])
            - matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0])
            + matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);

        // Извеждаме резултата на екрана
        Console.WriteLine("Детерминанта = " + determinant);
    }
}
