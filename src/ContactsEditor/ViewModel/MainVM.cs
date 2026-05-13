using ContactsEditor.Model.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactsEditor.ViewModel;

/// <summary>
/// Представляет модель представления для интерфейса со списоком контактов.
/// </summary>
public partial class MainVM : ObservableObject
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
        Contacts.CollectionChanged += (s, e) => RemoveContactCommand.NotifyCanExecuteChanged();

        LoadContacts();
    }

    /// <summary>
    /// Возвращает коллекцию контактов для отображения.
    /// </summary>
    public ObservableCollection<ContactVM> Contacts { get; } = [];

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
            DisplayedContact?.PropertyChanged -= OnDisplayedContactPropertyChanged;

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

            DisplayedContact?.PropertyChanged += OnDisplayedContactPropertyChanged;
            OnExecutionPossibilityConditionsChanged();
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

            OnExecutionPossibilityConditionsChanged();
        }
    }

    #region Методы для команд

    /// <summary>
    /// Проверяет можно ли добавить новый контакт.
    /// </summary>
    private bool CanStartAddingContact()
    {
        return Mode == Mode.Display;
    }

    /// <summary>
    /// Создает новый контакт и начинает его редактирование.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStartAddingContact))]
    private void StartAddingContact()
    {
        _editingContact = new ContactVM();
        _selectedContact?.PropertyChanged -= OnDisplayedContactPropertyChanged;
        _editingContact.PropertyChanged += OnDisplayedContactPropertyChanged;

        Mode = Mode.Add;
        OnPropertyChanged(nameof(DisplayedContact));
    }

    /// <summary>
    /// Проверяет можно ли добавить новый контакт.
    /// </summary>
    private bool CanRemoveContact()
    {
        return Mode == Mode.Display && Contacts.Count > 0 && _selectedContact is not null;
    }

    /// <summary>
    /// Удаляет выбранный контакт.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanRemoveContact))]
    private void RemoveContact()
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

        Contacts[i].PropertyChanged -= OnDisplayedContactPropertyChanged;
        Contacts.RemoveAt(i);
    }

    /// <summary>
    /// Проверяет, можно ли начать редактирование выбранного контакта.
    /// </summary>
    private bool CanStartEditingContact()
    {
        return Mode == Mode.Display && DisplayedContact != null;
    }

    /// <summary>
    /// Начинает редактирование выбранного контакта.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStartEditingContact))]
    private void StartEditingContact()
    {
        _editingContact = (ContactVM)_selectedContact!.Clone();

        _selectedContact.PropertyChanged -= OnDisplayedContactPropertyChanged;
        _editingContact.PropertyChanged += OnDisplayedContactPropertyChanged;

        Mode = Mode.Edit;
        OnPropertyChanged(nameof(DisplayedContact));
    }

    /// <summary>
    /// Проверяет, можно ли принять изменения контакта.
    /// </summary>
    private bool CanApplyChanges()
    {
        return (Mode == Mode.Add || Mode == Mode.Edit) &&
            string.IsNullOrEmpty(DisplayedContact?.Error);
    }

    /// <summary>
    /// Применяет изменения контакта.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanApplyChanges))]
    private void ApplyChanges()
    {
        if (Mode == Mode.Edit)
        {
            Contacts[Contacts.IndexOf(_selectedContact!)] = _editingContact!;
        }
        else if (Mode == Mode.Add)
        {
            Contacts.Add(_editingContact!);
        }
        DisplayedContact = _editingContact!;
        Mode = Mode.Display;
    }

    /// <summary>
    /// Сохраняет список контактов в файл.
    /// </summary>
    [RelayCommand]
    private void SaveContacts()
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
    /// Загружает список контактов из файла.
    /// </summary>
    private void LoadContacts()
    {
        var deserializedContacts = ContactsSerializer.DeserializeContacts() ?? [];
        Contacts.Clear();

        foreach (var contact in deserializedContacts)
        {
            Contacts.Add(new ContactVM(contact.Name, contact.PhoneNumber, contact.Email));
        }
    }

    /// <summary>
    /// Уведомляет об изменении условий возможности выполнения операций.
    /// </summary>
    private void OnExecutionPossibilityConditionsChanged()
    {
        StartAddingContactCommand.NotifyCanExecuteChanged();
        RemoveContactCommand.NotifyCanExecuteChanged();
        StartEditingContactCommand.NotifyCanExecuteChanged();
        ApplyChangesCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Реагирует на изменение свойств отображаемого контакта.
    /// </summary>
    private void OnDisplayedContactPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        ApplyChangesCommand.NotifyCanExecuteChanged();
    }
}
