using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task2.V28
{
    partial class FormMain
    {
        private GroupBox groupBoxCondition;
        private GroupBox groupBoxInput;
        private GroupBox groupBoxOutput;
        private Label labelCondition;
        private Label labelStart;
        private Label labelStop;
        private TextBox textBoxStart;
        private TextBox textBoxStop;
        private DataGridView dataGridViewResult;
        private Button buttonCalculate;
        private Button buttonHelp;

        private void InitializeComponent()
        {
            this.groupBoxCondition = new GroupBox();
            this.groupBoxInput = new GroupBox();
            this.groupBoxOutput = new GroupBox();
            this.labelCondition = new Label();
            this.labelStart = new Label();
            this.labelStop = new Label();
            this.textBoxStart = new TextBox();
            this.textBoxStop = new TextBox();
            this.dataGridViewResult = new DataGridView();
            this.buttonCalculate = new Button();
            this.buttonHelp = new Button();
            this.SuspendLayout();

            this.groupBoxCondition.Text = "Условие";
            this.groupBoxCondition.Name = "groupBoxCondition";
            this.groupBoxCondition.Location = new Point(12, 12);
            this.groupBoxCondition.Size = new Size(592, 68);
            this.groupBoxCondition.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.labelCondition.Text = "F(x) = (sin(x) − 2x) / (3x − 1) + sin(x) − 3x + 2. Шаг 1.";
            this.labelCondition.AutoSize = true;
            this.labelCondition.Location = new Point(12, 28);
            this.groupBoxCondition.Controls.Add(this.labelCondition);

            this.groupBoxInput.Text = "Ввод данных";
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Location = new Point(12, 88);
            this.groupBoxInput.Size = new Size(592, 66);
            this.groupBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.labelStart.Text = "Начало:";
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new Point(12, 29);
            this.textBoxStart.Name = "textBoxStart";
            this.textBoxStart.Location = new Point(75, 26);
            this.textBoxStart.Size = new Size(85, 23);
            this.textBoxStart.Text = "-5";
            this.labelStop.Text = "Конец:";
            this.labelStop.AutoSize = true;
            this.labelStop.Location = new Point(174, 29);
            this.textBoxStop.Name = "textBoxStop";
            this.textBoxStop.Location = new Point(232, 26);
            this.textBoxStop.Size = new Size(85, 23);
            this.textBoxStop.Text = "5";
            this.groupBoxInput.Controls.Add(this.labelStart);
            this.groupBoxInput.Controls.Add(this.textBoxStart);
            this.groupBoxInput.Controls.Add(this.labelStop);
            this.groupBoxInput.Controls.Add(this.textBoxStop);

            this.buttonCalculate.Text = "Выполнить";
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Location = new Point(12, 164);
            this.buttonCalculate.Size = new Size(112, 29);
            this.buttonCalculate.Click += this.buttonCalculate_Click;
            this.buttonHelp.Text = "Справка";
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Location = new Point(132, 164);
            this.buttonHelp.Size = new Size(85, 29);
            this.buttonHelp.Click += this.buttonHelp_Click;

            this.groupBoxOutput.Text = "Вывод данных";
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Location = new Point(12, 201);
            this.groupBoxOutput.Size = new Size(592, 284);
            this.groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.groupBoxOutput.Padding = new Padding(12);
            this.dataGridViewResult.Name = "dataGridViewResult";
            this.dataGridViewResult.ReadOnly = true;
            this.dataGridViewResult.AllowUserToAddRows = false;
            this.dataGridViewResult.AllowUserToDeleteRows = false;
            this.dataGridViewResult.RowHeadersVisible = false;
            this.dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnArgument_MDA",
                HeaderText = "x",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            this.dataGridViewResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnFunction_MDA",
                HeaderText = "F(x)",
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }
            });
            this.dataGridViewResult.Dock = DockStyle.Fill;
            this.groupBoxOutput.Controls.Add(this.dataGridViewResult);

            this.AcceptButton = this.buttonCalculate;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(616, 497);
            this.MinimumSize = new Size(500, 370);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 2 | Вариант 28 | Моторин Д. А.";
            this.Controls.Add(this.groupBoxCondition);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.buttonCalculate);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.groupBoxOutput);
            this.ResumeLayout(false);
        }
    }
}

