using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task3.V28.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task3.V28.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void Calculate_ReplacesOnlyEvenValuesInFourthRow()
    {
        int[,] matrix =
        {
            { -9, 8, 9, 16, -18 },
            { -13, -11, -20, -15, 9 },
            { 18, 13, -12, -15, -11 },
            { 10, -2, 19, -4, -10 },
            { 6, -20, -4, 13, -14 }
        };
        var original = (int[,])matrix.Clone();
        int[,] result = new DataService().Calculate(matrix);

        CollectionAssert.AreEqual(new[] { 0, 0, 19, 0, 0 },
            new[] { result[3, 0], result[3, 1], result[3, 2], result[3, 3], result[3, 4] });

        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                Assert.AreEqual(original[row, column], matrix[row, column]);
                if (row != 3)
                {
                    Assert.AreEqual(original[row, column], result[row, column]);
                }
            }
        }
    }
}
