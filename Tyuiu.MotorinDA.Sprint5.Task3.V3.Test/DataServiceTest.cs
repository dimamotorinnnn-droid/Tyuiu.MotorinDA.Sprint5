using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint5.Task3.V3.Lib;

namespace Tyuiu.MotorinDA.Sprint5.Task3.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SaveToFileTextData_WritesOneRoundedBinaryDouble()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin"), path);
            using BinaryReader reader = new BinaryReader(File.OpenRead(path));
            Assert.AreEqual((long)sizeof(double), reader.BaseStream.Length);
            Assert.AreEqual(7.348, reader.ReadDouble());
        }
    }
}
