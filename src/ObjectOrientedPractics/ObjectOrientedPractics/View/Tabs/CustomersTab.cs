using ObjectOrientedPractices.Model;
using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.View.Tabs;

public partial class CustomersTab : UserControl
{
    private List<Customer> _customers = [];

    private Customer? _selectedCustomer;

    public List<Customer> Customers
    {
        get => _customers;
        set
        {
            if (value != _customers)
            {
                _customers = value;
            }
            UpdateCustomersList();
        }
    }

    private Customer? SelectedCustomer
    {
        get => _selectedCustomer;
        set
        {
            if (_selectedCustomer != value)
            {
                _selectedCustomer = value;
                ShowCustomerInfo(value);
            }
        }
    }

    public CustomersTab()
    {
        InitializeComponent();

        CustomersListBox.DisplayMember = "FullName";
    }

    private void UpdateCustomersList()
    {
        CustomersListBox.Items.Clear();
        CustomersListBox.Items.AddRange(_customers.ToArray());
    }

    private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedIndex < 0)
        {
            SelectedCustomer = null;
        }
        else
        {
            SelectedCustomer = _customers[CustomersListBox.SelectedIndex];
        }
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        _customers.Add(ValueFactory.GetRandomCustomer());
        UpdateCustomersList();
        CustomersListBox.SelectedIndex = _customers.Count - 1;
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        int i = CustomersListBox.SelectedIndex;
        if (i < 0) return;

        _customers.RemoveAt(i);
        UpdateCustomersList();

        if (i == _customers.Count)
        {
            i--;
        }
        CustomersListBox.SelectedIndex = i;
    }

    private void ClearButton_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Очистить список?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _customers.Clear();
            UpdateCustomersList();
        }
    }

    /// <summary>
    /// Выводит информацию о маршруте на экран.
    /// </summary>
    private void ShowCustomerInfo(Customer? customer)
    {
        if (customer is not null)
        {
            IdTextBox.Text = customer.Id.ToString();
            FullNameTextBox.Text = customer.FullName;
            AddressControl.Address = customer.Address;
            IsPriorityCheckBox.Checked = customer.IsPriority;
        }
        else
        {
            IdTextBox.Text = "";
            FullNameTextBox.Text = "";
            AddressControl.Address = null;
            IsPriorityCheckBox.Checked = false;
        }
    }

    #region Editing

    private void FullNameTextBox_TextChanged(object sender, EventArgs e)
    {
        if (SelectedCustomer is null) return;

        try
        {
            SelectedCustomer.FullName = FullNameTextBox.Text;
            ValidationErrorProvider.SetError(FullNameTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(FullNameTextBox,
                "Введите корректное полное имя покупателя длиной до 200 символов");
        }
    }

    private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        if (SelectedCustomer is not Customer customer) return;

        customer.IsPriority = IsPriorityCheckBox.Checked;
    }

    #endregion
}
