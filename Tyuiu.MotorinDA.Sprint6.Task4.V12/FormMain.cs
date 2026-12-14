using System;
using System.Text;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task4.V12.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task4.V12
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
                textBoxResult.Clear();
                functionPlot_MDA.SetValues(0, Array.Empty<double>());
                buttonSave_MDA.Enabled = false;
                MessageBox.Show("Введите целые границы по возрастанию. Разница между ними должна быть не больше 10 000.");
                return;
            }

            DataService service = new DataService();
            double[] values = service.GetMassFunction(start, stop);
            StringBuilder table = new StringBuilder();
            table.AppendLine($"{"x",12} | {"F(x)",14}");
            for (int i = 0; i < values.Length; i++)
            {
                table.AppendLine($"{start + i,12} | {values[i],14:F2}");
            }

            textBoxResult.Text = table.ToString();
            functionPlot_MDA.SetValues(start, values);
            buttonSave_MDA.Enabled = true;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog { Description = "Выберите папку для файла результатов" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string path = Path.Combine(dialog.SelectedPath, "OutPutFileTask4V12.txt");
                if (File.Exists(path) && MessageBox.Show(this, "Заменить существующий файл?",
                    "Сохранение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                SaveTable(dialog.SelectedPath);
                MessageBox.Show(this, "Сохранено в " + path, "Сохранение");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, exception.Message, "Не удалось сохранить файл",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveTable(string directory)
        {
            File.WriteAllText(Path.Combine(directory, "OutPutFileTask4V12.txt"), textBoxResult.Text);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Укажи начало и конец отрезка. Нажми «Выполнить», чтобы получить таблицу с шагом 1.", "Справка");
        }
    }
}

