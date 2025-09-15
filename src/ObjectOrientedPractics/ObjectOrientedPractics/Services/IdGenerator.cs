namespace ObjectOrientedPractics.Services;

/// <summary>
/// Предоставляет статические методы для генерации уникальных идентефикаторов
/// на основе количества уже созданных экземпляров классов.
/// </summary>
public static class IdGenerator
{
    /// <summary>
    /// Вовзращает следующий идентефикатор товара.
    /// </summary>
    public static int GetNextItemId()
    {
        return _itemsCount++;
    }

    /// <summary>
    /// Возвращает следующий идентефикатор покупателя.
    /// </summary>
    /// <returns></returns>
    public static int GetNextCustomerId()
    {
        return _customersCount++;
    }

    private static int _itemsCount = 0;

    private static int _customersCount = 0;
}
