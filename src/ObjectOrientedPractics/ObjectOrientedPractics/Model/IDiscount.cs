namespace ObjectOrientedPractices.Model;

/// <summary>
/// Определяет методы для получения и расчета скидок.
/// </summary>
public interface IDiscount
{
    /// <summary>
    /// Информация о скидке в виде строки.
    /// </summary>
    string Info { get; }

    /// <summary>
    /// Возвращает сумму, на которую может быть снижена стоимость
    /// переданного списка товаров при применении данной скидки.
    /// </summary>
    double Calculate(List<Item> items);

    /// <summary>
    /// Применяет скидку к переданному набору товаров,
    /// и возвращает сумму примененной скидки.
    /// </summary>
    double Apply(List<Item> items);

    /// <summary>
    /// Перерассчитывает состояние скидки на основе переданного набора товаров.
    /// </summary>
    void Update(List<Item> items);
}
