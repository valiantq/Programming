using Programming.Model;
namespace Programming;

public partial class MainForm : Form
{
    /// <summary>
    /// —писок с названи€ми перечислений из Model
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
    /// —оздает главную форму и запускает приложение
    /// </summary>
    public MainForm()
    {
        InitializeComponent();

        foreach (string enumType in myEnums)
        {
            EnumsListBox.Items.Add(enumType);
        }
    }

    /// <summary>
    /// ¬ыводит элементы выбранного перечислени€ в ValuesListBox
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
    /// ¬ыводит число соответствующее выбранному значению из перечислени€
    /// </summary>
    private void ShowIntValue(object sender, EventArgs e)
    {
        object? selectedValue = ValuesListBox.SelectedItem;
        if (selectedValue is null) return;

        IntValueTextBox.Text = ((int)selectedValue).ToString();
    }

    /// <summary>
    /// ¬озвращает тип перечислени€ выбранного в указанном ListBox
    /// </summary>
    private static Type? GetSelectedEnum(ListBox listBox)
    {
        string selectedTypeName = "Programming.Model." +
            (string?)listBox.SelectedItem;

        return Type.GetType(selectedTypeName);
    }
}
