using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task1.V22.Lib
{
    public class DataService : ISprint6Task1V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] values = new double[stopValue - startValue + 1];
            for (int i = 0; i < values.Length; i++)
            {
                double x = startValue + i;
                double denominator = Math.Cos(x) + 1;
                if (denominator == 0)
                {
                    values[i] = 0;
                    continue;
                }

                double result = 3 * x + 2 - (2 * x - x) / denominator;
                values[i] = Math.Round(result, 2);
            }

            return values;
        }
    }
}
