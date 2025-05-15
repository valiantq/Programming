namespace RoutesManager.View.Panels;
using RoutesManager.Model;

public partial class RouteInfoControl : UserControl
{
    public event Action<string> OnFromCityChaned;

    public RouteInfoControl()
    {
        InitializeComponent();
    }

    private void FromTextBox_TextChanged(object sender, EventArgs e)
    {
        try
        {
            OnFromCityChaned?.Invoke(FromTextBox.Text);
            FromTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            FromTextBox.BackColor = Color.LightPink;
        }
    }

    private void ToTextBox_TextChanged(object sender, EventArgs e)
    {
        //
    }
}