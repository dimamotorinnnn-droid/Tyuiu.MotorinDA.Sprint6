namespace Tyuiu.MotorinDA.Sprint6.TaskReview;

internal sealed class FormCalculator_MDA : Form
{
    private readonly Calculator calculator = new();
    private readonly TextBox textBoxDisplay_MDA = new()
    {
        Name = "textBoxDisplay_MDA",
        AccessibleName = "Результат",
        Text = "0",
        ReadOnly = true,
        TextAlign = HorizontalAlignment.Right,
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.White,
        ForeColor = Color.FromArgb(25, 42, 56),
        Dock = DockStyle.Fill,
        Margin = new Padding(4, 4, 4, 12),
        TabStop = false
    };

    private static readonly (char Key, string Name, string Label)[] Keys =
    [
        ('C', "Clear", "Сброс"), ('⌫', "Backspace", "Удалить символ"), ('%', "Percent", "Процент"), ('÷', "Divide", "Деление"),
        ('7', "Seven", "Семь"), ('8', "Eight", "Восемь"), ('9', "Nine", "Девять"), ('×', "Multiply", "Умножение"),
        ('4', "Four", "Четыре"), ('5', "Five", "Пять"), ('6', "Six", "Шесть"), ('−', "Subtract", "Вычитание"),
        ('1', "One", "Один"), ('2', "Two", "Два"), ('3', "Three", "Три"), ('+', "Add", "Сложение"),
        ('±', "Sign", "Сменить знак"), ('0', "Zero", "Ноль"), (',', "Decimal", "Дробная часть"), ('=', "Equals", "Равно")
    ];

    public FormCalculator_MDA()
    {
        Name = nameof(FormCalculator_MDA);
        Text = "Калькулятор";
        ClientSize = new Size(420, 400);
        MinimumSize = new Size(350, 370);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(239, 244, 246);
        KeyPreview = true;
        KeyPress += Calculator_KeyPress;
        KeyDown += Calculator_KeyDown;
        textBoxDisplay_MDA.Font = new Font(Font.FontFamily, 21);

        var tableLayoutPanelKeys_MDA = new TableLayoutPanel
        {
            Name = "tableLayoutPanelKeys_MDA",
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 6,
            Padding = new Padding(14)
        };
        tableLayoutPanelKeys_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        for (int i = 0; i < tableLayoutPanelKeys_MDA.ColumnCount; i++)
        {
            tableLayoutPanelKeys_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }
        for (int i = 1; i < tableLayoutPanelKeys_MDA.RowCount; i++)
        {
            tableLayoutPanelKeys_MDA.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        }

        tableLayoutPanelKeys_MDA.Controls.Add(textBoxDisplay_MDA, 0, 0);
        tableLayoutPanelKeys_MDA.SetColumnSpan(textBoxDisplay_MDA, 4);
        for (int i = 0; i < Keys.Length; i++)
        {
            (char key, string name, string label) = Keys[i];
            var button_MDA = new Button
            {
                Name = $"button{name}_MDA",
                Text = key == 'C' ? "AC" : key.ToString(),
                AccessibleName = label,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = key == '=' ? Color.FromArgb(0, 100, 105) :
                    char.IsDigit(key) || key == ',' ? Color.White : Color.FromArgb(217, 232, 235),
                ForeColor = key == '=' ? Color.White : Color.FromArgb(25, 42, 56)
            };
            button_MDA.FlatAppearance.BorderColor = Color.FromArgb(182, 203, 208);
            button_MDA.Click += (_, _) => Press(key);
            tableLayoutPanelKeys_MDA.Controls.Add(button_MDA, i % 4, i / 4 + 1);
        }

        Controls.Add(tableLayoutPanelKeys_MDA);
    }

    private void Press(char key)
    {
        calculator.Press(key);
        textBoxDisplay_MDA.Text = calculator.Display;
        textBoxDisplay_MDA.SelectionStart = textBoxDisplay_MDA.TextLength;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == System.Windows.Forms.Keys.Enter)
        {
            Press('=');
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Calculator_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == System.Windows.Forms.Keys.Escape)
        {
            Press('C');
            e.SuppressKeyPress = true;
        }
    }

    private void Calculator_KeyPress(object? sender, KeyPressEventArgs e)
    {
        char mapped = e.KeyChar switch
        {
            '.' => ',',
            '-' => '−',
            '*' => '×',
            '/' => '÷',
            '\b' => '⌫',
            _ => e.KeyChar
        };

        if (mapped is >= '0' and <= '9' or ',' or '+' or '−' or '×' or '÷' or '=' or '%' or '⌫')
        {
            Press(mapped);
            e.Handled = true;
        }
    }
}
