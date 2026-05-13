namespace ContactsEditor.ViewModel;

/// <summary>
/// Перечисляет режимы работы с контактами.
/// </summary>
public enum Mode
{
    /// <summary>
    /// Режим отображения.
    /// </summary>
    Display,
    /// <summary>
    /// Режим редактирования выбранного контакта.
    /// </summary>
    Edit,
    /// <summary>
    /// Режим добавления нового контакта.
    /// </summary>
    Add
}
