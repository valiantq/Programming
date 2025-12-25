using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит данные покупателя.
/// </summary>
public class Customer
{
    private string _fullName = "";

    /// <summary>
    /// Возвращает и задает универсальный идентификатор покупателя.
    /// </summary>
    public int Id { get; private init; }

    /// <summary>
    /// Возвращает и задает полное имя покупателя.
    /// </summary>
    public string FullName
    {
        get => _fullName;
        set
        {
            if (value != _fullName)
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(FullName));
                _fullName = value;
            }
        }
    }

    /// <summary>
    /// Возвращает и задает адрес доставки покупателя.
    /// </summary>
    public Address Address { get; set; } = new();
    
    /// <summary>
    /// Возвращает и задает корзину товаров покупателя.
    /// </summary>
    public Cart Cart { get; set; } = new();

    /// <summary>
    /// Возвращает и задает список заказов покупателя.
    /// </summary>
    public List<Order> Orders { get; set; } = [];

    /// <summary>
    /// Возвращает и задает признак приоритетности покупателя.
    /// </summary>
    public bool IsPriority { get; set; } = false;

    public List<IDiscount> Discounts { get; set; } = [];

    /// <summary>
    /// Создает экземпляр класса покупателя.
    /// </summary>
    public Customer(string fullName, Address address)
    {
        Id = IdGenerator.GetNext();
        FullName = fullName;
        Address = address;
        Discounts.Add(new PointsDiscount());
    }

    /// <summary>
    /// Создает экземпляр класса покупателя c полями по умолчанию.
    /// </summary>
    public Customer()
    {
        Id = IdGenerator.GetNext();
        Discounts.Add(new PointsDiscount());
    }
}
