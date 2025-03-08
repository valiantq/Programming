namespace Programming.Model;

/// <summary>
/// Контакт в телефонной книжке
/// </summary>
public class Contact
{
    /// <summary>
    /// Имя
    /// </summary>
    private string? name;

    /// <summary>
    /// Отчество/второе имя
    /// </summary>
    private string? middleName;

    /// <summary>
    /// Фамилия
    /// </summary>
    private string? surname;

    /// <summary>
    /// Имя
    /// </summary>
    public string? Name
    {
        get => name;
        set
        {
            if (value != name)
            {
                if (value is not null) Validator.AssertContainsOnlyLetters(nameof(Name), value);
                name = value;
            }
        }
    }

    /// <summary>
    /// Отчество/второе имя
    /// </summary>
    public string? MiddleName
    {
        get => middleName;
        set
        {
            if (value != middleName)
            {
                if (value is not null) Validator.AssertContainsOnlyLetters(nameof(MiddleName), value);
                middleName = value;
            }
        }
    }

    /// <summary>
    /// Фамилия
    /// </summary>
    public string? Surname
    {
        get => surname;
        set
        {
            if (value != surname)
            {
                if (value is not null) Validator.AssertContainsOnlyLetters(nameof(Surname), value);
                surname = value;
            }
        }
    }

    /// <summary>
    /// Описание
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    private string? phoneNumber;

    /// <summary>
    /// Номер телефона
    /// </summary>
    public string? PhoneNumber
    {
        get => phoneNumber;
        set
        {
            if (value != phoneNumber)
            {
                
                if (value is not null) Validator.AssertPhoneNumber(nameof(PhoneNumber), value);
                phoneNumber = value;
            }
        }
    }
        
    /// <summary>
    /// Создает объект, представляющий собой телефонный контакт
    /// </summary>
    public Contact(string phoneNumber,
                   string name,
                   string? middleName,
                   string? surname,
                   string? description)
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
