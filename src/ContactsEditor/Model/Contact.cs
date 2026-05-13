namespace ContactsEditor.Model;

/// <summary>
/// Хранит данные контакта.
/// </summary>
public class Contact : ICloneable
{
    /// <summary>
    /// Инициализирует новый экземпляр класса Contact с указанными именем, номером телефона и адресом электронной почты.
    /// </summary>
    public Contact(string name, string phoneNumber, string email)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    /// <summary>
    /// Создает новый экземпляр класса Contact с полями по умолчанию.
    /// </summary>
    public Contact() { }

    /// <summary>
    /// Возвращает или задает имя контакта.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Возвращает или задает номер телефона контакта.
    /// </summary>
    public string PhoneNumber { get; set; } = "";

    /// <summary>
    /// Возвращает или задает адрес электронной почты контакта.
    /// </summary>
    public string Email { get; set; } = "";

    public object Clone()
    {
        return new Contact(Name, PhoneNumber, Email);
    }
}
