using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task4.V12.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task4.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction_ReturnsAllElevenValues()
        {
            double[] expected = { 6.49, -9.88, -12.26, -4.60, 0.52, 4.00, -0.75, 4.55, 12.23, 9.86, -6.50 };
            double[] actual = new DataService().GetMassFunction(-5, 5);

            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], 0.000001, $"x = {i - 5}");
            }
        }
    }
}

