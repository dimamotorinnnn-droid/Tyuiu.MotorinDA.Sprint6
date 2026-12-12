using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task2.V28.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task2.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction_ReturnsAllElevenValues()
        {
            double[] expected = { 17.27, 14.08, 10.27, 6.65, 3.87, 2.00, -0.74, -3.71, -7.59, -11.55, -14.74 };
            double[] actual = new DataService().GetMassFunction(-5, 5);

            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], 0.000001, $"x = {i - 5}");
            }
        }
    }
}

