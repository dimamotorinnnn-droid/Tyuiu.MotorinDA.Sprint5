using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task0.V2.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task0.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SaveToFileTextData_WritesRoundedResultForThree()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt"), path);
            Assert.AreEqual(6.695.ToString("F3"), File.ReadAllText(path));
        }
    }
}
