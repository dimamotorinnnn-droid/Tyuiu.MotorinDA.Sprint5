using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task5.V29.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task5.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadFromDataFile_FindsMinimumForVariant29()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask5V29.txt");

            Assert.AreEqual(11.0, ds.LoadFromDataFile(path));
        }

        [TestMethod]
        public void LoadFromDataFile_AcceptsNegativeIntegersAndSkipsFractions()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "-100 -99.5\n-25\t-10 10 99 100");

                Assert.AreEqual(-25.0, ds.LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
