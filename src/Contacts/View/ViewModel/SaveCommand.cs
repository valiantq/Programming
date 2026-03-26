using System.Windows.Input;
using View.Model;
using View.Model.Services;

namespace View.ViewModel;

/// <summary>
/// Представляет команду для сохранения данных контакта.
/// </summary>
class SaveCommand : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    /// <summary>
    /// Сохраняет данные контакта из переданного объекта MainVM в файл.
    /// </summary>
    public void Execute(object? parameter)
    {
        if (parameter is not MainVM vm)
        {
            throw new ArgumentException("Параметр должен быть объектом класса MainVM", nameof(parameter));
        }
        Contact contact = new()
        {
            Name = vm.Name,
            PhoneNumber = vm.PhoneNumber,
            Email = vm.Email
        };

        ContactSerializer.SerializeContact(contact);
    }
}
