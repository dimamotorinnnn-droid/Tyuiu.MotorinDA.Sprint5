using System;
using System.IO;
using Tyuiu.MotorinDA.Sprint5.TaskReview.V17.Lib;

namespace Tyuiu.MotorinDA.Sprint5.TaskReview.V17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #Review                                                         *");
            Console.WriteLine("* Вариант #17                                                             *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const string fileName = "InPutDataFileTask7V17.txt";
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

            string outputPath = ds.LoadDataAndSave(path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Файл: " + outputPath);
            Console.WriteLine(File.ReadAllText(outputPath));
        }
    }
}
