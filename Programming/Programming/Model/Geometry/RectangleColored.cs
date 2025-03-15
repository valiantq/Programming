namespace Programming.Model.Geometry;

/// <summary>
/// Хранит данные прямоугольника.
/// </summary>
public class RectangleColored   
{
    /// <summary>
    /// Количество всех созданных прямоугольников.
    /// </summary>
    private static int _allRectanglesCount;

    /// <summary>
    /// Возвращает количество всех созданных прямоугольников.
    /// </summary>
    public static int AllRectanglesCount { get => _allRectanglesCount; }

    /// <summary>
    /// Возвращает ID, равный количетству созданных прямоугольников.
    /// </summary>
    public int ID { get; init; }

    /// <summary>
    /// Возвращает и задает координаты центра прямоугольника на плоскости.
    /// </summary>
    public Point2D CenterLocation { get; set; } = new(0, 0);

    /// <summary>
    /// Высота.
    /// </summary>
    private double _height;

    /// <summary>
    /// Ширина.
    /// </summary>
    private double _width;

    /// <summary>
    /// Возвращает и задает высоту прямоугольника.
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
    /// Возвращает и задает ширину прямоугольника.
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
    /// Возвращает и задает цвет прямоугольника.
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Создает прямоугольник с указанными параметрами.
    /// </summary>
    public RectangleColored(double height, double width, Point2D center, string color)
    {
        Height = height;
        Width = width;
        CenterLocation = center;
        Color = color;

    }

    /// <summary>
    /// Создает экземпляр без инициализации полей.
    /// </summary>
    public RectangleColored()
    {
        ID = AllRectanglesCount;
        _allRectanglesCount += 1;
    }

    public override string ToString()
    {
        return $"{ID}: {{X={CenterLocation.X}; Y={CenterLocation.Y}; " +
               $"W={Width}; H={Height}}}";
    }
}
