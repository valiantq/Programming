using ContactsEditor.ViewModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ContactsEditor.Converters;

/// <summary>
/// Преобразует режим работы с контактами в видимость контролов.
/// </summary>
public class ModeToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Возвращает Visibility.Visible, если value равно Mode.Display, иначе возвращает Visibility.Collapsed.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (Mode)value == Mode.Display ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// Не реализовано.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return DependencyProperty.UnsetValue;
    }
}
