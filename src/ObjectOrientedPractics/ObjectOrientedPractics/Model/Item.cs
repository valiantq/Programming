using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит данные товара.
/// </summary>
public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
{
    /// <summary>
    /// Происходит при изменении названия товара.
    /// </summary>
    public event EventHandler<EventArgs>? NameChanged;

    /// <summary>
    /// Происходит при изменении стоимости товара.
    /// </summary>
    public event EventHandler<EventArgs>? CostChanged;

    /// <summary>
    /// Происходит при изменении информации о товаре.
    /// </summary>
    public event EventHandler<EventArgs>? InfoChanged;

    /// <summary>
    /// Происходит при изменении категории товара.
    /// </summary>
    public event EventHandler<EventArgs>? CategoryChanged;

    private string _name = "";

    private string _info = ""; 
    
    private double _cost;

    private Category _category;

    /// <summary>
    /// Возвращает и задает универсальный идентефикатор товара.
    /// </summary>
    public int Id { get; private init; }

    /// <summary>
    /// Возвращает и задает название товара.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (value != _name)
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Name)); 
                _name = value;
                NameChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает описание товара.
    /// </summary>
    public string Info
    {
        get => _info;
        set
        {
            if (value != _info)
            {
                ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
                _info = value;
                InfoChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает стоимость товара.
    /// </summary>
    public double Cost
    {
        get => _cost;
        set
        {
            if (value != _cost)
            {
                ValueValidator.AssertInRange(nameof(Cost), value, 0, 100000);
                _cost = value;
                CostChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает категорию товара.
    /// </summary>
    public Category Category
    {
        get => _category;
        set
        {
            if (value != _category)
            {
                _category = value;
                CategoryChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Создает экземпляр товара.
    /// </summary>
    public Item(string name, string info, double cost, Category category)
    {
        Id = IdGenerator.GetNext();
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;
    }

    /// <summary>
    /// Создает экземпляр товара с полями по умолчанию.
    /// </summary>
    public Item()
    {
        Id = IdGenerator.GetNext();
    }

    public object Clone()
    {
        return new Item
        {
            Id = Id,
            Name = Name,
            Info = Info,
            Cost = Cost,
            Category = Category
        };
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj);
    }

    public bool Equals(Item? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Equals((object?)other);
    }

    public int CompareTo(Item? other)
    {
        ArgumentNullException.ThrowIfNull(other, nameof(other));

        return Cost.CompareTo(other.Cost);
    }
}
