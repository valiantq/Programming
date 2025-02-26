namespace Programming.Model;

/// <summary>
/// Учебная дисциплина
/// </summary>
public class Subject
{
    /// <summary>
    /// Название
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Описание
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Преподователь
    /// </summary>
    public string? Teacher { get; set; }

    /// <summary>
    /// Кол-во часов для изучения
    /// </summary>
    private int hours;

    /// <summary>
    /// Кол-во часов для изучения
    /// </summary>
    public int Hours
    {
        get => hours;
        set
        {
            if (value != hours)
            {
                if (value < 0) throw new ArgumentException("Количество часов не может быть отрицательным");
                hours = value;
            }
        }
    }

    /// <summary>
    /// Создает объект, представляющий собой учебную дисциплину
    /// </summary>
    public Subject(string name, string teacher, int hours, string? description = null)
    {
        Name = name;
        Description = description;
        Teacher = teacher;
        Hours = hours;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public Subject() { }
}
