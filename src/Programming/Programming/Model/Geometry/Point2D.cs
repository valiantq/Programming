namespace Programming.Model.Geometry;

/// <summary>
/// Хранит координаты точки в двумерном пространстве.
/// </summary>
public class Point2D
{
    /// <summary>
    /// Координата по оси X.
    /// </summary>
    private double _x;

    /// <summary>
    /// Координата по оси Y.
    /// </summary>
    private double _y;

    /// <summary>
    /// Возвращает и задает координату точки по оси X.
    /// </summary>
    public double X
    {
        get => _x;
        init
        {
            Validator.AssertPositive(nameof(X), value, strictCheck: false);
            _x = value;
        }
    }

    /// <summary>
    /// Возвращает и задает координату точки по оси Y.
    /// </summary>
    public double Y
    {
        get => _y;
        init
        {
            Validator.AssertPositive(nameof(Y), value, strictCheck: false);
            _y = value;
        }
    }

    /// <summary>
    /// Создает экземпляр точки в двумерном пространстве.
    /// </summary>
    public Point2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Создает экземпляр точки в двумерном пространстве c нулевыми коорданатами.
    /// </summary>
    public Point2D() { }

    public override string ToString()
    {
        return $"{X}; {Y}";
    }
}
