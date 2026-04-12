using System.Windows;
using System.Windows.Controls;

namespace ContactsEditor.Controls;

/// <summary>
/// Логика взаимодействия для ContactControl.xaml
/// </summary>
public partial class ContactControl : UserControl
{
    private static readonly DependencyProperty IsReadOnlyProperty;

    static ContactControl()
    {
        IsReadOnlyProperty = DependencyProperty.Register(
            "IsReadOnly",
            typeof(bool),
            typeof(ContactControl),
            new PropertyMetadata(false));
    }

    public ContactControl()
    {
        InitializeComponent();
    }

    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set { SetValue(IsReadOnlyProperty, value); }
    }
}
