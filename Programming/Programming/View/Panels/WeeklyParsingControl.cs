using Programming.Model;

namespace Programming.View.Panels;

public partial class WeeklyParsingControl : UserControl
{
    public WeeklyParsingControl()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Парсит к дню недели значение, введенное в текстовое поле.
    /// </summary>
    private void ParseWeekday(object sender, EventArgs e)
    {
        string text = WeekdayParsingTextBox.Text;

        if (char.IsDigit(text[0]))
        {
            WeekdayParsingResultLabel.Text = "Нет такого дня недели";
            return;
        }

        if (Enum.TryParse(typeof(Weekday), text, out object? result))
        {
            WeekdayParsingResultLabel.Text = $"Это день недели ({result} = {(int)result})";
        }
        else
        {
            WeekdayParsingResultLabel.Text = "Нет такого дня недели";
        }
    }
}
