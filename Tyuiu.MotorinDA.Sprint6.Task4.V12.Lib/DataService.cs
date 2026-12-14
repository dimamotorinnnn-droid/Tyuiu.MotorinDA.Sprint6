using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task4.V12.Lib;

public class DataService : ISprint6Task4V12
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        var values = new double[checked(stopValue - startValue + 1)];
        for (int i = 0; i < values.Length; i++)
        {
            double x = startValue + i;
            double denominator = 3 * x + 0.5;
            values[i] = denominator == 0
                ? 0
                : Math.Round(Math.Sin(x) + 2 / denominator - 2 * Math.Cos(x) * 2 * x, 2);
        }

        return values;
    }
}
