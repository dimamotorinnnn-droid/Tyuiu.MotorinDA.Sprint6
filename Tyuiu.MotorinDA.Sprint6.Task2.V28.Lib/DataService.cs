using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task2.V28.Lib
{
    public class DataService : ISprint6Task2V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] values = new double[checked(stopValue - startValue + 1)];
            for (int i = 0; i < values.Length; i++)
            {
                double x = startValue + i;
                double denominator = 3 * x - 1;
                if (denominator == 0)
                {
                    values[i] = 0;
                    continue;
                }

                double sine = Math.Sin(x);
                values[i] = Math.Round((sine - 2 * x) / denominator + sine - 3 * x + 2, 2);
            }

            return values;
        }
    }
}
