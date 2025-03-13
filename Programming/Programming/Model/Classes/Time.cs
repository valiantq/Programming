namespace Programming.Model;

/// <summary>
/// Хранит данные о времени с точностью до секунд.
/// </summary>
public class Time
{
    /// <summary>
    /// Часы.
    /// </summary>
    private int _hours;

    /// <summary>
    /// Минуты.
    /// </summary>
    private int _minutes;

    /// <summary>
    /// Секунды.
    /// </summary>
    private int _seconds;

    /// <summary>
    /// Часы.
    /// </summary>
    public int Hours
    {
        get => _hours;
        set
        {
            if (value != _hours)
            {
                Validator.AssertInRange(nameof(Hours), value, 0, 23);
                _hours = value;
            }
        }
    }

    /// <summary>
    /// Минуты.
    /// </summary>
    public int Minutes
    {
        get => _minutes;
        set
        {
            if (value != _minutes)
            {
                Validator.AssertInRange(nameof(Minutes), value, 0, 59);
                _minutes = value;
            }
        }
    }

    /// <summary>
    /// Секунды.
    /// </summary>
    public int Seconds
    {
        get => _seconds;
        set
        {
            if (value != _seconds)
            {
                Validator.AssertInRange(nameof(Seconds), value, 0, 59);
                _seconds = value;
            }
        }
    }

    /// <summary>
    /// Создает объект времени с указанными параметрами.
    /// </summary>
    public Time(int hours, int minutes, int seconds)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public Time() { }
}
