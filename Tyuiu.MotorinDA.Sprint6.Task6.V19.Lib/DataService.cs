using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MotorinDA.Sprint6.Task6.V19.Lib;

public class DataService : ISprint6Task6V19
{
    private static readonly Regex Words = new(@"[\p{L}\p{M}]+(?:['’-][\p{L}\p{M}]+)*");

    public string CollectTextFromFile(string path)
    {
        return CollectWords(File.ReadAllText(path));
    }

    public static string CollectWords(string text)
    {
        return string.Join(" ", Words.Matches(text)
            .Select(match => match.Value)
            .Where(word => word.Contains('l')));
    }
}
