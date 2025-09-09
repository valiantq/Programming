namespace RoutesManager.Model;

/// <summary>
/// Представляет тип маршрута.
/// </summary>
public enum RouteType
{
    /// <summary>
    /// Маршрут внутри одной страны.
    /// </summary>
    Internal,
    
    /// <summary>
    /// Маршрут, пересекающий международные границы.
    /// </summary>
    International
}