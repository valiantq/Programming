using Programming.Model;
namespace Programming;

public partial class MainForm : Form
{
    /// <summary>
    /// Список с названиями перечислений из Model
    /// </summary>
    private readonly string[] myEnums =
    [
        nameof(MyColor),
        nameof(Season),
        nameof(CinemaGenre),
        nameof(PhoneMaker),
        nameof(Weekday),
        nameof(StudyForm)
    ];

    /// <summary>
    /// Создает главную форму и запускает приложение
    /// </summary>
    public MainForm()
    {
        InitializeComponent();

        EnumsListBox.Items.AddRange(myEnums);

        foreach (var value in Enum.GetValues(typeof(Season)))
        {
            SeasonHandleComboBox.Items.Add(value);
        }
        SeasonHandleComboBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Выводит элементы выбранного перечисления в ValuesListBox
    /// </summary>
    private void ShowEnumValues(object sender, EventArgs e)
    {
        Type? selectedEnum = GetSelectedEnum(EnumsListBox);
        if (selectedEnum is null) return;

        ValuesListBox.Items.Clear();
        foreach (object value in Enum.GetValues(selectedEnum))
        {
            ValuesListBox.Items.Add(value);
        }
    }

    /// <summary>
    /// Выводит число соответствующее выбранному значению из перечисления
    /// </summary>
    private void ShowIntValue(object sender, EventArgs e)
    {
        object? selectedValue = ValuesListBox.SelectedItem;
        if (selectedValue is null) return;

        IntValueTextBox.Text = ((int)selectedValue).ToString();
    }

    /// <summary>
    /// Возвращает тип перечисления выбранного в указанном ListBox
    /// </summary>
    private static Type? GetSelectedEnum(ListBox listBox)
    {
        string selectedTypeName = "Programming.Model." +
            (string?)listBox.SelectedItem;

        return Type.GetType(selectedTypeName);
    }

    /// <summary>
    /// Парсит к дню недели значение, введенное в текстовое поле 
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

    /// <summary>
    /// Выполняет некоторые видимые пользователем действия,<br/>
    /// в зависимости от выбранного времени года
    /// </summary>
    private void ChangeSeason(object sender, EventArgs e)
    {
        switch (SeasonHandleComboBox.SelectedItem)
        {
            case Season.Spring:
                ChangeColor(Color.LightGreen);
                MessageBox.Show("Скоро лето!", "Настало новое время года");
                break;

            case Season.Summer:
                ChangeColor(Color.Yellow);
                MessageBox.Show("Ура! Солнце!", "Настало новое время года");
                break;

            case Season.Autumn:
                ChangeColor(Color.Orange);
                MessageBox.Show("Опять эта учеба((", "Настало новое время года");
                break;

            case Season.Winter:
                ChangeColor(Color.LightBlue);
                MessageBox.Show("Коньки, лыжи и новый год!", "Настало новое время года");
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Меняет звет некоторых элементов на указанный
    /// </summary>
    private void ChangeColor(Color color)
    {
        this.BackColor = color;
        EnumsPage.BackColor = color;
    }
}
