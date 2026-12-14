using System.Globalization;

namespace Tyuiu.MotorinDA.Sprint6.TaskReview;

internal sealed class Calculator
{
    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("ru-RU");
    private decimal left;
    private char? pendingOperation;
    private bool startNewEntry;

    public string Display { get; private set; } = "0";

    public void Press(char key)
    {
        if (key == 'C')
        {
            Reset();
            return;
        }

        if (Display == "Ошибка")
        {
            if (key is not (>= '0' and <= '9' or ','))
            {
                return;
            }

            Reset();
        }

        try
        {
            switch (key)
            {
                case >= '0' and <= '9':
                case ',':
                    EnterDigit(key);
                    break;
                case '⌫':
                    if (!startNewEntry)
                    {
                        Display = Display.Length == 1 || (Display.Length == 2 && Display[0] == '-')
                            ? "0"
                            : Display[..^1];
                    }
                    break;
                case '±':
                    if (startNewEntry && pendingOperation.HasValue)
                    {
                        Display = "-0";
                        startNewEntry = false;
                    }
                    else if (Display != "0")
                    {
                        Display = Display[0] == '-' ? Display[1..] : "-" + Display;
                    }
                    break;
                case '%':
                    ApplyPercent();
                    break;
                case '+':
                case '−':
                case '×':
                case '÷':
                    SetOperation(key);
                    break;
                case '=':
                    if (pendingOperation.HasValue && !startNewEntry)
                    {
                        Display = Format(Calculate(left, ReadDisplay(), pendingOperation.Value));
                        pendingOperation = null;
                        startNewEntry = true;
                    }
                    break;
            }
        }
        catch (ArithmeticException)
        {
            Reset();
            Display = "Ошибка";
        }
    }

    private void EnterDigit(char key)
    {
        if (startNewEntry)
        {
            Display = "0";
            startNewEntry = false;
        }

        if (key == ',')
        {
            if (!Display.Contains(','))
            {
                Display += ',';
            }

            return;
        }

        if (Display.Count(char.IsDigit) < 28)
        {
            Display = Display switch
            {
                "0" => key.ToString(),
                "-0" => "-" + key,
                _ => Display + key
            };
        }
    }

    private void SetOperation(char operation)
    {
        if (pendingOperation.HasValue && !startNewEntry)
        {
            Display = Format(Calculate(left, ReadDisplay(), pendingOperation.Value));
        }

        left = ReadDisplay();
        pendingOperation = operation;
        startNewEntry = true;
    }

    private void ApplyPercent()
    {
        if (pendingOperation.HasValue && startNewEntry)
        {
            return;
        }

        decimal percentage = ReadDisplay() / 100m;
        if (pendingOperation is '+' or '−')
        {
            percentage *= left;
        }

        Display = Format(percentage);
    }

    private void Reset()
    {
        Display = "0";
        left = 0;
        pendingOperation = null;
        startNewEntry = false;
    }

    private decimal ReadDisplay() => decimal.Parse(Display.TrimEnd(','), DisplayCulture);

    private static string Format(decimal value) => value.ToString("0.############################", DisplayCulture);

    private static decimal Calculate(decimal first, decimal second, char operation) => operation switch
    {
        '+' => first + second,
        '−' => first - second,
        '×' => first * second,
        '÷' => first / second,
        _ => throw new ArgumentOutOfRangeException(nameof(operation))
    };
}
