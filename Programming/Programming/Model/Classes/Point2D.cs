namespace Programming.Model;

/// <summary>
/// Точка в двумерном пространстве
/// </summary>
public class Point2D
{
    /// <summary>
    /// Координата по оси X
    /// </summary>
    private double x;

    /// <summary>
    /// Координата по оси Y
    /// </summary>
    private double y;

    /// <summary>
    /// Координата по оси X
    /// </summary>
    public double X
    {
        get => x;
        init
        {
            Validator.AssertPositive(nameof(X), value, strictCheck: false);
            x = value;
        }
    }

    /// <summary>
    /// Координата по оси Y
    /// </summary>
    public double Y
    {
        get => y;
        init
        {
            Validator.AssertPositive(nameof(Y), value, strictCheck: false);
            y = value;
        }
    }

    /// <summary>
    /// Создает экземпляр точки в двумерном пространстве
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public Point2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"{X}; {Y}";
    }
}
