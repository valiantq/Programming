using RoutesManager.Model;
using System.ComponentModel;

namespace RoutesManager.View.Panels;

/// <summary>
/// Панель редактирования маршрута.
/// </summary>
public partial class RouteInfoControl : UserControl
{
    /// <summary>
    /// Выбранный маршрут.
    /// </summary>
    private Route? _selectedRoute;

    /// <summary>
    /// Возвращает или задает выбранный маршрут.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Route? SelectedRoute
    {
        get => _selectedRoute;
        set
        {
            if (value == _selectedRoute) return;
            _selectedRoute = value;

            if (value != null) ShowRouteInfo(value);
            else ClearRouteInfo();
        }
    }

    /// <summary>
    /// Событие, вызываемое по завршению редактироания маршрута.
    /// </summary>
    public event Action<Route>? OnRouteEdited;

    /// <summary>
    /// Создает экземпляр контрола.
    /// </summary>
    public RouteInfoControl()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Выводит на экран информацию о маршруте.
    /// </summary>
    private void ShowRouteInfo(Route route)
    {

    }

    /// <summary>
    /// Убирает с экрана информацию о маршруте.
    /// </summary>
    private void ClearRouteInfo()
    {

    }

    /// <summary>
    /// Разрешает редактирование маршрута.
    /// </summary>
    public void ToEditMode()
    {

    }

    /// <summary>
    /// Запрещает редактирование маршрута.
    /// </summary>
    public void ToViewMode()
    {

    }

    /// <summary>
    /// Применяет изменения свойств маршрута.
    /// </summary>
    private void AcceptButton_Click(object sender, EventArgs e)
    {
        //

        ToViewMode();
    }

    /// <summary>
    /// Отменяет изменения свойств маршрута.
    /// </summary>
    private void CancelButton_Click(object sender, EventArgs e)
    {
        //

        ToViewMode();
    }
}