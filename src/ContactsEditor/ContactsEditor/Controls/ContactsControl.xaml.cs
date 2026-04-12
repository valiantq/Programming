using System.Windows;
using System.Windows.Controls;

namespace ContactsEditor.Controls;

/// <summary>
/// Логика взаимодействия для ContactControl.xaml
/// </summary>
public partial class ContactControl : UserControl
{
    /// <summary>
    /// Символы, которые могут содержаться в номере телефона, кроме цифр.
    /// </summary>
    private static readonly char[] _phoneNumberChars = ['+', '-', '(', ')', ' '];

    /// <summary>
    /// Булево свойство зависисмости, хранящее значение, которое означает, можно ли редактировать текст в TextBox`ах.
    /// </summary>
    private static readonly DependencyProperty IsReadOnlyProperty;

    /// <summary>
    /// Инициализирует статические члены класса.
    /// </summary>
    static ContactControl()
    {
        IsReadOnlyProperty = DependencyProperty.Register(
            "IsReadOnly",
            typeof(bool),
            typeof(ContactControl),
            new PropertyMetadata(false));
    }

    /// <summary>
    /// Создает экземпляр ContactControl.
    /// </summary>
    public ContactControl()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Возвращает и задает значение, отражающее можно ли редактировать текст в TextBox`ах.
    /// </summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set { SetValue(IsReadOnlyProperty, value); }
    }

    /// <summary>
    /// Обрабатывает ввод текста.
    /// </summary>
    private void TextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
    {
        if (!IsAllowedInPhoneNumber(e.Text))
        {
            e.Handled = true;
        }
    }
    
    /// <summary>
    /// Обрабатывает вставку текста из буфера обмена.
    /// </summary>
    private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetDataPresent(DataFormats.Text))
        {
            string pastedText = (string)e.DataObject.GetData(DataFormats.Text);
            if (!IsAllowedInPhoneNumber(pastedText))
            {
                e.CancelCommand();
            }
        }
        else
        {
            e.CancelCommand();
        }
    }

    /// <summary>
    /// Возвращае true, если text может являться подстрокой номера телефона, иначе false.
    /// </summary>
    private static bool IsAllowedInPhoneNumber(string text)
    {
        foreach (char c in text)
        {
            if (!char.IsDigit(c) && !_phoneNumberChars.Contains(c))
            {
                return false;
            }
        }
        return true;
    }
}
