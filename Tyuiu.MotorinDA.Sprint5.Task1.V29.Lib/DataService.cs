using System;
using System.Collections.Generic;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task1.V29.Lib
{
    public class DataService : ISprint5Task1V29
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            List<string> lines = new List<string>();
            for (double x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 1.2;
                double result = 0;
                if (denominator != 0)
                {
                    result = Math.Sin(x) / denominator + Math.Cos(x) * 7 * x - 2;
                }

                lines.Add(Math.Round(result, 2).ToString("F2"));
            }

            File.WriteAllLines(path, lines);
            return path;
        }
    }
}
