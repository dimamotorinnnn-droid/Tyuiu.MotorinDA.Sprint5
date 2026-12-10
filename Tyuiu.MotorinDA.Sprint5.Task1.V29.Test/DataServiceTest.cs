using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task1.V29.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task1.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SaveToFileTextData_WritesAllRoundedValues()
        {
            DataService ds = new DataService();
            double[] expected = { -12.18, 16.03, 18.87, 4.96, -9.99, -2.00, 2.16, -7.54, -22.76, -20.45, 7.77 };

            string path = ds.SaveToFileTextData(-5, 5);
            string[] lines = File.ReadAllLines(path);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt"), path);
            Assert.AreEqual(expected.Length, lines.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i].ToString("F2"), lines[i]);
            }
        }
    }
}
