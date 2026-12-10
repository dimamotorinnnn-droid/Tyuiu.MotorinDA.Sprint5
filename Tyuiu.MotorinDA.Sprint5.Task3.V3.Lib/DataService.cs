using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task3.V3.Lib
{
    public class DataService : ISprint5Task3V3
    {
        public string SaveToFileTextData(int x)
        {
            double result = Math.Round(x * Math.Sqrt(x + 3.0), 3);
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            using BinaryWriter writer = new BinaryWriter(File.Create(path));
            writer.Write(result);
            return path;
        }
    }
}
