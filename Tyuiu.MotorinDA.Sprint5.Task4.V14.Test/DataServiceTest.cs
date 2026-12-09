using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task4.V14.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task4.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadFromDataFile_CalculatesResultForVariant14()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask4V14.txt");

            Assert.AreEqual(-0.228, ds.LoadFromDataFile(path));
        }
    }
}
