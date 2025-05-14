namespace RoutesManager.Model;

/// <summary>
/// Хранит данные авиарейса.
/// </summary>
public class Route
{
    /// <summary>
    /// Название пункта отправления.
    /// </summary>
    private string _from = "";

    /// <summary>
    /// Название пункта прибытия.
    /// </summary>
    private string _to = "";

    /// <summary>
    /// Дата и время вылета.
    /// </summary>
    private DateTime _takeOffTime;

    /// <summary>
    /// Время полета в минутах.
    /// </summary>
    private int _flightTime;

    /// <summary>
    /// Тип маршрута.
    /// </summary>
    public RouteType RouteType { get; set; }

    /// <summary>
    /// Название пункта отправления.
    /// </summary>
    public string From
    {
        get => _from;
        set
        {
            if (value == _from) return;
            Validator.AssertInRange(nameof(From), value.Length, 1, 100);
            _from = value;
        }
    }

    /// <summary>
    /// Название пункта прибытия.
    /// </summary>
    public string To
    {
        get => _to;
        set
        {
            if (value == _to) return;
            Validator.AssertInRange(nameof(To), value.Length, 1, 100);
            _to = value;
        }
    }

    /// <summary>
    /// Дата и время вылета.
    /// </summary>
    public DateTime TakeOffTime
    {
        get => _takeOffTime;
        set
        {
            if (value == _takeOffTime) return;
            if (value <= DateTime.Now)
            {
                throw new ArgumentException(
                    "Время вылета было раньше сегодняшнего дня", nameof(TakeOffTime));
            }
            _takeOffTime = value;
        }
    }

    /// <summary>
    /// Время полета в минутах.
    /// </summary>
    public int FlightTime
    {
        get => _flightTime;
        set
        {
            if (value == _flightTime) return;
            Validator.AssertInRange(nameof(FlightTime), value, 0, 1000);
            _flightTime = value;
        }
    }

    /// <summary>
    /// Создает объект маршрута.
    /// </summary>
    public Route(string from, string to, DateTime takeOffTime, int flightTime, RouteType type)
    {
        From = from;
        To = to;
        TakeOffTime = takeOffTime;
        FlightTime = flightTime;
        RouteType = type;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public Route() { }

    public override string ToString()
    {
        return $"{TakeOffTime.ToString()[..^3]} : {From} -> {To}";
    }
}
