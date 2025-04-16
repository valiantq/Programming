using Programming.Model;

namespace Programming.View.Panels;

public partial class EnumsListControl : UserControl
{
    /// <summary>
    /// Список с названиями перечислений для вывода.
    /// </summary>
    private readonly string[] _enums =
    [
        nameof(MyColor),
        nameof(Season),
        nameof(CinemaGenre),
        nameof(PhoneMaker),
        nameof(Weekday),
        nameof(StudyForm)
    ];

    public EnumsListControl()
    {
        InitializeComponent();

        EnumsListBox.Items.AddRange(_enums);
    }

    /// <summary>
    /// Выводит элементы выбранного перечисления в ValuesListBox.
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
    /// Выводит число соответствующее выбранному значению из перечисления.
    /// </summary>
    private void ShowIntValue(object sender, EventArgs e)
    {
        object? selectedValue = ValuesListBox.SelectedItem;
        if (selectedValue is null) return;

        IntValueTextBox.Text = ((int)selectedValue).ToString();
    }

    /// <summary>
    /// Возвращает тип перечисления выбранного в указанном ListBox.
    /// </summary>
    private static Type? GetSelectedEnum(ListBox listBox)
    {
        string selectedTypeName = "Programming.Model." +
            (string?)listBox.SelectedItem;

        return Type.GetType(selectedTypeName);
    }
}
