using System;
using System.Text;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task2.V28.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task2.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxStart.Text, out int start) ||
                !int.TryParse(textBoxStop.Text, out int stop) ||
                stop < start || (long)stop - start > 10000)
            {
                dataGridViewResult.Rows.Clear();
                MessageBox.Show("Введите целые границы по возрастанию. Разница между ними должна быть не больше 10 000.");
                return;
            }

            DataService service = new DataService();
            double[] values = service.GetMassFunction(start, stop);
            dataGridViewResult.Rows.Clear();
            for (int i = 0; i < values.Length; i++)
            {
                dataGridViewResult.Rows.Add(start + i, values[i]);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Укажи начало и конец отрезка. Нажми «Выполнить», чтобы получить таблицу с шагом 1.", "Справка");
        }
    }
}

