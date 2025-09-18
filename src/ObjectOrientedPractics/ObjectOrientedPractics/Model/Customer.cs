using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные покупателя.
/// </summary>
public class Customer
{
    private string _fullName = "";

    private string _address = "";

    /// <summary>
    /// Возвращает и задает универсальный идентефикатор покупателя.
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
    public string Address
    {
        get => _address;
        set
        {
            if (_address != value)
            {
                ValueValidator.AssertStringOnLength(value, 500, nameof(Address));
                _address = value;
            }
        }
    }

    /// <summary>
    /// Создает экземпляр класса покупателя.
    /// </summary>
    public Customer(string fullName, string address)
    {
        Id = IdGenerator.GetNextCustomerId();
        FullName = fullName;
        Address = address;
    }

    /// <summary>
    /// Создает экземпляр класса покупателя c полями по умолчанию.
    /// </summary>
    public Customer()
    {
        Id = IdGenerator.GetNextCustomerId();
    }

    public override string ToString()
    {
        return $"{FullName} - {Address}. ID:{Id}";
    }
}
