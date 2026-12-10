using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task2.V4.Lib
{
    public class DataService : ISprint5Task2V4
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            string[] lines = new string[matrix.GetLength(0)];

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                int[] values = new int[matrix.GetLength(1)];
                for (int column = 0; column < matrix.GetLength(1); column++)
                {
                    matrix[row, column] = matrix[row, column] > 0 ? 1 : 0;
                    values[column] = matrix[row, column];
                }

                lines[row] = string.Join(";", values);
            }

            File.WriteAllText(path, string.Join(Environment.NewLine, lines));
            return path;
        }
    }
}
