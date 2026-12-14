using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task7.V5.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task7.V5;

public sealed class FormMain : Form
{
    private int[,] result;
    private readonly Button buttonSave_MDA = new() { Name = "buttonSave_MDA", Text = "Сохранить", AutoSize = true, Enabled = false };
    private readonly DataGridView dataGridViewIn = CreateGrid("dataGridViewIn", "Исходная матрица");
    private readonly DataGridView dataGridViewOut = CreateGrid("dataGridViewOut", "Результат");

    public FormMain()
    {
        Name = nameof(FormMain);
        Text = "Спринт 6 | Таск 7 | Вариант 5 | Моторин Д. А.";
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
            Text = "Заменить числа меньше 2 в последнем столбце на 2.",
            AutoSize = true
        };
        tableLayoutPanelMain_MDA.Controls.Add(labelCondition_MDA, 0, 0);
        tableLayoutPanelMain_MDA.SetColumnSpan(labelCondition_MDA, 2);
        tableLayoutPanelMain_MDA.Controls.Add(
            CreateGroup("groupBoxSource_MDA", "Исходная матрица", dataGridViewIn), 0, 1);
        tableLayoutPanelMain_MDA.Controls.Add(
            CreateGroup("groupBoxResult_MDA", "Результат", dataGridViewOut), 1, 1);

        var buttonOpen_MDA = new Button { Name = "buttonOpen_MDA", Text = "Открыть CSV", AutoSize = true };
        buttonOpen_MDA.Click += OpenFile_Click;
        buttonSave_MDA.Click += SaveFile_Click;
        var buttonHelp_MDA = new Button { Name = "buttonHelp_MDA", Text = "Справка", AutoSize = true };
        buttonHelp_MDA.Click += (_, _) => MessageBox.Show(this,
            "Откройте CSV с матрицей, затем сохраните результат.", "Справка");

        var flowLayoutPanelActions_MDA = new FlowLayoutPanel
        {
            Name = "flowLayoutPanelActions_MDA",
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        flowLayoutPanelActions_MDA.Controls.AddRange(new Control[] { buttonOpen_MDA, buttonSave_MDA, buttonHelp_MDA });
        tableLayoutPanelMain_MDA.Controls.Add(flowLayoutPanelActions_MDA, 0, 2);
        tableLayoutPanelMain_MDA.SetColumnSpan(flowLayoutPanelActions_MDA, 2);

        AcceptButton = buttonOpen_MDA;
        Controls.Add(tableLayoutPanelMain_MDA);

    }

    private void OpenFile_Click(object sender, EventArgs e)
    {
        using var openFileDialog = new OpenFileDialog
        {
            FileName = "InPutFileTask7V5.csv",
            InitialDirectory = AppContext.BaseDirectory,
            Filter = "Файлы CSV (*.csv)|*.csv"
        };
        if (openFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            LoadFile(openFileDialog.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось открыть CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadFile(string path)
    {
        int[,] original = DataService.ReadMatrix(path);
        result = DataService.ReplaceLastColumn(original);
        DisplayMatrix(dataGridViewIn, original);
        DisplayMatrix(dataGridViewOut, result);
        buttonSave_MDA.Enabled = true;
    }

    private void SaveFile_Click(object sender, EventArgs e)
    {
        using var saveFileDialog = new SaveFileDialog
        {
            FileName = "OutPutFileTask7.csv",
            DefaultExt = "csv",
            Filter = "Файлы CSV (*.csv)|*.csv"
        };
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            DataService.SaveMatrix(saveFileDialog.FileName, result);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось сохранить CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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
        grid.Columns.Clear();
        for (int column = 0; column < matrix.GetLength(1); column++)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = $"columnValue{column + 1}_MDA",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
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

