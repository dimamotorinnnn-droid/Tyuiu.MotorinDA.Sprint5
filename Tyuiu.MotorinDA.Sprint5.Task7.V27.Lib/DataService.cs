using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task7.V27.Lib
{
    public class DataService : ISprint5Task7V27
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            string result = Regex.Replace(text, " {2,}", string.Empty);
            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V27.txt");
            File.WriteAllText(outputPath, result);
            return outputPath;
        }
    }
}
