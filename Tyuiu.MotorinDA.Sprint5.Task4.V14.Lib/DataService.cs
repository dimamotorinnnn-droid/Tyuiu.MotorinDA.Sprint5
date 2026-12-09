using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task4.V14.Lib
{
    public class DataService : ISprint5Task4V14
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            double x = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
            double result = Math.Sin(Math.Pow(x, 3)) + 2.0 / x;

            return Math.Round(result, 3);
        }
    }
}
