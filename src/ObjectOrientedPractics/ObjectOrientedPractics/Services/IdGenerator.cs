namespace ObjectOrientedPractices.Services;

/// <summary>
/// Предоставляет функциональность для генерации уникальных идентификаторов.
/// </summary>
public static class IdGenerator
{
    /// <summary>
    /// Возвращает следующий уникальный идентификатор.
    /// </summary>
    public static int GetNext() => _nextId++;

    /// <summary>
    /// Следующий уникальный идентификатор.
    /// </summary>
    private static int _nextId = 0;
}
