using ContactsEditor.ViewModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ContactsEditor.Converters;

/// <summary>
/// Преобразует режим работы с контактами в значения типа bool обозначающие,
/// можно ли редактировать поля контакта.
/// </summary>
public class ModeToIsReadOnlyConverter : IValueConverter
{
    /// <summary>
    /// Возвращает true, если происходит value равно Mode.Edit или Mode.Add.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (Mode)value == Mode.Display;
    }

    /// <summary>
    /// Не реализовано.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return DependencyProperty.UnsetValue;
    }
}
