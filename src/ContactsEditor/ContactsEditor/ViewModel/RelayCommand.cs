using System.Windows.Input;

namespace ContactsEditor.ViewModel;

/// <summary>
/// Хранит методы для проверки возможности и выполнения команды.
/// </summary>
public class RelayCommand : ICommand
{
    /// <summary>
    /// Выполняемый метод команды.
    /// </summary>
    private readonly Action<object?> executeAction;

    /// <summary>
    /// Метод проверки возможности выполнения.
    /// </summary>
    private readonly Predicate<object?>? canExecutePredicate;

    /// <summary>
    /// Создает экземпляр команды перенаправления с указанными методами.
    /// </summary>
    public RelayCommand(Action<object?> executeAction, Predicate<object?>? canExecutePredicate = null)
    {
        this.executeAction = executeAction;
        this.canExecutePredicate = canExecutePredicate;
    }

    public event EventHandler? CanExecuteChanged
    {
        add
        {
            CommandManager.RequerySuggested += value;
        }
        remove
        { 
            CommandManager.RequerySuggested -= value;
        }
    }
    
    /// <summary>
    /// Проверяет, можно ли выполнить команду.
    /// </summary>
    public bool CanExecute(object? parameter)
    {
        return canExecutePredicate == null || canExecutePredicate(parameter);
    }

    /// <summary>
    /// Выполняет команду.
    /// </summary>
    public void Execute(object? parameter)
    {
        executeAction(parameter);
    }
}
