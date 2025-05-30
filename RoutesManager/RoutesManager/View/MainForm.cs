using RoutesManager.Model;
using System.ComponentModel;

namespace RoutesManager.View;

public partial class MainForm : Form
{
    /// <summary>
    /// Список маршрутов.
    /// </summary>
    private List<Route> Routes { get; set; } = [];

    /// <summary>
    /// Выбранный маршрут.
    /// </summary>
    private Route? _selectedRoute;

    /// <summary>
    /// Возвращает и задает выбранный маршрут.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Route? SelectedRoute
    {
        get => _selectedRoute;
        set
        {
            _selectedRoute = value;
            RouteEditor.SelectedRoute = value;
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
        RoutesListBox.SelectedIndex = 0;

        RouteEditor.OnEditingAcepted += AcceptEdit;
        RouteEditor.OnEditingCanceled += CancelEdit;
    }
    /// <summary>
    /// Обрабатывает выбор маршрута в списке.
    /// </summary>
    private void RouteSelect(object sender, EventArgs e)
    {
        int i = RoutesListBox.SelectedIndex;
        if (i < 0)
        {
            SelectedRoute = null;
            MessageBox.Show("");
        }
        else
        {
            SelectedRoute = Routes[i];
        }
    }

    /// <summary>
    /// Обновляет список маршрутов на форме.
    /// </summary>
    private void UpdateRoutesList()
    {
        RoutesListBox.Items.Clear();
        foreach (Route route in Routes)
        {
            RoutesListBox.Items.Add(route);
        }
    }

    /// <summary>
    /// Добавляет случайный маршрут.
    /// </summary>
    private void AddRandomRoute(object sender, EventArgs e)
    {
        Routes.Add(RoutesFactory.RandomRoute());
        UpdateRoutesList();
        RoutesListBox.SelectedIndex = RoutesListBox.Items.Count - 1;
    }

    /// <summary>
    /// Удаляет выбранный маршрут.
    /// </summary>
    private void RemoveSelectedRoute(object sender, EventArgs e)
    {
        int i = RoutesListBox.SelectedIndex;
        if (i == -1) return;

        Routes.RemoveAt(i);

        UpdateRoutesList();
        if (i == Routes.Count)
        {
            i -= 1;
        }
        RoutesListBox.SelectedIndex = i;
        if (Routes.Count == 0)
        {
            SelectedRoute = null;
        }
    }

    /// <summary>
    /// Очищает список маршрутов.
    /// </summary>
    private void ClearRoutesList(object sender, EventArgs e)
    {
        if (MessageBox.Show("Delete all routes?", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
        {
            Routes = [];
            UpdateRoutesList();
            SelectedRoute = null;
        }
    }

    /// <summary>
    /// Обрабатывает смену выбранного в списке маршрута.
    /// </summary>
    private void RoutesListBox_SelectedValueChanged(object sender, EventArgs e)
    {
        SelectedRoute = (Route?)RoutesListBox.SelectedItem;
    }

    /// <summary>
    /// Заменяет выбранный маршрут отредактированным.
    /// </summary>
    private void AcceptEdit(Route route)
    {
        ArgumentNullException.ThrowIfNull(SelectedRoute);
        Routes[Routes.IndexOf(SelectedRoute)] = route;
        SelectedRoute = route;
        UpdateRoutesList();
    }

    /// <summary>
    /// Отменяет редактирование маршрута.
    /// </summary>
    private void CancelEdit()
    {
        SelectedRoute = _selectedRoute;
    }
}