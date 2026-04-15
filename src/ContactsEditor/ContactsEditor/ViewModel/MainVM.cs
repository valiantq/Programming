using ContactsEditor.Model.Services;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactsEditor.ViewModel;

/// <summary>
/// Представляет модель представления для интерфейса со списоком контактов.
/// </summary>
class MainVM : ObservableObject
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
        SaveContactsCommand = new RelayCommand(ExecuteSaveContactsCommand);

        Contacts.CollectionChanged += (s, e) => NotifyButtonsCanExecuteChanged();

        LoadContacts();
    }

    /// <summary>
    /// Возвращает коллекцию контактов для отображения.
    /// </summary>
    public ObservableCollection<ContactVM> Contacts { get; set; } = [];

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
                SetProperty(ref _selectedContact, value);
            }
            // Отмена редактирования.
            else
            {
                SetProperty(_editingContact, value,
                    (value) =>
                    {
                        Mode = Mode.Display;
                        _selectedContact = value;
                    });
            }
            NotifyButtonsCanExecuteChanged();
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
            SetProperty(ref _mode, value);

            // Так как при изменении режима DisplayedContact
            // может возвращать значения разных полей.
            OnPropertyChanged(nameof(DisplayedContact));

            NotifyButtonsCanExecuteChanged();
        }
    }

    /// <summary>
    /// Возвращает команду на добавление нового контакта.
    /// </summary>
    public RelayCommand AddCommand { get; }

    /// <summary>
    /// Возвращает команду на удаление выбранного контакта.
    /// </summary>
    public RelayCommand RemoveCommand { get; }

    /// <summary>
    /// Вовзвращает команду на начало редактирования выбранного контакта.
    /// </summary>
    public RelayCommand EditCommand { get; }

    /// <summary>
    /// Возвращает команду на применение изменений к выбранному контакту.
    /// </summary>
    public RelayCommand ApplyCommand { get; }

    /// <summary>
    /// Возвращает команду на сохранение списка контактов в файл.
    /// </summary>
    public RelayCommand SaveContactsCommand { get; }

    #region Методы для команд

    /// <summary>
    /// Проверяет можно ли добавить новый контакт.
    /// </summary>
    private bool CanExecuteAddCommand()
    {
        return Mode == Mode.Display;
    }

    /// <summary>
    /// Создает новый контакт и начинает его редактирование.
    /// </summary>
    private void ExecuteAddCommand()
    {
        _editingContact = new();
        Mode = Mode.Add;
    }

    /// <summary>
    /// Проверяет можно ли добавить новый контакт.
    /// </summary>
    private bool CanExecuteRemoveCommand()
    {
        return Mode == Mode.Display && Contacts.Count > 0 && _selectedContact is not null;
    }

    /// <summary>
    /// Удаляет выбранный контакт.
    /// </summary>
    private void ExecuteRemoveCommand()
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
    private bool CanExecuteEditCommand()
    {
        return Mode == Mode.Display && DisplayedContact != null;
    }

    /// <summary>
    /// Начинает редактирование выбранного контакта.
    /// </summary>
    private void ExecuteEditCommand()
    {
        _editingContact = (ContactVM)_selectedContact!.Clone();
        Mode = Mode.Edit;
    }

    /// <summary>
    /// Проверяет, можно ли принять изменения контакта.
    /// </summary>
    private bool CanExecuteApplyCommand()
    {
        return (Mode == Mode.Add || Mode == Mode.Edit) &&
            string.IsNullOrEmpty(_editingContact!.Error);
    }

    /// <summary>
    /// Применяет изменения контакта.
    /// </summary>
    private void ExecuteApplyCommand()
    {
        if (Mode == Mode.Edit)
        {
            Contacts[Contacts.IndexOf(_selectedContact!)] = _editingContact!;
        }
        else if (Mode == Mode.Add)
        {
            Contacts.Add(_editingContact!);
        }
        Mode = Mode.Display;
        DisplayedContact = _editingContact!;
    }

    /// <summary>
    /// Загружает список контактов из файла.
    /// </summary>
    private void ExecuteSaveContactsCommand()
    {
        ContactsSerializer.SerializeContacts(
            Contacts
            .Select(x => new Model.Contact
            (
                x.Name,
                x.PhoneNumber,
                x.Email
            )));
    }

    #endregion

    /// <summary>
    /// Сохраняет список контактов в файл.
    /// </summary>
    private void LoadContacts()
    {
        Contacts = new((ContactsSerializer.DeserializeContacts() ?? [])
            .Select(x => new ContactVM
            (
                x.Name,
                x.PhoneNumber,
                x.Email
            )));
    }

    private void NotifyButtonsCanExecuteChanged()
    {
        AddCommand.NotifyCanExecuteChanged();
        RemoveCommand.NotifyCanExecuteChanged();
        EditCommand.NotifyCanExecuteChanged();
        ApplyCommand.NotifyCanExecuteChanged();
    }
}
