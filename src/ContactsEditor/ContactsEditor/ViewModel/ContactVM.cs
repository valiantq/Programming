using ContactsEditor.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ContactsEditor.ViewModel;

/// <summary>
/// Хранит данные контакта и уведомляет об его изменениях.
/// </summary>
class ContactVM : INotifyPropertyChanged, ICloneable
{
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
