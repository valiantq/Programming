using System.Text.RegularExpressions;

namespace Programming.Model;

/// <summary>
/// Контакт в телефонной книжке
/// </summary>
class Contact
{
    /// <summary>
    /// Имя
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Отчество/второе имя
    /// </summary>
    public string MiddleName { get; set; }

    /// <summary>
    /// Фамилия
    /// </summary>
    public string Surname { get; set; }

    /// <summary>
    /// Регулярное выражение, для валидации номера телефона
    /// </summary>
    private static Regex phoneNumberRegex = new(@"(\+7|8)-\d{3}-\d{3}-\d{4}");

    /// <summary>
    /// Номер телефона
    /// </summary>
    private string phoneNumber;

    /// <summary>
    /// Номер телефона
    /// </summary>
    public string PhoneNumber
    {
        get => phoneNumber;
        set
        {
            if (value != phoneNumber)
            {
                
            }
        }
    }



}
