using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task1.V22.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task1.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction_ReturnsAllElevenValues()
        {
            double[] expected = { -9.10, 1.55, 292.78, -0.57, -0.35, 2.00, 4.35, 4.57, -288.78, 2.45, 13.10 };
            double[] actual = new DataService().GetMassFunction(-5, 5);

            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], 0.000001, $"x = {i - 5}");
            }
        }
    }
}
