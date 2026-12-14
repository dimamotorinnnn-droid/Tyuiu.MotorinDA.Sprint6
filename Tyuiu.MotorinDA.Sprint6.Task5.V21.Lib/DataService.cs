using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task5.V21.Lib;

public class DataService : ISprint6Task5V21
{
    private static readonly char[] Separators = { ' ', '\t', ';' };
    private const NumberStyles Styles = NumberStyles.Float;

    public double[] LoadFromDataFile(string path)
    {
        return Array.ConvertAll(GetMultiplesOfThree(ReadNumbers(path)), value => Math.Round((double)value, 3));
    }

    public static decimal[] GetMultiplesOfThree(IEnumerable<decimal> numbers)
    {
        return numbers.Where(value => value % 3 == 0).ToArray();
    }

    public decimal[] ReadNumbers(string path)
    {
        var numbers = new List<decimal>();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            foreach (string token in line.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!decimal.TryParse(token, Styles, CultureInfo.InvariantCulture, out decimal value) &&
                    !decimal.TryParse(token, Styles, CultureInfo.GetCultureInfo("ru-RU"), out value))
                {
                    throw new InvalidDataException($"Строка {lineNumber}: «{token}» не является числом.");
                }

                numbers.Add(value);
            }
        }

        return numbers.ToArray();
    }
}

