using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task5.V21.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task5.V21.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void LoadFromDataFile_ReturnsOnlyExactMultiplesOfThree()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "12\n-6;0\n1,2346 2.9999 3,0000\n");
            double[] values = new DataService().LoadFromDataFile(path);
            CollectionAssert.AreEqual(new[] { 12.0, -6.0, 0.0, 3.0 }, values);
        }
        finally
        {
            File.Delete(path);
        }
    }
}

