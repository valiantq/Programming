namespace Programming.Model;

/// <summary>
/// Геометрическое кольцо
/// </summary>
public class Ring
{
    /// <summary>
    /// Координаты центра кольца на плоскости
    /// </summary>
    public Point2D CenterLocation { get; set; } = new(0, 0);

    /// <summary>
    /// Внутренний радиус
    /// </summary>
    private double _innerRadius;

    /// <summary>
    /// Внешний радиус
    /// </summary>
    private double _outerRadius;

    /// <summary>
    /// Внутренний радиус
    /// </summary>
    public double InnerRadius
    {
        get => _innerRadius;
        set
        {
            if (value != _innerRadius)
            {
                Validator.AssertPositive(nameof(InnerRadius), value);
                if (value > OuterRadius)
                {
                    throw new ArgumentException("Внутренний радиус не может быть больше внешнего.", nameof(InnerRadius));
                }

                _innerRadius = value;
            }
        }
    }

    /// <summary>
    /// Внешний радиус
    /// </summary>
    public double OuterRadius
    {
        get => _outerRadius;
        set
        {
            if (value != _outerRadius)
            {
                Validator.AssertPositive(nameof(OuterRadius), value);
                if (value < InnerRadius)
                {
                    throw new ArgumentException("Внешний радиус не может быть меньше внутреннего", nameof(OuterRadius));
                }

                _outerRadius = value;
            }
        }
    }

    /// <summary>
    /// Площадь
    /// </summary>
    public double Area
    {
        get => Math.PI * OuterRadius * OuterRadius - Math.PI * InnerRadius * InnerRadius;
    }

    /// <summary>
    /// Создает экземпляр кольца
    /// </summary>
    /// <param name="center"></param>
    /// <param name="innerRadius"></param>
    /// <param name="outerRadius"></param>
    public Ring(Point2D centerLocation, double innerRadius, double outerRadius)
    {
        CenterLocation = centerLocation;
        InnerRadius = innerRadius;
        OuterRadius = outerRadius;
    }
}
