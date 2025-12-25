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
                UpdateCart();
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

    public void RefreshTabData()
    {
        ItemsListBox.DataSource = null;
        ItemsListBox.DataSource = Items;
        ItemsListBox.DisplayMember = "Name";

        CustomerComboBox.DataSource = null;
        CustomerComboBox.DataSource = Customers;
        CustomerComboBox.DisplayMember = "FullName";

        CartListBox.DataSource = null;
        CartListBox.DataSource = _selectedCustomer?.Cart.Items;
        CartListBox.DisplayMember = "Name";
    }

    private void UpdateCart()
    {
        if (SelectedCustomer is null)
        {
            ClearCart();
            return;
        }

        CartListBox.DataSource = null;
        CartListBox.DataSource = SelectedCustomer.Cart.Items;
        CartListBox.DisplayMember = "Name";

        DiscountsListBox.DataSource = null;
        DiscountsListBox.DataSource = SelectedCustomer.Discounts;
        DiscountsListBox.DisplayMember = "Info";

        UpdateAmounts();
    }

    private void UpdateAmounts()
    {
        if (SelectedCustomer is null)
        {
            ClearCart();
            return;
        }

        double amount = SelectedCustomer.Cart.Amount;
        double discount = GetTotalDiscount(
            SelectedCustomer.Cart.Items,
            GetSelectedDiscounts());

        AmountValueLabel.Text = amount.ToString("F2");
        DiscountValueLabel.Text = discount.ToString("F2");
        TotalValueLabel.Text = (amount - discount).ToString("F2");
    }

    private void ClearCart()
    {
        CartListBox.DataSource = null;
        DiscountsListBox.DataSource = null;

        AmountValueLabel.Text = "0,00";
        DiscountValueLabel.Text = "0,00";
        TotalValueLabel.Text = "0,00";
    }

    #region EventHandlers

    private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        SelectedCustomer = (Customer?)CustomerComboBox.SelectedItem;
        UpdateCart();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        if (ItemsListBox.SelectedItem is null) return;
        SelectedCustomer?.Cart.Items.Add((Item)ItemsListBox.SelectedItem);
        UpdateCart();
    }

    private void RemoveItemButton_Click(object sender, EventArgs e)
    {
        if (SelectedCustomer is null) return;

        List<Item> items = SelectedCustomer.Cart.Items;

        int i = CartListBox.SelectedIndex;
        if (i < 0) return;

        items.RemoveAt(i);
        UpdateCart();

        if (i == items.Count)
        {
            i--;
        }
        CartListBox.SelectedIndex = i;
    }

    private void CreateOrderButton_Click(object sender, EventArgs e)
    {
        if (SelectedCustomer is not Customer customer ||
            customer.Cart.Items.Count == 0) return;

        Order newOrder = CreateInitializedOrder(customer);
        SelectedCustomer.Orders.Add(newOrder);

        customer.Cart.Items.Clear();
        UpdateDiscounts(newOrder.Items, customer.Discounts);
        UpdateCart();
    }

    private void ClearCartButton_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Очистить корзину?", "", MessageBoxButtons.YesNo)
            == DialogResult.Yes)
        {
            SelectedCustomer?.Cart.Items.Clear();
            UpdateCart();
        }
    }

    private void DiscountsListBox_ItemCheck(object sender, ItemCheckEventArgs e)
    {
        BeginInvoke(UpdateAmounts);
    }

    #endregion

    private Order CreateInitializedOrder(Customer customer)
    {
        Order newOrder = customer.IsPriority ? new PriorityOrder() : new Order();

        newOrder.Items = [.. customer.Cart.Items];
        newOrder.DeliveryAddress = customer.Address;
        newOrder.DiscountAmount = ApplyDiscounts(newOrder.Items, GetSelectedDiscounts());

        return newOrder;
    }

    private IEnumerable<IDiscount> GetSelectedDiscounts()
        => DiscountsListBox.CheckedItems.OfType<IDiscount>();

    private static double GetTotalDiscount(List<Item> items, IEnumerable<IDiscount> discounts)
    {
        return discounts.Sum(d => d.Calculate(items));
    }

    private static double ApplyDiscounts(List<Item> items, IEnumerable<IDiscount> discounts)
    {
        return discounts.Sum(d => d.Apply(items));
    }

    private static void UpdateDiscounts(List<Item> items, IEnumerable<IDiscount> discounts)
    {
        foreach (var discount in discounts)
        {
            discount.Update(items);
        }
    }
}
