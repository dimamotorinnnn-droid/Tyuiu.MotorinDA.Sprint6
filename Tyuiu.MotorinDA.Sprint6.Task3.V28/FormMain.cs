using System.Drawing;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task3.V28.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task3.V28;

public sealed class FormMain : Form
{
    private static readonly int[,] Source =
    {
        { -9, 8, 9, 16, -18 },
        { -13, -11, -20, -15, 9 },
        { 18, 13, -12, -15, -11 },
        { 10, -2, 19, -4, -10 },
        { 6, -20, -4, 13, -14 }
    };

    private readonly DataGridView dataGridViewSource_MDA = CreateGrid("dataGridViewSource_MDA", "Исходная матрица");
    private readonly DataGridView dataGridViewResult_MDA = CreateGrid("dataGridViewResult_MDA", "Результат");

    public FormMain()
    {
        Name = nameof(FormMain);
        Text = "Спринт 6 | Таск 3 | Вариант 28 | Моторин Д. А.";
        ClientSize = new Size(720, 350);
        MinimumSize = new Size(550, 310);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        var tableLayoutPanelMain_MDA = new TableLayoutPanel
        {
            Name = "tableLayoutPanelMain_MDA",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(12)
        };
        tableLayoutPanelMain_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tableLayoutPanelMain_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var labelCondition_MDA = new Label
        {
            Name = "labelCondition_MDA",
            Text = "Заменить чётные значения в четвёртой строке матрицы на 0.",
            AutoSize = true
        };
        tableLayoutPanelMain_MDA.Controls.Add(labelCondition_MDA, 0, 0);
        tableLayoutPanelMain_MDA.SetColumnSpan(labelCondition_MDA, 2);
        tableLayoutPanelMain_MDA.Controls.Add(
            CreateGroup("groupBoxSource_MDA", "Исходная матрица", dataGridViewSource_MDA), 0, 1);
        tableLayoutPanelMain_MDA.Controls.Add(
            CreateGroup("groupBoxResult_MDA", "Результат", dataGridViewResult_MDA), 1, 1);

        var buttonCalculate_MDA = new Button { Name = "buttonCalculate_MDA", Text = "Выполнить", AutoSize = true };
        buttonCalculate_MDA.Click += (_, _) => DisplayMatrix(dataGridViewResult_MDA, new DataService().Calculate(Source));
        var buttonHelp_MDA = new Button { Name = "buttonHelp_MDA", Text = "Справка", AutoSize = true };
        buttonHelp_MDA.Click += (_, _) => MessageBox.Show(this,
            "Нажмите «Выполнить», чтобы обработать исходную матрицу.", "Справка");

        var flowLayoutPanelActions_MDA = new FlowLayoutPanel
        {
            Name = "flowLayoutPanelActions_MDA",
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        flowLayoutPanelActions_MDA.Controls.AddRange(new Control[] { buttonCalculate_MDA, buttonHelp_MDA });
        tableLayoutPanelMain_MDA.Controls.Add(flowLayoutPanelActions_MDA, 0, 2);
        tableLayoutPanelMain_MDA.SetColumnSpan(flowLayoutPanelActions_MDA, 2);

        AcceptButton = buttonCalculate_MDA;
        Controls.Add(tableLayoutPanelMain_MDA);
        DisplayMatrix(dataGridViewSource_MDA, Source);
    }

    private static DataGridView CreateGrid(string name, string label)
    {
        var grid = new DataGridView
        {
            Name = name,
            AccessibleName = label,
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            ColumnHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        for (int column = 0; column < Source.GetLength(1); column++)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = $"columnValue{column + 1}_MDA",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        return grid;
    }

    private static GroupBox CreateGroup(string name, string title, Control grid)
    {
        var group = new GroupBox { Name = name, Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
        group.Controls.Add(grid);
        return group;
    }

    private static void DisplayMatrix(DataGridView grid, int[,] matrix)
    {
        grid.Rows.Clear();
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            var values = new object[matrix.GetLength(1)];
            for (int column = 0; column < values.Length; column++)
            {
                values[column] = matrix[row, column];
            }

            grid.Rows.Add(values);
        }
    }
}
