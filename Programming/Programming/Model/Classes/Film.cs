namespace Programming.Model;

/// <summary>
/// Фильм
/// </summary>
public class Film
{
    /// <summary>
    /// Название
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Продолжительность (минут)
    /// </summary>
    private int duration;

    /// <summary>
    /// Продолжительность (минут)
    /// </summary>
    public int Duration
    {
        get => duration;
        set
        {
            if (value != duration)
            {
                if (value < 0) throw new ArgumentException("Время не может быть отрицательным");
                duration = value;
            }
        }
    }
    
    /// <summary>
    /// Год выпуска
    /// </summary>
    private int releaseYear;

    /// <summary>
    /// Год выпуска
    /// </summary>
    public int ReleaseYear
    {
        get => releaseYear;
        set
        {
            if (value != releaseYear)
            {
                if (value > 2025) throw new ArgumentException("Год выпуска еще не наступил");
                releaseYear = value;
            }
        }
    }

    /// <summary>
    /// Жанр
    /// </summary>
    public string? Genre { get; set; }

    /// <summary>
    /// Рейтинг (0-10)
    /// </summary>
    private double rate;

    /// <summary>
    /// Рейтинг (0-10)
    /// </summary>
    public double Rate
    {
        get => rate;
        set
        {
            if (value != rate)
            {
                if (value < 0 || value > 10) throw new ArgumentException("Рейтинг определяется в интервале [0-10]");
                rate = value;
            }
        }
    }
    
    /// <summary>
    /// Создает фильм с указанными параметрами
    /// </summary>
    public Film(string title, int duration, int year, string genre, double rate)
    {
        Title = title;
        Duration = duration;
        ReleaseYear = year;
        Genre = genre;
        Rate = rate;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public Film() { }

}
