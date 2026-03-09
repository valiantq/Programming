namespace Programming.Model.Geometry;
using Rectangle = RectangleColored;

/// <summary>
/// Предоставляет статические методы для создания прямоугольников.
/// </summary>
public static class RectangleFactory
{
    /// <summary>
    /// Создает прямоугольник со случайными свойствами.
    /// </summary>
    /// <param name="canvasWidth">
    /// Ширина холста, за пределы котрого не должен выходить прямоугольник.
    /// </param>
    /// <param name="canvasHeight">
    /// Высота холста, за пределы котрого не должен выходить прямоугольник.
    /// </param>
    /// <returns>
    /// Прямоугольник со случайным расположением, шириной и высотой.
    /// </returns>
    public static Rectangle RandomRect(int canvasWidth, int canvasHeight)
    {
        // Отступ от краев холста в пикселях
        int margin = 15;
        Random rand = new();

        Rectangle newRect = new()
        {
            Width = rand.Next(25, 125),
            Height = rand.Next(25, 125)
        };
        newRect.Center = new Point2D()
        {
            X = rand.Next((int)newRect.Width / 2 + margin,
            canvasWidth - (int)newRect.Width / 2 - margin),
            Y = rand.Next((int)newRect.Height / 2 + margin,
            canvasHeight - (int)newRect.Height / 2 - margin)
        };

        return newRect;
    }
}
