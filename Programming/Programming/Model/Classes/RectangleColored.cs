namespace Programming.Model;

/// <summary>
/// Прямоугольник
/// </summary>
public class RectangleColored   
{
    /// <summary>
    /// Количество всех созданных прямоугольников
    /// </summary>
    private static int _allRectanglesCount;

    /// <summary>
    /// Количество всех созданных прямоугольников
    /// </summary>
    public static int AllRectanglesCount { get => _allRectanglesCount; }

    /// <summary>
    /// ID, равный количетству созданных прямоугольников
    /// </summary>
    public int ID { get; init; }

    /// <summary>
    /// Координаты центра прямоугольника на плоскости
    /// </summary>
    public Point2D CenterLocation { get; set; } = new(0, 0);

    /// <summary>
    /// Высота
    /// </summary>
    private double _height;

    /// <summary>
    /// Ширина
    /// </summary>
    private double _width;

    /// <summary>
    /// Высота
    /// </summary>
    public double Height
    {
        get => _height;
        set
        {
            if (value != _height)
            {
                Validator.AssertPositive(nameof(Height), value);
                _height = value;
            }
        }
    }

    /// <summary>
    /// Ширина
    /// </summary>
    public double Width
    {
        get => _width;
        set
        {
            if (value != _width)
            {
                Validator.AssertPositive(nameof(Width), value);
                _width = value;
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

        ID = AllRectanglesCount; 
        _allRectanglesCount += 1;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public RectangleColored()
    {
        ID = AllRectanglesCount;
        _allRectanglesCount += 1;
    }
}
