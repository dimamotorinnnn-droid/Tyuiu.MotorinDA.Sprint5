using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task6.V29.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task6.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadFromDataFile_CountsWordsForVariant29()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask6V29.txt");

            Assert.AreEqual(3, ds.LoadFromDataFile(path));
        }

        [TestMethod]
        public void LoadFromDataFile_SkipsPunctuationAndLongerWords()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "Пятница, просто!\nСтрочка. Компьютер");

                Assert.AreEqual(2, ds.LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
