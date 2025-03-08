namespace Programming.Model;

/// <summary>
/// Геометрическое кольцо
/// </summary>
class Ring
{
    /// <summary>
    /// Координаты центра кольца на плоскости
    /// </summary>
    public Point2D CenterLocation { get; set; } = new(0, 0);

    /// <summary>
    /// Внутренний радиус
    /// </summary>
    private double innerRadius;

    /// <summary>
    /// Внешний радиус
    /// </summary>
    private double outerRadius;

    /// <summary>
    /// Внутренний радиус
    /// </summary>
    public double InnerRadius
    {
        get => innerRadius;
        set
        {
            if (value != innerRadius)
            {
                Validator.AssertPositive(nameof(InnerRadius), value);
                if (value > OuterRadius)
                {
                    throw new ArgumentException("Внутренний радиус не может быть больше внешнего.", nameof(InnerRadius));
                }

                innerRadius = value;
            }
        }
    }

    /// <summary>
    /// Внешний радиус
    /// </summary>
    public double OuterRadius
    {
        get => outerRadius;
        set
        {
            if (value != outerRadius)
            {
                Validator.AssertPositive(nameof(OuterRadius), value);
                if (value < InnerRadius)
                {
                    throw new ArgumentException("Внешний радиус не может быть меньше внутреннего", nameof(OuterRadius));
                }

                outerRadius = value;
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
