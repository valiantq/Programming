using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит данные заказа.
/// </summary>
public class Order
{
    /// <summary>
    /// Универсальный идентификатор заказа.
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
    /// Возвращает и задает статус заказа.
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.New;

    /// <summary>
    /// Возвращает суммарную стоимость товаров в заказе.
    /// </summary>
    public double Amount
        => Items
        .Select(item => item.Cost)
        .Sum();

    /// <summary>
    /// Возвращает и задает сумму скидки, примененной к заказу.
    /// </summary>
    public double DiscountAmount
    {
        get => _discountAmount;
        set
        {
            if (value != _discountAmount)
            {
                ValueValidator.AssertInRange(nameof(DiscountAmount), value, 0, Amount);
                _discountAmount = value;
            }
        }
    }

    /// <summary>
    /// Возвращает итоговую сумму заказа с учетом примененной скидки.
    /// </summary>
    public double Total => Amount - DiscountAmount;

    /// <summary>
    /// Создает экземпляр заказа с полями по умолчанию.
    /// </summary>
    public Order(List<Item> items, Address deliveryAddress)
    {
        Id = IdGenerator.GetNext();
        Items = items;
        DeliveryAddress = deliveryAddress;
    }

    /// <summary>
    /// Создает экземпляр заказа с полями по умолчанию.
    /// </summary>
    public Order()
    {
        Id = IdGenerator.GetNext();
    }

    private double _discountAmount;
}
