using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит данные определенного адреса.
/// </summary>
public class Address : ICloneable, IEquatable<Address>
{
    /// <summary>
    /// Происходит при изменении адреса.
    /// </summary>
    public event EventHandler<EventArgs>? AddressChanged;

    /// <summary>
    /// Возвращает и задает индекс.
    /// </summary>
    public int Index
    {
        get => _index;
        set
        {
            if (value != _index)
            {
                ValueValidator.AssertInRange(
                    nameof(Index), value, 100000, 1000000);
                _index = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает страну.
    /// </summary>
    public string Country
    {
        get => _country;
        set
        {
            if (value != _country)
            {
                ValueValidator.AssertStringOnLength(
                    value, 50, nameof(Country));
                _country = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает город (населенный пункт).
    /// </summary>
    public string City
    {
        get => _city;
        set
        {
            if (value != _city)
            {
                ValueValidator.AssertStringOnLength(
                    value, 50, nameof(City));
                _city = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает улицу.
    /// </summary>
    public string Street
    {
        get => _street;
        set
        {
            if (value != _street)
            {
                ValueValidator.AssertStringOnLength(
                    value, 100, nameof(Street));
                _street = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает номер дома.
    /// </summary>
    public string Building
    {
        get => _building;
        set
        {
            if (_building != value)
            {
                ValueValidator.AssertStringOnLength(
                    value, 10, nameof(Building));
                _building = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задает квартиру/помещение.
    /// </summary>
    public string Apartment
    {
        get => _apartment;
        set
        {
            if (value != _apartment)
            {
                ValueValidator.AssertStringOnLength(
                    value, 10, nameof(Apartment));
                _apartment = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private int _index;

    private string _country = "";

    private string _city = "";

    private string _street = "";

    private string _building = "";

    private string _apartment = "";

    /// <summary>
    /// Создает экземпляр адреса.
    /// </summary>
    public Address(int index, string country, string city,
        string street, string building, string apartment)
    {
        Index = index;
        Country = country;
        City = city;
        Street = street;
        Building = building;
        Apartment = apartment;
    }

    /// <summary>
    /// Создает экземпляр адреса со значениями полей по умолчанию.
    /// </summary>
    public Address() { }

    public object Clone()
    {
        return new Address
        {
            Index = Index,
            Country = Country,
            City = City,
            Street = Street,
            Building = Building,
            Apartment = Apartment
        };
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj);
    }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Equals((Address?)other);
    }
}
