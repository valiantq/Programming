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
            InEditingChanged?.Invoke(this, new(nameof(InEditing)));
        }
    }

    /// <summary>
    /// Маршрут для редактирования.
    /// </summary>
    private Route? _routeCopy;

    /// <summary>
    /// Возвращает или задает маршрут для редактирования.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Route? RouteCopy
    {
        get => _routeCopy;
        set
        {
            if (value is null)
            {
                _routeCopy = null;
                ClearRouteInfo();
            }
            else
            {
                _routeCopy = (Route)value.Clone();
                ShowRouteInfo(value);
            }
        }
    }

    /// <summary>
    /// Оповещает о начале или окончании редактирования.
    /// </summary>
    public event PropertyChangedEventHandler? InEditingChanged;

    /// <summary>
    /// Оповещает о принятии результатов редактирования.
    /// </summary>
    public event EventHandler? EditingAcepted;

    /// <summary>
    /// Оповещает об отмене редактирования.
    /// </summary>
    public event EventHandler? EditingCanceled;

    /// <summary>
    /// Создает экземпляр панели для редактирования маршрутов.
    /// </summary>
    public RouteEditor()
    {
        InitializeComponent();

        DepartureDateTimePicker.MinDate = DateTime.Now;
        DepartureDateTimePicker.MaxDate = DateTime.Now.AddYears(50);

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
    private void StartEditing(object sender, EventArgs e)
    {
        if (RouteCopy is null)
        {
            RouteErrorProvider.SetError(EditButton, "Сначала выберите маршрут для редактирования.");
        }
        else
        {
            RouteErrorProvider.SetError(EditButton, null);
            InEditing = true;
        }
    }
    
    /// <summary>
    /// Принимает результаты редактирования маршрута.
    /// </summary>
    private void AcceptEditing(object sender, EventArgs e)
    {
        ArgumentNullException.ThrowIfNull(RouteCopy);

        if (DeparturePointTextBox.BackColor != Color.White ||
            ArrivalPointTextBox.BackColor != Color.White ||
            FlightTimeTextBox.BackColor != Color.White)
        {
            MessageBox.Show("Введенные данные были некорректными.");
            return;
        }

        InEditing = false;
        EditingAcepted?.Invoke(this, new());
    }

    /// <summary>
    /// Отменяет результаты редактирования маршрута.
    /// </summary>
    private void CancelEditing(object sender, EventArgs e)
    {
        ArgumentNullException.ThrowIfNull(RouteCopy);

        ClearRouteInfo();
        InEditing = false;
        EditingCanceled?.Invoke(this, new());
    }

    #region Валидация

    /// <summary>
    /// Обрабатывает изменение места отправления.
    /// </summary>
    private void DepartureAirportChanged(object sender, EventArgs e)
    {
        if (RouteCopy is null) return;

        try
        {
            RouteCopy.DepartureAirport = DeparturePointTextBox.Text;

            RouteErrorProvider.SetError(DeparturePointTextBox, null);
            DeparturePointTextBox.BackColor = Color.White;
        }
        catch (ArgumentException)
        {
            RouteErrorProvider.SetError(DeparturePointTextBox,
                "Названия места отправления должно быть длинной от 1 до 100 символов.");
            DeparturePointTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменение места прибытия.
    /// </summary>
    private void ArrivalAirportChanged(object sender, EventArgs e)
    {
        if (RouteCopy is null) return;

        try
        {
            RouteCopy.ArrivalAirport = ArrivalPointTextBox.Text;

            RouteErrorProvider.SetError(ArrivalPointTextBox, null);
            ArrivalPointTextBox.BackColor = Color.White;
        }
        catch (ArgumentException)
        {
            RouteErrorProvider.SetError(ArrivalPointTextBox,
                "Названия места прибытия должно быть длинной от 1 до 100 символов.");
            ArrivalPointTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменения даты/времени отправления.
    /// </summary>
    private void DepartureDateTimeChanged(DateTime newValue)
    {
        if (RouteCopy is null) return;

        try
        {
            RouteCopy.TakeOffTime = DepartureDateTimePicker.Value;

            RouteErrorProvider.SetError(DepartureDateTimePicker, null);
        }
        catch (ArgumentException)
        {
            RouteErrorProvider.SetError(DepartureDateTimePicker,
                "Время отправления должно быть не ранее сегодняшнего дня.");
        }
    }

    /// <summary>
    /// Обрабатывает изменение времени полета.
    /// </summary>
    private void FlightTimeTextBox_TextChanged(object sender, EventArgs e)
    {
        if (RouteCopy is null) return;

        try
        {
            RouteCopy.FlightTime = int.Parse(FlightTimeTextBox.Text);

            RouteErrorProvider.SetError(FlightTimeTextBox, null);
            FlightTimeTextBox.BackColor = Color.White;
        }
        catch (FormatException)
        {
            FlightTimeTextBox.BackColor = Color.LightPink;
        }
        catch (ArgumentException)
        {
            RouteErrorProvider.SetError(FlightTimeTextBox,
                "Время полета может быть от 0 до 100 минут.");
            FlightTimeTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Обрабатывает изменение типа маршрута.
    /// </summary>
    private void RouteTypeChanged(object sender, EventArgs e)
    {
        if (RouteCopy is null) return;
        RouteCopy.RouteType = IsInternationalCheckBox.Checked ?
            RouteType.International : RouteType.Internal;
    }

    #endregion

}