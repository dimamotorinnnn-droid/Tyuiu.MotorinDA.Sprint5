using System;
using System.IO;
using Tyuiu.MotorinDA.Sprint5.Task3.V3.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task3.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const int x = 3;
            Console.WriteLine("x = " + x);

            string path = ds.SaveToFileTextData(x);
            using BinaryReader reader = new BinaryReader(File.OpenRead(path));
            double result = reader.ReadDouble();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Файл: " + path);
            Console.WriteLine($"y = {result:F3}");
        }
    }
}
