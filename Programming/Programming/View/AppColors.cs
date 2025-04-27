namespace Programming.View;

/// <summary>
/// Предоставляет цвета, используемые в приложении.
/// </summary>
public static class AppColors
{
    /// <summary>
    /// Цвет непересекающихся прямоугольников.
    /// </summary>
    public static readonly Color NormalRectColor = Color.FromArgb(127, 127, 255, 127);

    /// <summary>
    /// Цвет непересекающихся прямоугольников.
    /// </summary>
    public static readonly Color CollidingRectColor = Color.FromArgb(127, 255, 127, 127);

    /// <summary>
    /// Цвет, в который окрашивается TextBox при ошибке валидации.
    /// </summary>
    public static readonly Color ValidationErrorColor = Color.LightPink;
}