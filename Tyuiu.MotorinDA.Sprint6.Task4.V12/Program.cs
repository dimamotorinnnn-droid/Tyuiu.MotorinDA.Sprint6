using System;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task4.V12
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain());
        }
    }
}

