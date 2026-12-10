using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.TaskReview.V17.Lib;

namespace Tyuiu.MotorinDA.Sprint5.TaskReview.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadDataAndSave_ProcessesVariant17File()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask7V17.txt");

            string outputPath = ds.LoadDataAndSave(path);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V17.txt"), outputPath);
            Assert.AreEqual("Словарные слова с удвоеой согласной ", File.ReadAllText(outputPath));
        }

        [TestMethod]
        public void LoadDataAndSave_PreservesSingleLettersAndLineBreaks()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "снег нн\r\nванна");

                string outputPath = ds.LoadDataAndSave(path);

                Assert.AreEqual("снег \r\nваа", File.ReadAllText(outputPath));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
