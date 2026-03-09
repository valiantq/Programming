namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит данные корзины товаров.
/// </summary>
public class Cart : ICloneable
{
    /// <summary>
    /// Возвращает и задает список товаров в корзине.
    /// </summary>
    public List<Item> Items { get; set; } = [];

    /// <summary>
    /// Возвращает суммарную стоимость товаров в корзине.
    /// </summary>
    public double Amount
        => Items
        .Select(item => item.Cost)
        .Sum();

    public object Clone()
    {
        return new Cart
        {
            Items = Items,
        };
    }
}
