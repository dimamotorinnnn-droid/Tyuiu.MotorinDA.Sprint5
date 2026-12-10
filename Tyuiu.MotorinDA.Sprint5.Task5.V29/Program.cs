using System;
using System.IO;
using Tyuiu.MotorinDA.Sprint5.Task5.V29.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task5.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #29                                                             *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const string fileName = "InPutDataFileTask5V29.txt";
            string path = Path.Combine(@"C:\DataSprint5", fileName);
            if (!File.Exists(path))
            {
                path = Path.Combine(Path.GetTempPath(), fileName);
            }

            if (!File.Exists(path))
            {
                path = Path.Combine(AppContext.BaseDirectory, fileName);
            }

            Console.WriteLine("Данные находятся в файле: " + path);

            double result = ds.LoadFromDataFile(path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine($"Минимальное двузначное целое число: {result}");
        }
    }
}
