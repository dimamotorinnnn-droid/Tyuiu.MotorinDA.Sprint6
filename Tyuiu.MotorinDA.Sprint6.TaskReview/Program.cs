namespace Tyuiu.MotorinDA.Sprint6.TaskReview;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormCalculator_MDA());
    }
}
