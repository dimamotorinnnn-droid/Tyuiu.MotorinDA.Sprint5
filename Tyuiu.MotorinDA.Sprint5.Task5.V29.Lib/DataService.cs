using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task5.V29.Lib
{
    public class DataService : ISprint5Task5V29
    {
        public double LoadFromDataFile(string path)
        {
            string[] values = File.ReadAllText(path).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            int? minimum = null;

            foreach (string value in values)
            {
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number)
                    && (number >= -99 && number <= -10 || number >= 10 && number <= 99)
                    && (minimum == null || number < minimum.Value))
                {
                    minimum = number;
                }
            }

            return minimum ?? throw new InvalidDataException("В файле нет двузначных целых чисел.");
        }
    }
}
