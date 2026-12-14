using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task7.V5.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task7.V5.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void GetMatrix_ChangesOnlyLastColumnAndWritesResult()
    {
        string input = Path.GetTempFileName();
        string output = Path.GetTempFileName();
        try
        {
            File.WriteAllText(input, "-5;1;-7\n0;8;2\n3;0;9\n");
            int[,] matrix = new DataService().GetMatrix(input);
            DataService.SaveMatrix(output, matrix);
            CollectionAssert.AreEqual(new[] { "-5;1;2", "0;8;2", "3;0;9" }, File.ReadAllLines(output));
        }
        finally
        {
            File.Delete(input);
            File.Delete(output);
        }
    }
}
