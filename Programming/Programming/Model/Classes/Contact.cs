namespace Programming.Model;

/// <summary>
/// Контакт в телефонной книжке
/// </summary>
public class Contact
{
    /// <summary>
    /// Имя
    /// </summary>
    private string _name = "";

    /// <summary>
    /// Отчество/второе имя
    /// </summary>
    private string _middleName = "";

    /// <summary>
    /// Фамилия
    /// </summary>
    private string _surname = "";

    /// <summary>
    /// Имя
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (value != _name)
            {
                Validator.AssertContainsOnlyLetters(nameof(Name), value);
                _name = value;
            }
        }
    }

    /// <summary>
    /// Отчество/второе имя
    /// </summary>
    public string MiddleName
    {
        get => _middleName;
        set
        {
            if (value != _middleName)
            {
                Validator.AssertContainsOnlyLetters(nameof(MiddleName), value);
                _middleName = value;
            }
        }
    }

    /// <summary>
    /// Фамилия
    /// </summary>
    public string Surname
    {
        get => _surname;
        set
        {
            if (value != _surname)
            {
                Validator.AssertContainsOnlyLetters(nameof(Surname), value);
                _surname = value;
            }
        }
    }

    /// <summary>
    /// Описание
    /// </summary>
    public string Description { get; set; } = "";

    /// <summary>
    /// Номер телефона
    /// </summary>
    private string _phoneNumber = "";

    /// <summary>
    /// Номер телефона
    /// </summary>
    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (value != _phoneNumber)
            {
                Validator.AssertPhoneNumber(nameof(PhoneNumber), value);
                _phoneNumber = value;
            }
        }
    }
        
    /// <summary>
    /// Создает объект, представляющий собой телефонный контакт
    /// </summary>
    public Contact(string phoneNumber,
                   string name,
                   string middleName,
                   string surname,
                   string description)
    {
        PhoneNumber = phoneNumber;
        Name = name;
        MiddleName = middleName;
        Surname = surname;
        Description = description;
    }

    /// <summary>
    /// Создает экземпляр без инициализации полей
    /// </summary>
    public Contact() { }
}
