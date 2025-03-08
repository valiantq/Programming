namespace Programming.Model;

/// <summary>
/// Прямоугольник
/// </summary>
public class RectangleColored   
{
    /// <summary>
    /// Высота
    /// </summary>
    private float length;

    /// <summary>
    /// Ширина
    /// </summary>
    private float width;

    /// <summary>
    /// Высота
    /// </summary>
    public float Length
    {
        get => length;
        set
        {
            if (value != length)
            {
                Validator.AssertPositive(nameof(Length), value);
                length = value;
            }
        }
    }

    /// <summary>
    /// Ширина
    /// </summary>
    public float Width
    {
        get => width;
        set
        {
            if (value != width)
            {
                Validator.AssertPositive(nameof(Width), value);
                width = value;
            }
        }
    }

    /// <summary>
    /// Цвет
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Создает прямоугольник с указанными параметрами
    /// </summary>
    public RectangleColored(float height, float width, string color)
    {
        Length = height;
        Width = width;
        Color = color;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public RectangleColored() { }
}
