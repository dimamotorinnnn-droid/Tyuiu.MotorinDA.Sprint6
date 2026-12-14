using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task7.V5.Lib;

public class DataService : ISprint6Task7V5
{
    private static readonly char[] Delimiters = { ';', ',' };

    public int[,] GetMatrix(string path)
    {
        return ReplaceLastColumn(ReadMatrix(path));
    }

    public static int[,] ReadMatrix(string path)
    {
        var rows = new List<int[]>();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields = line.Split(Delimiters);
            if (rows.Count > 0 && fields.Length != rows[0].Length)
            {
                throw new InvalidDataException($"Строка {lineNumber}: количество столбцов отличается.");
            }

            int[] row = new int[fields.Length];
            for (int column = 0; column < fields.Length; column++)
            {
                if (!int.TryParse(fields[column], NumberStyles.Integer, CultureInfo.InvariantCulture, out row[column]))
                {
                    throw new InvalidDataException($"Строка {lineNumber}, столбец {column + 1}: требуется целое число.");
                }
            }

            rows.Add(row);
        }

        if (rows.Count == 0)
        {
            throw new InvalidDataException("Файл не содержит матрицу.");
        }

        var matrix = new int[rows.Count, rows[0].Length];
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                matrix[row, column] = rows[row][column];
            }
        }

        return matrix;
    }

    public static int[,] ReplaceLastColumn(int[,] matrix)
    {
        var result = (int[,])matrix.Clone();
        int lastColumn = result.GetLength(1) - 1;
        for (int row = 0; row < result.GetLength(0); row++)
        {
            result[row, lastColumn] = Math.Max(2, result[row, lastColumn]);
        }

        return result;
    }

    public static void SaveMatrix(string path, int[,] matrix)
    {
        using var writer = new StreamWriter(path);
        var fields = new string[matrix.GetLength(1)];
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < fields.Length; column++)
            {
                fields[column] = matrix[row, column].ToString(CultureInfo.InvariantCulture);
            }

            writer.WriteLine(string.Join(";", fields));
        }
    }
}
