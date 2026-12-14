using System;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task3.V28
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


