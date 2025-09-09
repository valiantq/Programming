namespace RoutesManager.Model;

/// <summary>
/// Хранит данные авиарейса.
/// </summary>
public class Route : ICloneable
{
    /// <summary>
    /// Количество созданных прямоугольников за все время работы программы.
    /// </summary>
    public static int AllRoutesCount { get; private set; }

    /// <summary>
    /// Уникальный идентификатор прямоугольника.
    /// </summary>
    public int Id { get; } = 0;

    /// <summary>
    /// Название пункта отправления.
    /// </summary>
    private string _departureAirport = "";

    /// <summary>
    /// Название пункта прибытия.
    /// </summary>
    private string _arrivalAirport = "";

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
    public string DepartureAirport
    {
        get => _departureAirport;
        set
        {
            if (value == _departureAirport) return;
            Validator.AssertInRange(nameof(DepartureAirport), value.Length, 1, 100);
            _departureAirport = value;
        }
    }

    /// <summary>
    /// Название пункта прибытия.
    /// </summary>
    public string ArrivalAirport
    {
        get => _arrivalAirport;
        set
        {
            if (value == _arrivalAirport) return;
            Validator.AssertInRange(nameof(ArrivalAirport), value.Length, 1, 100);
            _arrivalAirport = value;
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
        DepartureAirport = from;
        ArrivalAirport = to;
        TakeOffTime = takeOffTime;
        FlightTime = flightTime;
        RouteType = type;

        AllRoutesCount += 1;
        Id = AllRoutesCount;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public Route() 
    {
        AllRoutesCount += 1;
        Id = AllRoutesCount;
    }
    
    /// <summary>
    /// Возвращает строковое представление маршрута.
    /// </summary>
    public override string ToString()
    {
        return $"{Id}. {TakeOffTime.ToString()[..^3]} : {DepartureAirport} -> {ArrivalAirport}";
    }

    /// <summary>
    /// Возвращает копию данного маршрута.
    /// </summary>
    public object Clone()
    {
        return MemberwiseClone();
    }
}
