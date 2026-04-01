using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ContactsEditor.ViewModel;

/// <summary>
/// Представляет модель представления для интерфейса со списоком контактов.
/// </summary>
class MainVM : INotifyPropertyChanged
{
    /// <summary>
    /// Показывает, происходит ли редактирование или добавление контакта.
    /// </summary>
    private Mode _mode = Mode.Display;

    /// <summary>
    /// Контакт, выбранный в списке.
    /// </summary>
    private ContactVM? _selectedContact;

    /// <summary>
    /// Редактируемый или добавляемый контакт до применения изменений.
    /// </summary>
    private ContactVM? _editingContact;

    /// <summary>
    /// Создает экземпляр MainVM.
    /// </summary>
    public MainVM()
    {
        AddCommand = new RelayCommand(ExecuteAddCommand, CanExecuteAddCommand);
        RemoveCommand = new RelayCommand(ExecuteRemoveCommand, CanExecuteRemoveCommand);
        EditCommand = new RelayCommand(ExecuteEditCommand, CanExecuteEditCommand);
        ApplyCommand = new RelayCommand(ExecuteApplyCommand, CanExecuteApplyCommand);
    }

    /// <summary>
    /// Уведомляет об измененях значений всех свойств.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Возвращает коллекцию контактов для отображения.
    /// </summary>
    public ObservableCollection<ContactVM> Contacts { get; set; } =
        [
        new("Иван", "+7952812", "asd@a.z"),
        new("Алексей", "123134", "as3423d@a.z"),
        new("Мария", "200020", "asasdd@a.z")
        ];

    /// <summary>
    /// Возвращает и задает выбранный в списке контакт.
    /// </summary>
    public ContactVM? DisplayedContact
    {
        get
        {
            return Mode == Mode.Display ? _selectedContact : _editingContact;
        }
        set
        {
            if (Mode == Mode.Display)
            {
                if (_selectedContact == value) return;
                _selectedContact = value;
            }
            // Отмена редактирования.
            else
            {
                if (_editingContact == value) return;
                Mode = Mode.Display;
            }
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Возвращает и задает флаг, показывающий происходит ли редактирование контакта.
    /// </summary>
    public Mode Mode
    {
        get => _mode;
        set
        {
            if (_mode != value)
            {
                _mode = value;
                OnPropertyChanged();

                // Так как при изменении режима DisplayedContact
                // может возвращать значения разных полей.
                OnPropertyChanged(nameof(DisplayedContact));
            }
        }
    }

    /// <summary>
    /// Возвращает команду на добавление нового контакта.
    /// </summary>
    public ICommand AddCommand { get; }

    /// <summary>
    /// Возвращает команду на удаление выбранного контакта.
    /// </summary>
    public ICommand RemoveCommand { get; }

    /// <summary>
    /// Вовзвращает команду на начало редактирования выбранного контакта.
    /// </summary>
    public ICommand EditCommand { get; }

    /// <summary>
    /// Возвращает команду на применение изменений к выбранному контакту.
    /// </summary>
    public ICommand ApplyCommand { get; }

    #region Методы для команд

    /// <summary>
    /// Проверяет можно ли добавить новый контакт.
    /// </summary>
    private bool CanExecuteAddCommand(object? parameter)
    {
        return Mode == Mode.Display;
    }

    /// <summary>
    /// Создает новый контакт и начинает его редактирование.
    /// </summary>
    private void ExecuteAddCommand(object? parameter)
    {
        _editingContact = new();
        Mode = Mode.Add;
    }

    /// <summary>
    /// Проверяет можно ли добавить новый контакт.
    /// </summary>
    private bool CanExecuteRemoveCommand(object? parameter)
    {
        return Mode == Mode.Display && Contacts.Count > 0 && _selectedContact is not null;
    }

    /// <summary>
    /// Удаляет выбранный контакт.
    /// </summary>
    private void ExecuteRemoveCommand(object? parameter)
    {
        int i = Contacts.IndexOf(DisplayedContact!);
        if (Contacts.Count == 1)
        {
            DisplayedContact = null;
        }
        else if (i == Contacts.Count - 1)
        {
            DisplayedContact = Contacts[^2];
        }
        else
        {
            DisplayedContact = Contacts[i + 1];
        }

        Contacts.RemoveAt(i);
    }

    /// <summary>
    /// Проверяет, можно ли начать редактирование выбранного контакта.
    /// </summary>
    private bool CanExecuteEditCommand(object? parameter)
    {
        return Mode == Mode.Display && DisplayedContact != null;
    }

    /// <summary>
    /// Начинает редактирование выбранного контакта.
    /// </summary>
    private void ExecuteEditCommand(object? parameter)
    {
        _editingContact = new()
        {
            Name = _selectedContact!.Name,
            PhoneNumber = _selectedContact!.PhoneNumber,
            Email = _selectedContact!.Email
        };
        Mode = Mode.Edit;
    }

    /// <summary>
    /// Проверяет, можно ли принять изменения контакта.
    /// </summary>
    private bool CanExecuteApplyCommand(object? parameter)
    {
        return Mode == Mode.Add || Mode == Mode.Edit;
    }

    /// <summary>
    /// Применяет изменения контакта.
    /// </summary>
    private void ExecuteApplyCommand(object? parameter)
    {
        if (Mode == Mode.Edit)
        {
            Contacts[Contacts.IndexOf(_selectedContact!)] = _editingContact!;
        }
        else if (Mode == Mode.Add)
        {
            Contacts.Add(_editingContact!);
            DisplayedContact = _editingContact;
        }
        Mode = Mode.Display;
    }

    #endregion

    /// <summary>
    /// Оповещает об изменения указанного свойства.
    /// </summary>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new(propertyName));
    }
}
