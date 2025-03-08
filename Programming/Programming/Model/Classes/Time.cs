namespace Programming.Model;

/// <summary>
/// Время с точностью до секунд
/// </summary>
public class Time
{
    /// <summary>
    /// Часы
    /// </summary>
    private int hours;

    /// <summary>
    /// Минуты
    /// </summary>
    private int minutes;

    /// <summary>
    /// Секунды
    /// </summary>
    private int seconds;

    /// <summary>
    /// Часы
    /// </summary>
    public int Hours
    {
        get => hours;
        set
        {
            if (value != hours)
            {
                Validator.AssertInRange(nameof(Hours), value, 0, 23);
                hours = value;
            }
        }
    }

    /// <summary>
    /// Минуты
    /// </summary>
    public int Minutes
    {
        get => minutes;
        set
        {
            if (value != minutes)
            {
                Validator.AssertInRange(nameof(Minutes), value, 0, 59);
                minutes = value;
            }
        }
    }

    /// <summary>
    /// Секунды
    /// </summary>
    public int Seconds
    {
        get => seconds;
        set
        {
            if (value != seconds)
            {
                Validator.AssertInRange(nameof(Seconds), value, 0, 59);
                seconds = value;
            }
        }
    }

    /// <summary>
    /// Создает объект времени с указанными параметрами
    /// </summary>
    public Time(int hours, int minutes, int seconds)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public Time() { }
}
