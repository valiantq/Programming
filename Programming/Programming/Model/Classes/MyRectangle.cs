namespace Programming.Model;

/// <summary>
/// Прямоугольник
/// </summary>
public class MyRectangle   
{
    /// <summary>
    /// Высота
    /// </summary>
    private float height;

    /// <summary>
    /// Высота
    /// </summary>
    public float Height
    {
        get => height;
        set
        {
            if (value != height)
            {
                if (value < 0) throw new ArgumentException("Высота прямоугольника не может быть отрицательной");
                height = value;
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
    public string? RectСolor { get; set; }

    /// <summary>
    /// Создает прямоугольник с указанными параметрами
    /// </summary>
    public MyRectangle(float height, float width, string color)
    {
        Height = height;
        Width = width;
        RectСolor = color;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public MyRectangle() { }
}
