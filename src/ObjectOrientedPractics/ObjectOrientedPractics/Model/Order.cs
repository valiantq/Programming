using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные заказа.
/// </summary>
public class Order
{
    /// <summary>
    /// Универсальный идентефикатор заказа.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Дата создания заказа. Обозначает именно дату и время создания объекта заказа.
    /// </summary>
    public DateTime Created { get; } = DateTime.Now;

    /// <summary>
    /// Адрес доставки.
    /// </summary>
    public Address DeliveryAddress { get; set; } = new();

    /// <summary>
    /// Возвращает и задает список товаров в заказе.
    /// </summary>
    public List<Item> Items { get; set; } = [];

    /// <summary>
    /// Возвращает суммарную стоимость товаров в корзине.
    /// </summary>
    public double Amount
        => Items
        .Select(item => item.Cost)
        .Sum();

    /// <summary>
    /// Создает экземпляр заказа с полями по умолчанию.
    /// </summary>
    public Order()
    {
        Id = IdGenerator.GetNext();
    }
}
