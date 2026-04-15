using ContactsEditor.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace ContactsEditor.ViewModel;

/// <summary>
/// Хранит данные контакта и уведомляет об его изменениях.
/// </summary>
class ContactVM : INotifyPropertyChanged, ICloneable, IDataErrorInfo
{
    /// <summary>
    /// Максимальная длина строкового свойства.
    /// </summary>
    private const int _maxPropertyLength = 100;

    /// <summary>
    /// Хранимый контакт.
    /// </summary>
    private readonly Contact _contact;

    /// <summary>
    /// Создает объект класса ContactVM, который хранит указанный контакт.
    /// Если передан был null - будет создан новый контакт с полями по умолчанию.
    /// </summary>
    public ContactVM(Contact? contact)
    {
        if (contact is null)
        {
            _contact = new();
            return;
        }
        _contact = contact;
    }

    /// <summary>
    /// Создает объект класса ContactVM, который будет хранить
    /// новый контакт с указанными свойствами.
    /// </summary>
    public ContactVM(string name, string phoneNumber, string email)
    {
        _contact = new Contact
        {
            Name = name,
            PhoneNumber = phoneNumber,
            Email = email
        };
    }

    /// <summary>
    /// Создает объект класса ContactVM, который будет хранить
    /// новый контакт с свойствами по умолчанию.
    /// </summary>
    public ContactVM()
    {
        _contact = new Contact();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Возвращает или задает имя контакта.
    /// </summary>
    public string Name
    {
        get => _contact.Name;
        set
        {
            if (_contact.Name != value)
            {
                _contact.Name = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Возвращает или задает номер телефона контакта.
    /// </summary>
    public string PhoneNumber
    {
        get => _contact.PhoneNumber;
        set
        {
            if (_contact.PhoneNumber != value)
            {
                _contact.PhoneNumber = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Возвращает или задает адрес электронной почты контакта.
    /// </summary>
    public string Email
    {
        get => _contact.Email;
        set
        {
            if (_contact.Email != value)
            {
                _contact.Email = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Имена свойств хранящих данные контакта, которые проходят валидацию.
    /// </summary>
    private static readonly string[] _validatedProperties = ["Name", "PhoneNumber", "Email"];

    public string Error => string.Join('\n',
        _validatedProperties
        .Select(x => this[x])
        .Where(x => !string.IsNullOrEmpty(x)));
        
    public string this[string columnName]
    {
        get
        {
            string error = "";
            switch (columnName)
            {
                case "Name":
                    if (Name.Length > _maxPropertyLength)
                    {
                        error = "Имя должно быть короче 100 символов.";
                    }
                    break;
                case "PhoneNumber":
                    if (PhoneNumber.Length > _maxPropertyLength)
                    {
                        error = "Номер телефона должен быть короче 100 символов.";
                    }
                    if (!Regex.IsMatch(PhoneNumber, @"^[\d\(\)\+\- ]*$"))
                    {
                        error += " Номер телефона должен состоять только из цифр и символов ()+- ";
                    }
                    break;
                case "Email":
                    if (Email.Length > _maxPropertyLength)
                    {
                        error = "Email должен быть короче 100 символов.";
                    }
                    else if (!Email.Contains('@'))
                    {
                        error += " Email должен содержать символ \"@\".";
                    }
                    break;
            }
            return error;
        }
    }

    public object Clone()
    {
        return new ContactVM(Name, PhoneNumber, Email);
    }

    /// <summary>
    /// Оповещает об изменения указанного свойства.
    /// </summary>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new(propertyName));
    }
}
