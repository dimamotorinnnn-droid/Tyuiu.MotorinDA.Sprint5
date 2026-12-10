using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MotorinDA.Sprint5.Task6.V29.Lib
{
    public class DataService : ISprint5Task6V29
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            int count = 0;
            foreach (Match word in Regex.Matches(text, @"\p{L}+"))
            {
                if (word.Length == 7)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
