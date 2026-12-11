using System;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task0.V21.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task0.V21
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxX.Text, out int x))
            {
                textBoxResult.Clear();
                MessageBox.Show("Введите целое число.");
                textBoxX.Focus();
                return;
            }

            DataService service = new DataService();
            double result = service.Calculate(x);
            textBoxResult.Text = result.ToString("F3");
        }
    }
}
