using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MotorinDA.Sprint6.Task6.V19.Lib;

namespace Tyuiu.MotorinDA.Sprint6.Task6.V19;

public sealed class FormMain : Form
{
    private readonly TextBox textBoxIn_MDA = CreateTextBox("textBoxIn_MDA", "Исходный текст");
    private readonly TextBox textBoxOut_MDA = CreateTextBox("textBoxOut_MDA", "Слова с латинской l");

    public FormMain()
    {
        Name = nameof(FormMain);
        Text = "Спринт 6 | Таск 6 | Вариант 19 | Моторин Д. А.";
        ClientSize = new Size(760, 420);
        MinimumSize = new Size(560, 320);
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
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelMain_MDA.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var labelCondition_MDA = new Label
        {
            Name = "labelCondition_MDA",
            Text = "Откройте текстовый файл. Справа появятся слова со строчной латинской l.",
            AutoSize = true
        };
        tableLayoutPanelMain_MDA.Controls.Add(labelCondition_MDA, 0, 0);
        tableLayoutPanelMain_MDA.SetColumnSpan(labelCondition_MDA, 2);

        var buttonOpen_MDA = new Button { Name = "buttonOpen_MDA", Text = "Открыть файл", AutoSize = true };
        buttonOpen_MDA.Click += OpenFile_Click;
        tableLayoutPanelMain_MDA.Controls.Add(buttonOpen_MDA, 0, 1);
        tableLayoutPanelMain_MDA.Controls.Add(CreateGroup("groupBoxInput_MDA", "Исходный текст", textBoxIn_MDA), 0, 2);
        tableLayoutPanelMain_MDA.Controls.Add(CreateGroup("groupBoxOutput_MDA", "Результат", textBoxOut_MDA), 1, 2);

        AcceptButton = buttonOpen_MDA;
        Controls.Add(tableLayoutPanelMain_MDA);
    }

    private void OpenFile_Click(object sender, EventArgs e)
    {
        using var openFileDialogText_MDA = new OpenFileDialog
        {
            Title = "Открыть исходный текст",
            FileName = "InPutFileTask6V19.txt",
            InitialDirectory = AppContext.BaseDirectory,
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
        };
        if (openFileDialogText_MDA.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            LoadFile(openFileDialogText_MDA.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось открыть файл",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadFile(string path)
    {
        string text = File.ReadAllText(path);
        string result = DataService.CollectWords(text);
        textBoxIn_MDA.Text = text;
        textBoxOut_MDA.Text = result;
    }

    private static TextBox CreateTextBox(string name, string label)
    {
        return new TextBox
        {
            Name = name,
            AccessibleName = label,
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical
        };
    }

    private static GroupBox CreateGroup(string name, string title, Control content)
    {
        var group = new GroupBox { Name = name, Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
        group.Controls.Add(content);
        return group;
    }
}
