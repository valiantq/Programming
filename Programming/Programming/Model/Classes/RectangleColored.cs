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
    /// Высота
    /// </summary>
    public float Length
    {
        get => length;
        set
        {
            if (value != length)
            {
                if (value < 0) throw new ArgumentException("Высота прямоугольника не может быть отрицательной");
                length = value;
            }
        }
    }

    /// <summary>
    /// Ширина
    /// </summary>
    private float width;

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
                if (value < 0) throw new ArgumentException("Ширина прямоугольника не может быть отрицательной");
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
