using System;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task5.V21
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



