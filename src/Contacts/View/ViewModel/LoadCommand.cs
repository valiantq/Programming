using System.Windows.Input;
using View.Model;
using View.Model.Services;

namespace View.ViewModel;

/// <summary>
/// Представляет команду для загрузки данных контакта из файла.
/// </summary>
class LoadCommand : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    /// <summary>
    /// Загружает данные контакта из файла и присваивает их
    /// в соответствующие свойства переданного объекта MainVM.
    /// </summary>
    public void Execute(object? parameter)
    {
        if (parameter is not MainVM vm)
        {
            throw new ArgumentException("Параметр должен быть объектом класса MainVM", nameof(parameter));
        }
        Contact? contact = ContactSerializer.DeserializeContact();
        if (contact != null)
        {
            vm.Name = contact.Name;
            vm.PhoneNumber = contact.PhoneNumber;
            vm.Email = contact.Email;
        }
    }
}
