using RoutesManager.Model;
using System.ComponentModel;

namespace RoutesManager.View.Panels;

/// <summary>
/// Панель для редактирования маршрутов.
/// </summary>
public partial class RouteEditor : UserControl
{
    /// <summary>
    /// Показывает, редактируется ли маршрут в данный момент.
    /// </summary>
    private bool _inEditing;

    /// <summary>
    /// Показывает, редактируется ли маршрут в данный момент.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool InEditing
    {
        get => _inEditing;
        private set
        {
            if (value == true)
            {
                AllowEditing();
            }
            else
            {
                AllowOnlyView();
            }
            _inEditing = value;
        }
    }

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
            if (value is null)
            {
                _selectedRoute = null;
                ClearRouteInfo();
            }
            else
            {
                _selectedRoute = (Route)value.Clone();
                ShowRouteInfo(value);
            }
        }
    }

    /// <summary>
    /// Событие, вызываемое при принятии изменений.
    /// </summary>
    public event Action<Route>? OnEditingAcepted;

    /// <summary>
    /// Событие, вызываемое при отмене изменений.
    /// </summary>
    public event Action? OnEditingCanceled;

    /// <summary>
    /// Создает экземпляр панели для редактирования маршрутов.
    /// </summary>
    public RouteEditor()
    {
        InitializeComponent();

        InEditing = false;
        DepartureDateTimePicker.ValueChanged += DepartureDateTimeChanged;
    }

    /// <summary>
    /// Выводит на экран информацию о маршруте.
    /// </summary>
    private void ShowRouteInfo(Route route)
    {
        IdTextBox.Text = route.Id.ToString();
        DeparturePointTextBox.Text = route.DepartureAirport;
        ArrivalPointTextBox.Text = route.ArrivalAirport;
        DepartureDateTimePicker.Value = route.TakeOffTime;
        FlightTimeTextBox.Text = route.FlightTime.ToString();
        IsInternationalCheckBox.Checked = route.RouteType == RouteType.International;
    }

    /// <summary>
    /// Убирает с экрана информацию о маршруте.
    /// </summary>
    private void ClearRouteInfo()
    {
        IdTextBox.Text = "";
        DeparturePointTextBox.Text = "";
        ArrivalPointTextBox.Text = "";
        DepartureDateTimePicker.Value = DateTime.Now;
        FlightTimeTextBox.Text = "";
        IsInternationalCheckBox.Checked = false;
    }

    /// <summary>
    /// Разрешает редактирование маршрута.
    /// </summary>
    private void AllowEditing()
    {
        EditButton.Visible = false;
        AcceptButton.Visible = true;
        CancelButton.Visible = true;

        DeparturePointTextBox.ReadOnly = false;
        ArrivalPointTextBox.ReadOnly = false;
        DepartureDateTimePicker.Enabled = true;
        FlightTimeTextBox.ReadOnly = false;
        IsInternationalCheckBox.Enabled = true;
    }

    /// <summary>
    /// Запрещает редактирование маршрута.
    /// </summary>
    private void AllowOnlyView()
    {
        EditButton.Visible = true;
        AcceptButton.Visible = false;
        CancelButton.Visible = false;

        DeparturePointTextBox.ReadOnly = true;
        ArrivalPointTextBox.ReadOnly = true;
        DepartureDateTimePicker.Enabled = false;
        FlightTimeTextBox.ReadOnly = true;
        IsInternationalCheckBox.Enabled = false;
    }

    /// <summary>
    /// Начинает редактирование маршрута.
    /// </summary>
    private void EditRoute(object sender, EventArgs e)
    {
        InEditing = true;
    }

    /// <summary>
    /// Принимает результаты редактирования маршрута.
    /// </summary>
    private void AcceptEditing(object sender, EventArgs e)
    {
        ArgumentNullException.ThrowIfNull(SelectedRoute);

        if (DeparturePointTextBox.BackColor != Color.White ||
            ArrivalPointTextBox.BackColor != Color.White ||
            FlightTimeTextBox.BackColor != Color.White)
        {
            MessageBox.Show("Введенные данные были некорректными.");
            return;
        }

        OnEditingAcepted?.Invoke(SelectedRoute);
        InEditing = false;
    }

    /// <summary>
    /// Отменяет результаты редактирования маршрута.
    /// </summary>
    private void CancelEditing(object sender, EventArgs e)
    {
        ArgumentNullException.ThrowIfNull(SelectedRoute);

        ClearRouteInfo();
        OnEditingCanceled?.Invoke();
        InEditing = false;
    }

    #region Валидация

    /// <summary>
    /// Обрабатывает изменение места отправления.
    /// </summary>
    private void DepartureAirportChanged(object sender, EventArgs e)
    {
        if (SelectedRoute is null) return;

        try
        {
            SelectedRoute.DepartureAirport = DeparturePointTextBox.Text;
            DeparturePointTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            DeparturePointTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменение места прибытия.
    /// </summary>
    private void ArrivalAirportChanged(object sender, EventArgs e)
    {
        if (SelectedRoute is null) return;

        try
        {
            SelectedRoute.ArrivalAirport = ArrivalPointTextBox.Text;
            ArrivalPointTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            ArrivalPointTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменения даты/времени отправления.
    /// </summary>
    private void DepartureDateTimeChanged(DateTime newValue)
    {
        if (SelectedRoute is null) return;

        try
        {
            SelectedRoute.TakeOffTime = DepartureDateTimePicker.Value;
            DepartureDateTimePicker.BackColor = Color.White;
        }
        catch (Exception)
        {
            DepartureDateTimePicker.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменение времени полета.
    /// </summary>
    private void FlightTimeTextBox_TextChanged(object sender, EventArgs e)
    {
        if (SelectedRoute is null) return;

        try
        {
            SelectedRoute.FlightTime = int.Parse(FlightTimeTextBox.Text);
            FlightTimeTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            FlightTimeTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменение типа маршрута.
    /// </summary>
    private void RouteTypeChanged(object sender, EventArgs e)
    {
        if (SelectedRoute is null) return;
        SelectedRoute.RouteType = IsInternationalCheckBox.Checked ?
            RouteType.International : RouteType.Internal;
    }

    #endregion
}