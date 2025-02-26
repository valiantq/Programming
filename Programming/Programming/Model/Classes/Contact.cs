using System.Text.RegularExpressions;

namespace Programming.Model;

/// <summary>
/// Контакт в телефонной книжке
/// </summary>
public class Contact
{
    /// <summary>
    /// Имя
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Отчество/второе имя
    /// </summary>
    public string? MiddleName { get; set; }

    /// <summary>
    /// Фамилия
    /// </summary>
    public string? Surname { get; set; }

    /// <summary>
    /// Описание
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Регулярное выражение, для валидации номера телефона
    /// </summary>
    private static readonly Regex phoneNumberRegex = new(@"^\+?\d{1,3}-?(\d{3}|\(\d{3}\))-?\d{3}-?\d{2}-?\d{2}$");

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
                if (value is null)
                {
                    phoneNumber = value;
                    return;
                }
                
                if (!phoneNumberRegex.IsMatch(value)) throw new ArgumentException("Номер телефона был некоректным");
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
