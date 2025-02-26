namespace Programming.Model;

/// <summary>
/// Песня
/// </summary>
public class Song
{
    /// <summary>
    /// Название
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Длина песни (в секундах)
    /// </summary>
    private int duration;

    /// <summary>
    /// Длина песни (в секундах)
    /// </summary>
    public int Duration
    {
        get => duration;
        set
        {
            if (value != duration)
            {
                if (value <= 0) throw new ArgumentException("Продолжительность песни не может быть отрицаетельной или нулевой");
                duration = value;
            }
        }
    }

    /// <summary>
    /// Жанр
    /// </summary>
    public string? Genre { get; set; }

    /// <summary>
    /// Создает объект, представляющий песню
    /// </summary>
    public Song(string title, int duration, string genre)
    {
        Title = title;
        Duration = duration;
        Genre = genre;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public Song() { }
}
