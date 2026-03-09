using ObjectOrientedPractices.Model;

namespace ObjectOrientedPractices.View.Tabs;

public partial class AddressControl : UserControl
{
    /// <summary>
    /// Возвращает и задает признак доступности редактирования адреса.
    /// false означает, что элемент позволяет редактировать адрес. true - что нет.
    /// </summary>
    public bool IsReadOnly
    {
        get => !IndexTextBox.Enabled;
        set
        {
            IndexTextBox.Enabled = !value;
            CountryTextBox.Enabled = !value;
            CityTextBox.Enabled = !value;
            StreetTextBox.Enabled = !value;
            BuildingTextBox.Enabled = !value;
            ApartmentTextBox.Enabled = !value;
        }
    }

    private Address? _address;

    /// <summary>
    /// Возвращает и задает редактируемый адрес.
    /// При задании адреса выводит на экран информацию о нем.
    /// </summary>
    public Address? Address
    {
        get => _address;
        set
        {
            if (value != _address)
            {
                _address = value;
                ShowAddressInfo(value);
            }
        }
    }

    private void ShowAddressInfo(Address? address)
    {
        if (address != null)
        {
            IndexTextBox.Text = address.Index.ToString();
            CountryTextBox.Text = address.Country;
            CityTextBox.Text = address.City;
            StreetTextBox.Text = address.Street;
            BuildingTextBox.Text = address.Building;
            ApartmentTextBox.Text = address.Apartment;
        }
        else
        {
            IndexTextBox.Text = "";
            CountryTextBox.Text = "";
            CityTextBox.Text = "";
            StreetTextBox.Text = "";
            BuildingTextBox.Text = "";
            ApartmentTextBox.Text = "";
        }
    }

    public AddressControl()
    {
        InitializeComponent();
    }

    #region Валидация

    private void IndexTextBox_TextChanged(object sender, EventArgs e)
    {
        if (Address is null) return;

        try
        {
            Address.Index = int.Parse(IndexTextBox.Text);
            ValidationErrorProvider.SetError(IndexTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(IndexTextBox,
                "Индекс должен быть шестизначным числом.");
        }
    }

    private void CountryTextBox_TextChanged(object sender, EventArgs e)
    {
        if (Address is null) return;

        try
        {
            Address.Country = CountryTextBox.Text;
            ValidationErrorProvider.SetError(CountryTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(CountryTextBox,
                "Название страны должно быть длиной до 50 символов.");
        }
    }

    private void CityTextBox_TextChanged(object sender, EventArgs e)
    {
        if (Address is null) return;

        try
        {
            Address.City = CityTextBox.Text;
            ValidationErrorProvider.SetError(CityTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(CityTextBox,
                "Название города/населенного пункта должно быть длиной до 50 символов.");
        }
    }

    private void StreetTextBox_TextChanged(object sender, EventArgs e)
    {
        if (Address is null) return;

        try
        {
            Address.Street = StreetTextBox.Text;
            ValidationErrorProvider.SetError(StreetTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(StreetTextBox,
                "Название улицы должно быть длиной до 100 символов.");
        }
    }

    private void BuildingTextBox_TextChanged(object sender, EventArgs e)
    {
        if (Address is null) return;

        try
        {
            Address.Building = BuildingTextBox.Text;
            ValidationErrorProvider.SetError(BuildingTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(BuildingTextBox,
                "Номер строения должен быть длиной до 10 символов.");
        }
    }

    private void ApartmentTextBox_TextChanged(object sender, EventArgs e)
    {
        if (Address is null) return;

        try
        {
            Address.Apartment = ApartmentTextBox.Text;
            ValidationErrorProvider.SetError(ApartmentTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(ApartmentTextBox,
                "Номер квартиры должен быть длиной до 10 символов.");
        }
    }

    #endregion
}
