using Programming.Model;

namespace Programming.View.Panels;

public partial class SeasonHandleControl : UserControl
{
    /// <summary>
    /// Выполняется, когда нажата кнопка смены сезона
    /// </summary>
    public event Action<Season>? OnSeasonChaned;

    public SeasonHandleControl()
    {
        InitializeComponent();

        foreach (var value in Enum.GetValues(typeof(Season)))
        {
            SeasonHandleComboBox.Items.Add(value);
        }
        SeasonHandleComboBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Выполняет некоторые видимые пользователем действия,<br/>
    /// в зависимости от выбранного времени года.
    /// </summary>
    private void ChangeSeason(object sender, EventArgs e)
    {
        if (SeasonHandleComboBox.SelectedItem is null) return;

        OnSeasonChaned?.Invoke((Season)SeasonHandleComboBox.SelectedItem);
    }
}
