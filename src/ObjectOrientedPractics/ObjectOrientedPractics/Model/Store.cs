namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит данные программы.
/// </summary>
public class Store
{
    private List<Item> _items = [];

    private List<Customer> _customers = [];

    /// <summary>
    /// Список товаров.
    /// </summary>
    public List<Item> Items
    {
        get => _items;
        set
        {
            if (_items != value)
            {
                _items = value;
            }
        }
    }

    /// <summary>
    /// Список покупателей.
    /// </summary>
    public List<Customer> Customers
    {
        get => _customers;
        set
        {
            if (_customers != value)
            {
                _customers = value;
            }
        }
    }

    /// <summary>
    /// Создает объект <see cref="Store"/> с пустыми списками.
    /// </summary>
    public Store() { }
}
