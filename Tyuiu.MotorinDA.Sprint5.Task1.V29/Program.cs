using System;
using System.IO;
using Tyuiu.MotorinDA.Sprint5.Task1.V29.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task1.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #29                                                             *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const int startValue = -5;
            const int stopValue = 5;
            Console.WriteLine($"Отрезок [{startValue}, {stopValue}], шаг 1");

            string path = ds.SaveToFileTextData(startValue, stopValue);
            string[] values = File.ReadAllLines(path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Файл: " + path);
            Console.WriteLine($"{"x",4} | {"F(x)",8}");
            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"{startValue + i,4} | {values[i],8}");
            }
        }
    }
}
