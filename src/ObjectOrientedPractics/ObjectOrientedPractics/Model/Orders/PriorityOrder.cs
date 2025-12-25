namespace ObjectOrientedPractices.Model;

using ObjectOrientedPractices.Services;

/// <summary>
/// Хранит данные заказа, с выбором даты и времени доставки.
/// </summary>
public class PriorityOrder : Order
{
    /// <summary>
    /// Возвращает или задает дату доставки заказа.
    /// </summary>
    public DateTime DeliveryDate
    {
        get => _deliveryDate;
        set
        {
            if (value != _deliveryDate)
            {
                ValueValidator.AssertDateTimeInFuture(nameof(DeliveryDate), value);
                _deliveryDate = value;
            }
        }
    }

    /// <summary>
    /// Возвращает или задает время доставки заказа
    /// из возможных вариантов <see cref="DeliveryTimeOptions"/>.
    /// </summary>
    public string DeliveryTime
    {
        get => _deliveryTime;
        set
        {
            if (value != _deliveryTime)
            {
                ValueValidator.AssertEnumerableContainsValue(
                    nameof(DeliveryTime), value, DeliveryTimeOptions);
                _deliveryTime = value;
            }
        }
    }

    /// <summary>
    /// Доступные варианты времени доставки.
    /// </summary>
    public static string[] DeliveryTimeOptions { get; } =
        [
            "9:00 – 11:00",
            "11:00 – 13:00",
            "13:00 – 15:00",
            "15:00 – 17:00",
            "17:00 – 19:00",
            "19:00 – 21:00"
        ];

    /// <summary>
    /// Создает экземпляр класса <see cref="PriorityOrder"/>.
    /// </summary>
    /// <param name="items">Список товаров, который будет скопирован в заказ.</param>
    /// <param name="deliveryAddress">Адрес доставки.</param>
    /// <param name="deliveryDate">Дата доставки.</param>
    /// <param name="deliveryTime">Время доставки из возможных вариантов <see cref="DeliveryTimeOptions"/>.</param>
    public PriorityOrder(List<Item> items, Address deliveryAddress,
        DateTime deliveryDate, string deliveryTime)
        : base(items, deliveryAddress)
    {
        DeliveryDate = deliveryDate;
        DeliveryTime = deliveryTime;
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="PriorityOrder"/>.
    /// </summary>
    public PriorityOrder() : base() { }

    private DateTime _deliveryDate = DateTime.Now.AddDays(15);

    private string _deliveryTime = DeliveryTimeOptions[DeliveryTimeOptions.Length / 2];
}
