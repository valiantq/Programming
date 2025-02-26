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
                if (value < 0 || value > 23) throw new ArgumentException("Часы определяются промежутком [0-23]");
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
                if (value < 0 || value > 60) throw new ArgumentException("Минуты определяются промежутком [0-60]");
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
                if (value < 0 || value > 60) throw new ArgumentException("Секунды определяются промежутком [0-60]");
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
