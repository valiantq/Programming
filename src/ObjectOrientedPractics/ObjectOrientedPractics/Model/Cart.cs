namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные корзины товаров.
/// </summary>
public class Cart
{
    /// <summary>
    /// Возвращает и задает списко товаров в корзине.
    /// </summary>
    public List<Item> Items { get; set; } = [];

    /// <summary>
    /// Возвращает суммарную стоимость товаров в корзине.
    /// </summary>
    public double Amount
        => Items
        .Select(item => item.Cost)
        .Sum();
}
