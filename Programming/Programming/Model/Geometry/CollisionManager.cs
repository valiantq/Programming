namespace Programming.Model.Geometry;

using Rectangle = RectangleColored;

/// <summary>
/// Предостовляет статические методы для проверки пересечения фигур.
/// </summary>
public static class CollisionManager
{
    /// <summary>
    /// Проверяет наличие пересечения прямоугольников.
    /// </summary>
    public static bool IsCollision(Rectangle rect1, Rectangle rect2)
    {
        double dx = Math.Abs(rect1.CenterLocation.X - rect2.CenterLocation.X);
        double dy = Math.Abs(rect1.CenterLocation.Y - rect2.CenterLocation.Y);

        return dx < Math.Abs(rect1.Width  - rect2.Width ) / 2 &&
               dy < Math.Abs(rect1.Height - rect2.Height) / 2;
    }

    /// <summary>
    /// Проверяет наличие пересечения колец.
    /// </summary>
    public static bool IsCollision(Ring ring1, Ring ring2)
    {
        double dx = Math.Abs(ring1.CenterLocation.X - ring2.CenterLocation.X);
        double dy = Math.Abs(ring1.CenterLocation.Y - ring2.CenterLocation.Y);
        double d = Math.Sqrt(dx * dx + dy * dy);

        return ring1.InnerRadius <= d && d <= ring1.OuterRadius ||
               ring2.InnerRadius <= d && d <= ring2.OuterRadius;
    }
}
