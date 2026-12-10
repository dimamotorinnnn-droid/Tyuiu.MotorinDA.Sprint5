using System;
using System.IO;
using Tyuiu.MotorinDA.Sprint5.Task2.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task2.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись структурированных данных в файл                *");
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int[,] matrix = new int[3, 3];
            Console.WriteLine("Введите 9 целых чисел, по одному в строке.");
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int column = 0; column < matrix.GetLength(1);)
                {
                    Console.Write($"Строка {row + 1}, столбец {column + 1}: ");
                    string? input = Console.ReadLine();
                    if (input == null)
                    {
                        Console.WriteLine("Введены не все элементы матрицы.");
                        return;
                    }

                    if (!int.TryParse(input, out int number))
                    {
                        Console.WriteLine("Введите целое число.");
                        continue;
                    }

                    matrix[row, column] = number;
                    column++;
                }
            }

            string path = ds.SaveToFileTextData(matrix);
            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Файл: " + path);
            foreach (string line in File.ReadAllLines(path))
            {
                Console.WriteLine(line);
            }
        }
    }
}
