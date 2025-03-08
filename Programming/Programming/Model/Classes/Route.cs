namespace Programming.Model;

/// <summary>
/// Авиарейс
/// </summary>
public class Route
{
    /// <summary>
    /// Пункт отправления
    /// </summary>
    public string From { get; set; } = "";

    /// <summary>
    /// Пункт прибытия
    /// </summary>
    public string To { get; set; } = "";

    /// <summary>
    /// Время полета в минутах
    /// </summary>
    private int flightTime;

    /// <summary>
    /// Время полета в минутах
    /// </summary>
    public int FlightTime
    {
        get => flightTime;
        set
        {
            if (value != flightTime)
            {
                Validator.AssertPositive(nameof(FlightTime), value);
                flightTime = value;
            }
        }
    }

    public Route(string from, string to, int flightTime)
    {
        From = from;
        To = to;
        FlightTime = flightTime;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public Route() { }
}
