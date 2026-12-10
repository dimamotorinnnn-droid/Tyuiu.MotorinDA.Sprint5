using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.TaskReview.V17.Lib
{
    public class DataService : ISprint5Task7V17
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            string result = text.Replace("нн", string.Empty);
            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V17.txt");
            File.WriteAllText(outputPath, result);
            return outputPath;
        }
    }
}
