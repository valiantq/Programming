using System.ComponentModel;

namespace RoutesManager.View.Panels;

/// <summary>
/// Панель с выбором даты и времени по раздельности.
/// </summary>
public partial class DateTimePickerControl : UserControl
{
    /// <summary>
    /// Возвращает и задает выбранные дату и время.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DateTime Value
    {
        get
        {
            DateTime dayOnly = DatePicker.Value - DatePicker.Value.TimeOfDay;
            DateTime dateTime = dayOnly + TimePicker.Value.TimeOfDay;
            return dateTime;
        }
        set
        {
            DatePicker.Value = value;
            TimePicker.Value = value;
        }
    }

    /// <summary>
    /// Возвращает и задает минимальную дату, которую можно выбрать.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime MinDate
    {
        get => DatePicker.MinDate;
        set => DatePicker.MinDate = value;
    }

    /// <summary>
    /// Возвращает и задает максимальную дату, которую можно выбрать.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime MaxDate
    {
        get => DatePicker.MaxDate;
        set => DatePicker.MaxDate = value;
    }

    /// <summary>
    /// Событие, вызываемое при изменении значения в одном из внутренних контролов.
    /// </summary>
    public event Action<DateTime>? ValueChanged;

    /// <summary>
    /// Создает экземпляр панели с выбором даты и времени.
    /// </summary>
    public DateTimePickerControl()
    {
        InitializeComponent();
        TimePicker.CustomFormat = "HH:mm";
    }

    /// <summary>
    /// Вызвает событие изменения значения.
    /// </summary>
    private void DateTimePicker_ValueChanged(object sender, EventArgs e)
    {
        ValueChanged?.Invoke(Value);
    }

}
