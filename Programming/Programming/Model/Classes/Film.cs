namespace Programming.Model;

/// <summary>
/// Хранит данные о фильме.
/// </summary>
public class Film
{
    /// <summary>
    /// Возвращает и задает название фильма.
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// Продолжительность в минутах.
    /// </summary>
    private int _duration;

    /// <summary>
    /// Возвращает и задает продолжительность фильма в минутах.<br/>
    /// Проверяется на положительность.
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
    /// Год выпуска.
    /// </summary>
    private int _releaseYear;

    /// <summary>
    /// Возвращает и задает год выпуска фильма.
    /// Меньше либо равен нулю и больше либо равен текущему году.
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
    /// Возвращает и задает жанр фильма.
    /// </summary>
    public string Genre { get; set; } = "";

    /// <summary>
    /// Рейтинг (0-10).
    /// </summary>
    private double _rate;

    /// <summary>
    /// Возвращает и задает рейтинг фильма (0-10).<br/>
    /// Проверяется на корректность.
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
    /// Создает фильм с указанными параметрами.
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
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public Film() { }

}
