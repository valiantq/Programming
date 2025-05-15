namespace RoutesManager.View;
using RoutesManager.Model;

public partial class MainForm : Form
{
    /// <summary>
    /// Список маршрутов.
    /// </summary>
    private List<Route> _routes = [];

    /// <summary>
    /// Выбранный маршрут.
    /// </summary>
    private Route? _selectedRoute;

    /// <summary>
    /// Возвращает или задает выбранный маршрут.
    /// </summary>
    private Route? SelectedRoute
    {
        get => _selectedRoute;
        set
        {
            if (value == _selectedRoute) return;
            _selectedRoute = value;
            // Вывод данных
        }
    }

    public MainForm()
    {
        InitializeComponent();

        for (int i = 0; i < 10; i++)
        {
            AddRandomRoute(new object(), new EventArgs());
        }

        SelectedRoute = _routes[0];

        routeInfoControl1.OnFromCityChaned += ChangeFromCity;
    }

    private void UpdateRoutesList()
    {
        RoutesListBox.Items.Clear();
        foreach (Route route in _routes)
        {
            RoutesListBox.Items.Add(route);
        }
    }

    private void AddRandomRoute(object sender, EventArgs e)
    {
        _routes.Add(RoutesFactory.RandomRoute());
        UpdateRoutesList();
    }

    private void RemoveSelectedRoute(object sender, EventArgs e)
    {
        int selectedIndex = RoutesListBox.SelectedIndex;
        if (selectedIndex == -1) return;

        _routes.RemoveAt(selectedIndex);
        UpdateRoutesList();

        if (_routes.Count == 0) return;
        if (selectedIndex == _routes.Count)
        {
            selectedIndex -= 1;
        }
        RoutesListBox.SelectedIndex = selectedIndex;
    }

    private void RoutesListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RoutesListBox.SelectedIndex == -1) return;
        SelectedRoute = (Route?)RoutesListBox.SelectedItem;
    }

    private void ChangeFromCity(string city)
    {
        if (SelectedRoute is null) return;

        SelectedRoute.DepartureAirport = city;
        AddRandomRoute(new object(), new EventArgs());
    }
}