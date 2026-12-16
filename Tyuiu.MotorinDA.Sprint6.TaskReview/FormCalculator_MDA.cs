namespace Tyuiu.MotorinDA.Sprint6.TaskReview;

public sealed partial class FormCalculator_MDA : Form
{
    private readonly Calculator calculator = new();
    public FormCalculator_MDA()
    {
        InitializeComponent();
    }

    private void CalculatorButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: string { Length: 1 } key })
        {
            Press(key[0]);
        }
    }

    private void Press(char key)
    {
        calculator.Press(key);
        textBoxDisplay_MDA.Text = calculator.Display;
        textBoxDisplay_MDA.SelectionStart = textBoxDisplay_MDA.TextLength;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter)
        {
            Press('=');
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Calculator_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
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
