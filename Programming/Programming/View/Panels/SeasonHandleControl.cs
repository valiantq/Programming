using Programming.Model;

namespace Programming.View.Panels;

public partial class SeasonHandleControl : UserControl
{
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
        }
    }

    /// <summary>
    /// Меняет цвет некоторых элементов на указанный.
    /// </summary>
    private void ChangeColor(Color color)
    {
        // TODO: Реализовать с помощью событий
    }
}
