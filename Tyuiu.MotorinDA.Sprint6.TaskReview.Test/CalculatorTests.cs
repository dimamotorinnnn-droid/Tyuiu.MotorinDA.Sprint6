using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tyuiu.MotorinDA.Sprint6.TaskReview.Test;

[TestClass]
public sealed class CalculatorTests
{
    [DataTestMethod]
    [DataRow("2,5+1,2=", "3,7")]
    [DataRow("9−12=", "-3")]
    [DataRow("3×6=", "18")]
    [DataRow("7÷2=", "3,5")]
    [DataRow("4÷0=", "Ошибка")]
    [DataRow("4÷0=5", "5")]
    [DataRow("200+10%=", "220")]
    [DataRow("200×10%=", "20")]
    [DataRow("123⌫", "12")]
    [DataRow("123±", "-123")]
    [DataRow("8+2C", "0")]
    public void Press_UpdatesCalculatorDisplay(string keys, string expected)
    {
        var calculator = new Calculator();

        foreach (char key in keys)
        {
            calculator.Press(key);
        }

        Assert.AreEqual(expected, calculator.Display);
    }
}
