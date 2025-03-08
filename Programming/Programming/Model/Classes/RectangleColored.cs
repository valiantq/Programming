namespace Programming.Model;

/// <summary>
/// Прямоугольник
/// </summary>
public class RectangleColored   
{
    /// <summary>
    /// Координаты центра прямоугольника на плоскости
    /// </summary>
    public Point2D CenterLocation { get; set; } = new(0, 0);

    /// <summary>
    /// Высота
    /// </summary>
    private double height;

    /// <summary>
    /// Ширина
    /// </summary>
    private double width;

    /// <summary>
    /// Высота
    /// </summary>
    public double Height
    {
        get => height;
        set
        {
            if (value != height)
            {
                Validator.AssertPositive(nameof(Height), value);
                height = value;
            }
        }
    }

    /// <summary>
    /// Ширина
    /// </summary>
    public double Width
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
    public RectangleColored(double height, double width, Point2D center, string color)
    {
        Height = height;
        Width = width;
        CenterLocation = center;
        Color = color;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public RectangleColored() { }
}
