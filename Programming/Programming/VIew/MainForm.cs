namespace Programming;
using Programming.Model;


public partial class MainForm : Form
{
    /// <summary>
    /// Меняет цвет заднего фона в зависимости от нового времени года
    /// </summary>
    private void ChangeSeasonTheme(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                BackColor = Color.Green;
                MessageBox.Show("Скоро лето!", "Настало новое время года");
                break;

            case Season.Summer:
                BackColor = Color.Yellow;
                MessageBox.Show("Ура! Солнце!", "Настало новое время года");
                break;

            case Season.Autumn:
                BackColor = Color.Orange;
                MessageBox.Show("Опять эта учеба((", "Настало новое время года");
                break;

            case Season.Winter:
                BackColor = Color.LightBlue;
                MessageBox.Show("Коньки, лыжи и новый год!", "Настало новое время года");
                break;
        }
    }

    public MainForm()
    {
        InitializeComponent();

        seasonHandleControl.OnSeasonChaned += ChangeSeasonTheme;
    }
}
