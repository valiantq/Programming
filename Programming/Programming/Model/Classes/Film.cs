namespace Programming.Model;

/// <summary>
/// Фильм
/// </summary>
public class Film
{
    /// <summary>
    /// Название
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// Продолжительность (минут)
    /// </summary>
    private int _duration;

    /// <summary>
    /// Продолжительность (минут)
    /// </summary>
    public int Duration
    {
        get => _duration;
        set
        {
            if (value != _duration)
            {
                Validator.AssertPositive(nameof(Duration), value);
                _duration = value;
            }
        }
    }
    
    /// <summary>
    /// Год выпуска
    /// </summary>
    private int _releaseYear;

    /// <summary>
    /// Год выпуска
    /// </summary>
    public int ReleaseYear
    {
        get => _releaseYear;
        set
        {
            if (value != _releaseYear)
            {
                Validator.AssertInRange(nameof(ReleaseYear), value, 0, DateTime.Now.Year);
                _releaseYear = value;
            }
        }
    }

    /// <summary>
    /// Жанр
    /// </summary>
    public string Genre { get; set; } = "";

    /// <summary>
    /// Рейтинг (0-10)
    /// </summary>
    private double _rate;

    /// <summary>
    /// Рейтинг (0-10)
    /// </summary>
    public double Rate
    {
        get => _rate;
        set
        {
            if (value != _rate)
            {
                Validator.AssertInRange(nameof(Rate), value, 0, 10);
                _rate = value;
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
