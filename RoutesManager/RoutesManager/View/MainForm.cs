using RoutesManager.Model;

namespace RoutesManager.View;

public partial class MainForm : Form
{
    /// <summary>
    /// Список маршрутов.
    /// </summary>
    private List<Route> _routes = [];

    /// <summary>
    /// Возвращает или задает выбранный маршрут.
    /// </summary>
    private Route? SelectedRoute
    {
        get => RouteInfoControl.SelectedRoute;
        set
        {
            if (value == RouteInfoControl.SelectedRoute) return;
            RouteInfoControl.SelectedRoute = value;
        }
    }

    /// <summary>
    /// Создает экземпляр формы.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();

        for (int i = 0; i < 10; i++)
        {
            AddRandomRoute(new object(), new EventArgs());
        }

        SelectedRoute = _routes[0];

        RouteInfoControl.OnRouteEdited += SelectedRouteEdited;
    }

    /// <summary>
    /// Обновляет список маршрутов на форме.
    /// </summary>
    private void UpdateRoutesList()
    {
        RoutesListBox.Items.Clear();
        foreach (Route route in _routes)
        {
            RoutesListBox.Items.Add(route);
        }
    }

    /// <summary>
    /// Добавляет случайный маршрут.
    /// </summary>
    private void AddRandomRoute(object sender, EventArgs e)
    {
        _routes.Add(RoutesFactory.RandomRoute());
        UpdateRoutesList();
    }

    /// <summary>
    /// Удаляет выбранный маршрут.
    /// </summary>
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

    /// <summary>
    /// Обрабатывает смену выбранного в списке маршрута.
    /// </summary>
    private void RoutesListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RoutesListBox.SelectedIndex == -1) return;
        SelectedRoute = (Route?)RoutesListBox.SelectedItem;
    }

    /// <summary>
    /// Принимает изменения в отредактированном маршруте.
    /// </summary>
    /// <param name="route"></param>
    private void SelectedRouteEdited(Route route)
    {
        SelectedRoute = route;
    }

    /// <summary>
    /// Очищает список маршрутов.
    /// </summary>
    private void ClearRoutesList(object sender, EventArgs e)
    {
        if (MessageBox.Show("Delete all routes?", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
        {
            _routes = [];
            UpdateRoutesList();
        }
    }
}