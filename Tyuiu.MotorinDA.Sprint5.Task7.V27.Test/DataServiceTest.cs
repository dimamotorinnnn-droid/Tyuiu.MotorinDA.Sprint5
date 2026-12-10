using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task7.V27.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task7.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadDataAndSave_ProcessesVariant27File()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask7V27.txt");

            string outputPath = ds.LoadDataAndSave(path);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V27.txt"), outputPath);
            Assert.AreEqual("Это строка с пробелами", File.ReadAllText(outputPath));
        }

        [TestMethod]
        public void LoadDataAndSave_PreservesSingleSpacesAndLineBreaks()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "Один пробел   здесь\r\nНовая\tстрока");

                string outputPath = ds.LoadDataAndSave(path);

                Assert.AreEqual("Один пробел здесь\r\nНовая\tстрока", File.ReadAllText(outputPath));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
