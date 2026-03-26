using System.ComponentModel;
using System.Windows.Input;
using View.Model;

namespace View.ViewModel;

/// <summary>
/// Представляет модель представления (ViewModel) для контактной информации, поддерживающую уведомление об изменениях
/// свойств.
/// </summary>
class MainVM : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Возвращает и задает имя контакта.
    /// </summary>
    public string Name
    {
        get => _contact.Name;
        set
        {
            if (_contact.Name != value)
            {
                _contact.Name = value;
                PropertyChanged?.Invoke(this, new(nameof(Name)));
            }
        }
    }

    /// <summary>
    /// Возвращает и задает номер телефона контакта.
    /// </summary>
    public string PhoneNumber
    { 
        get => _contact.PhoneNumber;
        set
        {
            if (_contact.PhoneNumber != value)
            {
                _contact.PhoneNumber = value;
                PropertyChanged?.Invoke(this, new(nameof(PhoneNumber)));
            }
        }
    }

    /// <summary>
    /// Возвращает и задает адрес электронной почты контакта.
    /// </summary>
    public string Email
    {
        get => _contact.Email;
        set
        {
            if (_contact.Email != value)
            {
                _contact.Email = value;
                PropertyChanged?.Invoke(this, new(nameof(Email)));
            }
        }
    }

    /// <summary>
    /// Возвращает и задает команду на сохранение данных контакта в файл.
    /// </summary>
    public ICommand SaveCommand { get; set; } = new SaveCommand();

    /// <summary>
    /// Возвращает и задает команду на загрузку данных контакта из файла.
    /// </summary>
    public ICommand LoadCommand { get; set; } = new LoadCommand();

    /// <summary>
    /// Хранит данные контакта для редактирования и отображения.
    /// </summary>
    private Contact _contact = new()
    {
        Name = "Смирнов Юрий",
        PhoneNumber = "+7-913-111-22-33",
        Email = "yuri.smirnov@no.mail"
    };
}
