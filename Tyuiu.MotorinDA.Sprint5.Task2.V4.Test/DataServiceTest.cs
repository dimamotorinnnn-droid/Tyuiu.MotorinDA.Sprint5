using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task2.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task2.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SaveToFileTextData_WritesTransformedMatrix()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 5, -5, -6 }, { -5, 6, -7 }, { 7, 3, 5 } };

            string path = ds.SaveToFileTextData(matrix);
            string[] lines = File.ReadAllLines(path);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv"), path);
            Assert.AreEqual(3, lines.Length);
            Assert.AreEqual("1;0;0", lines[0]);
            Assert.AreEqual("0;1;0", lines[1]);
            Assert.AreEqual("1;1;1", lines[2]);
        }

        [TestMethod]
        public void SaveToFileTextData_LeavesZeroUnchanged()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 0, 7, -7 } };

            string path = ds.SaveToFileTextData(matrix);

            Assert.AreEqual("0;1;0", File.ReadAllText(path));
        }
    }
}
