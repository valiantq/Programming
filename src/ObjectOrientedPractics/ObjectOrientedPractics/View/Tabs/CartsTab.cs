using ObjectOrientedPractices.Model;

namespace ObjectOrientedPractices.View.Tabs;

public partial class CartsTab : UserControl
{
    public List<Item> Items = [];

    public List<Customer> Customers = [];

    private Customer? _selectedCustomer;

    private Customer? SelectedCustomer
    {
        get => _selectedCustomer;
        set
        {
            if (_selectedCustomer != value)
            {
                _selectedCustomer = value;

                CartListBox.DataSource = _selectedCustomer?.Cart.Items;
            }
        }
    }

    public CartsTab()
    {
        InitializeComponent();

        ItemsListBox.DataSource = Items;
        CustomerComboBox.DataSource = Customers;

        ItemsListBox.DisplayMember = "Name";
        CustomerComboBox.DisplayMember = "Name";
        CartListBox.DisplayMember = "Name";
    }

    public void RefreshData()
    {
        ItemsListBox.DataSource = null;
        ItemsListBox.DataSource = Items;

        CustomerComboBox.DataSource = null;
        CustomerComboBox.DataSource = Customers;

        CartListBox.DataSource = null;
        CartListBox.DataSource = _selectedCustomer?.Cart.Items;

        ItemsListBox.DisplayMember = "Name";
        CustomerComboBox.DisplayMember = "FullName";
        CartListBox.DisplayMember = "Name";
    }

    #region EventHandlers

    private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        SelectedCustomer = (Customer?)CustomerComboBox.SelectedItem;
        RefreshCart();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        if (ItemsListBox.SelectedItem is null) return;
        SelectedCustomer?.Cart.Items.Add((Item)ItemsListBox.SelectedItem);
        RefreshCart();
    }

    private void RemoveItemButton_Click(object sender, EventArgs e)
    {
        if (CartListBox.SelectedItem is null) return;
        SelectedCustomer?.Cart.Items.Remove((Item)CartListBox.SelectedItem);
        RefreshCart();
    }

    private void CreateOrderButton_Click(object sender, EventArgs e)
    {
        if (SelectedCustomer is not Customer customer ||
            customer.Cart.Items.Count == 0) return;
        
        Order newOrder = customer.IsPriority ? 
            new PriorityOrder() : new Order();

        newOrder.Items = customer.Cart.Items;
        newOrder.DeliveryAddress = customer.Address;
        // Инициализация DeliveryDate и DeliveryTime для PriorityOrder

        SelectedCustomer.Orders.Add(newOrder);

        SelectedCustomer.Cart.Items.Clear();
        RefreshCart();
    }

    private void ClearCartButton_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Очистить корзину?", "", MessageBoxButtons.YesNo)
            == DialogResult.Yes)
        {
            SelectedCustomer?.Cart.Items.Clear();
            RefreshCart();
        }
    }

    #endregion

    private void RefreshCart()
    {
        CartListBox.DataSource = null;
        CartListBox.DataSource = _selectedCustomer?.Cart.Items;
        CartListBox.DisplayMember = "Name";

        AmountSumLabel.Text = SelectedCustomer?.Cart.Amount.ToString("F2")
            ?? "0,00";
    }
}
