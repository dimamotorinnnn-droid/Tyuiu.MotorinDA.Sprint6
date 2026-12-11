using Tyuiu.MotorinDA.Sprint6.Task0.V21.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task0.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [DataTestMethod]
        [DataRow(2, 13.0)]
        [DataRow(0, 2.0)]
        [DataRow(-1, 4.0)]
        public void Calculate_ReturnsExpectedValue(int x, double expected)
        {
            DataService service = new DataService();
            Assert.AreEqual(expected, service.Calculate(x), 0.000001);
        }
    }
}
