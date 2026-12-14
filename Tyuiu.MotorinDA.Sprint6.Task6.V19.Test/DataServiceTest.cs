using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint6.Task6.V19.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task6.V19.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CollectTextFromFile_ReturnsMatchingWordsInOriginalOrder()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "Hello, world! Land.\nsky\tlake; cloud, lake. лес.");
            Assert.AreEqual("Hello world lake cloud lake", new DataService().CollectTextFromFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void CollectWords_ReturnsEmptyStringWhenNoWordsMatch()
    {
        Assert.AreEqual("", DataService.CollectWords("Sky, rain. Лес."));
    }
}
