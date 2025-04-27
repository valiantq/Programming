namespace Programming.Model;

/// <summary>
/// Хранит данные авиарейса.
/// </summary>
public class Route
{
    /// <summary>
    /// Пункт отправления.
    /// </summary>
    public string From { get; set; } = "";

    /// <summary>
    /// Пункт прибытия.
    /// </summary>
    public string To { get; set; } = "";

    /// <summary>
    /// Время полета в минутах.
    /// </summary>
    private int _flightTime;

    /// <summary>
    /// Время полета в минутах.
    /// </summary>
    public int FlightTime
    {
        get => _flightTime;
        set
        {
            if (value != _flightTime)
            {
                Validator.AssertPositive(nameof(FlightTime), value);
                _flightTime = value;
            }
        }
    }

    /// <summary>
    /// Создает объект маршрута.
    /// </summary>
    public Route(string from, string to, int flightTime)
    {
        From = from;
        To = to;
        FlightTime = flightTime;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public Route() { }
}
