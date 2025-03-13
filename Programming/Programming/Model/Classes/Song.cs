namespace Programming.Model;

/// <summary>
/// Хранит данные песни.
/// </summary>
public class Song
{
    /// <summary>
    /// Название.
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// Длина песни (в секундах).
    /// </summary>
    private int _duration;

    /// <summary>
    /// Длина песни (в секундах).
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
    /// Жанр.
    /// </summary>
    public string Genre { get; set; } = "";

    /// <summary>
    /// Создает объект, представляющий песню.
    /// </summary>
    public Song(string title, int duration, string genre)
    {
        Title = title;
        Duration = duration;
        Genre = genre;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public Song() { }
}
