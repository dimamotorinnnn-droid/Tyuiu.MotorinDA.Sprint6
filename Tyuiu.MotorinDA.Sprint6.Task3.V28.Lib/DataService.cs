using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task3.V28.Lib;

public class DataService : ISprint6Task3V28
{
    public int[,] Calculate(int[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        const int fourthRow = 3;
        if (matrix.GetLength(0) <= fourthRow)
        {
            throw new ArgumentException("Матрица должна содержать не менее четырёх строк.", nameof(matrix));
        }

        var result = (int[,])matrix.Clone();
        for (int column = 0; column < result.GetLength(1); column++)
        {
            if (result[fourthRow, column] % 2 == 0)
            {
                result[fourthRow, column] = 0;
            }
        }

        return result;
    }
}
