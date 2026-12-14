using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task5.V21.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task5.V21;

public sealed class FormMain : Form
{
    private readonly DataGridView dataGridViewInput_MDA = CreateGrid("dataGridViewInput_MDA", "Исходные числа");
    private readonly DataGridView dataGridViewResult_MDA = CreateGrid("dataGridViewResult_MDA", "Числа, кратные 3");
    private readonly MultiplesChart_MDA chartMultiples_MDA = new()
    {
        Name = "chartMultiples_MDA",
        AccessibleName = "Диаграмма чисел, кратных 3",
        Dock = DockStyle.Fill
    };

    public FormMain()
    {
        Name = nameof(FormMain);
        Text = "Спринт 6 | Таск 5 | Вариант 21 | Моторин Д. А.";
        ClientSize = new Size(740, 540);
        MinimumSize = new Size(550, 420);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        var tableLayoutPanelMain_MDA = new TableLayoutPanel
        {
            Name = "tableLayoutPanelMain_MDA",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12)
        };
        tableLayoutPanelMain_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tableLayoutPanelMain_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

        var labelCondition_MDA = new Label
        {
            Name = "labelCondition_MDA",
            Text = "Откройте InPutFileTask5V21.txt, чтобы найти числа, кратные трём.",
            AutoSize = true
        };
        tableLayoutPanelMain_MDA.Controls.Add(labelCondition_MDA, 0, 0);
        tableLayoutPanelMain_MDA.SetColumnSpan(labelCondition_MDA, 2);

        var buttonOpen_MDA = new Button { Name = "buttonOpen_MDA", Text = "Открыть файл", AutoSize = true };
        buttonOpen_MDA.Click += OpenFile_Click;
        tableLayoutPanelMain_MDA.Controls.Add(buttonOpen_MDA, 0, 1);
        tableLayoutPanelMain_MDA.Controls.Add(CreateGroup("groupBoxInput_MDA", "Исходные числа", dataGridViewInput_MDA), 0, 2);
        tableLayoutPanelMain_MDA.Controls.Add(CreateGroup("groupBoxResult_MDA", "Числа, кратные 3", dataGridViewResult_MDA), 1, 2);
        GroupBox groupBoxChart_MDA = CreateGroup("groupBoxChart_MDA", "Диаграмма", chartMultiples_MDA);
        tableLayoutPanelMain_MDA.Controls.Add(groupBoxChart_MDA, 0, 3);
        tableLayoutPanelMain_MDA.SetColumnSpan(groupBoxChart_MDA, 2);

        AcceptButton = buttonOpen_MDA;
        Controls.Add(tableLayoutPanelMain_MDA);
    }

    private void OpenFile_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            FileName = "InPutFileTask5V21.txt",
            InitialDirectory = AppContext.BaseDirectory,
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            LoadFile(dialog.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось открыть файл",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadFile(string path)
    {
        decimal[] numbers = new DataService().ReadNumbers(path);
        decimal[] multiples = DataService.GetMultiplesOfThree(numbers);
        FillGrid(dataGridViewInput_MDA, numbers);
        FillGrid(dataGridViewResult_MDA, multiples);
        chartMultiples_MDA.SetValues(multiples);
    }

    private static void FillGrid(DataGridView grid, decimal[] values)
    {
        grid.Rows.Clear();
        for (int i = 0; i < values.Length; i++)
        {
            grid.Rows.Add(i + 1, Math.Round(values[i], 3));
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
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "columnIndex_MDA", HeaderText = "№", FillWeight = 35
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "columnValue_MDA", HeaderText = "Значение",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "F3" }
        });
        return grid;
    }

    private static GroupBox CreateGroup(string name, string title, Control content)
    {
        var group = new GroupBox { Name = name, Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
        group.Controls.Add(content);
        return group;
    }
}

