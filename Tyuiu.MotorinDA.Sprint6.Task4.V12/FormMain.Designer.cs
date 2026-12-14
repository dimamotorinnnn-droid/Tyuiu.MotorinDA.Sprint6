using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task4.V12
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
        private TextBox textBoxResult;
        private Button buttonCalculate;
        private Button buttonHelp;
        private Button buttonSave_MDA;
        private FunctionPlot_MDA functionPlot_MDA;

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
            this.textBoxResult = new TextBox();
            this.buttonCalculate = new Button();
            this.buttonHelp = new Button();
            this.buttonSave_MDA = new Button();
            this.functionPlot_MDA = new FunctionPlot_MDA();
            this.SuspendLayout();

            this.groupBoxCondition.Text = "Условие";
            this.groupBoxCondition.Name = "groupBoxCondition";
            this.groupBoxCondition.Location = new Point(12, 12);
            this.groupBoxCondition.Size = new Size(766, 68);
            this.groupBoxCondition.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.labelCondition.Text = "F(x) = sin(x) + 2 / (3x + 0,5) − 2cos(x) × 2x. Шаг 1.";
            this.labelCondition.AutoSize = true;
            this.labelCondition.Location = new Point(12, 28);
            this.groupBoxCondition.Controls.Add(this.labelCondition);

            this.groupBoxInput.Text = "Ввод данных";
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Location = new Point(12, 88);
            this.groupBoxInput.Size = new Size(766, 66);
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

            this.buttonSave_MDA.Name = "buttonSave_MDA";
            this.buttonSave_MDA.Text = "Сохранить";
            this.buttonSave_MDA.Location = new Point(225, 164);
            this.buttonSave_MDA.Size = new Size(100, 29);
            this.buttonSave_MDA.Enabled = false;
            this.buttonSave_MDA.Click += this.buttonSave_Click;

            this.groupBoxOutput.Text = "Вывод данных";
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Location = new Point(12, 201);
            this.groupBoxOutput.Size = new Size(766, 284);
            this.groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.groupBoxOutput.Padding = new Padding(12);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.Multiline = true;
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = ScrollBars.Both;
            this.textBoxResult.WordWrap = false;
            this.textBoxResult.Font = new Font("Consolas", 10F);
            this.textBoxResult.Dock = DockStyle.Left;
            this.textBoxResult.Width = 256;
            this.functionPlot_MDA.Name = "functionPlot_MDA";
            this.functionPlot_MDA.Dock = DockStyle.Fill;
            this.groupBoxOutput.Controls.Add(this.functionPlot_MDA);
            this.groupBoxOutput.Controls.Add(this.textBoxResult);

            this.AcceptButton = this.buttonCalculate;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(790, 497);
            this.MinimumSize = new Size(650, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 4 | Вариант 12 | Моторин Д. А.";
            this.Controls.Add(this.groupBoxCondition);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.buttonCalculate);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonSave_MDA);
            this.Controls.Add(this.groupBoxOutput);
            this.ResumeLayout(false);
        }
    }
}

