using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs;

public partial class OrdersTab : UserControl
{
    public List<Customer> Customers { get; set; } = [];

    public List<Order> Orders =>
        Customers
        .SelectMany(c => c.Orders)
        .ToList();

    // TODO: Реализовать отображение клиентов к заказам.
    //public Dictionary<Customer, List<Order>> Orders =>
    //    Customers
    //    .Select(c => new KeyValuePair<Customer, List<Order>>(c, c.Orders))
    //    .ToDictionary();

    private Order? _selectedOrder;

    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set
        {
            if (value != _selectedOrder)
            {
                _selectedOrder = value;
                ShowOrderInfo(_selectedOrder);
            }
        }
    }

    public OrdersTab()
    {
        InitializeComponent();

        OrderItemsListBox.DisplayMember = "Name";
    }

    public void UpdateOrders()
    {
        OrdersDataGridView.DataSource = null;
        OrdersDataGridView.DataSource = Orders;
    }

    private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
    {
        if (OrdersDataGridView.SelectedRows.Count == 0)
        {
            SelectedOrder = null;
        }
        else
        {
            int selectedOrderId = (int)OrdersDataGridView.SelectedRows[0].Cells["Id"].Value;
            SelectedOrder = Orders.First(order => order.Id == selectedOrderId);
        }
    }

    private void ShowOrderInfo(Order? order)
    {
        if (order is not null)
        {
            IdTextBox.Text = order.Id.ToString();
            CreatedTextBox.Text = order.Created.ToString();
            StatusComboBox.SelectedItem = order.Status;
            AddressControl.Address = order.DeliveryAddress;
            OrderItemsListBox.DataSource = order.Items;
            OrderItemsListBox.DisplayMember = "Name";
            AmountValueLabel.Text = order.Amount.ToString();
        }
        else
        {
            IdTextBox.Text = null;
            CreatedTextBox.Text = null;
            StatusComboBox.SelectedItem = null;
            AddressControl.Address = null;
            OrderItemsListBox.DataSource = null;
            AmountValueLabel.Text = null;
        }
    }

    private void OrdersDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if(OrdersDataGridView.Columns[e.ColumnIndex].Name == "AddressColumn" && e.Value != null)
        {
            Address address = (Address)e.Value;
            e.Value = $"{address.Country}, {address.City}";
            e.FormattingApplied = true;
        }
    }
}
