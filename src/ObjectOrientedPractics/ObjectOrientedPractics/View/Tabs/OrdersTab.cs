using ObjectOrientedPractices.Model;

namespace ObjectOrientedPractices.View.Tabs;

public partial class OrdersTab : UserControl
{
    public List<Customer> Customers { get; set; } = [];

    private List<Tuple<Order, string>> OrdersWithCustomerNames =>
        Customers
        .SelectMany(c => c.Orders.Select(o => Tuple.Create(o, c.FullName)))
        .ToList();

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
        StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
        DeliveryTimeComboBox.DataSource = PriorityOrder.DeliveryTimeOptions;

        UpdateOrders();
    }

    public void UpdateOrders()
    {
        Bitmap starIcon = Properties.Resources.StarIcon;
        Bitmap emptyIcon = Properties.Resources.EmptyIcon;

        OrdersDataGridView.DataSource = null;
        OrdersDataGridView.DataSource = OrdersWithCustomerNames
            .OrderByDescending(x => x.Item1 is PriorityOrder)
            .ThenByDescending(x => x.Item1.Status)
            .Select(x => new
            {
                PriorityIcon = x.Item1 is PriorityOrder ? starIcon : emptyIcon,
                Id = x.Item1.Id,
                Created = x.Item1.Created,
                Amount = x.Item1.Amount,
                Address = x.Item1.DeliveryAddress,
                Status = x.Item1.Status,
                Customer = x.Item2,
                Total = x.Item1.Total
            })
            .ToList();

        if (OrdersDataGridView.Columns["PriorityIcon"] is DataGridViewImageColumn imageColumn)
        {
            imageColumn.HeaderText = "";
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }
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
            SelectedOrder = OrdersWithCustomerNames.First(order => order.Item1.Id == selectedOrderId).Item1;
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

        if (order is PriorityOrder priorityOrder)
        {
            PriorityOptionsPanel.Visible = true;
            DeliveryTimeComboBox.SelectedItem = priorityOrder.DeliveryTime;
        }
        else
        {
            PriorityOptionsPanel.Visible = false;
        }
    }

    private void OrdersDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (OrdersDataGridView.Columns[e.ColumnIndex].Name == "Address" && e.Value != null)
        {
            Address address = (Address)e.Value;
            e.Value = $"{address.Country}, {address.City}";
            e.FormattingApplied = true;
        }
    }

    private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (SelectedOrder is not null && StatusComboBox.SelectedItem is not null)
        {
            SelectedOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;
        }
    }

    private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (SelectedOrder is PriorityOrder priorityOrder &&
           DeliveryTimeComboBox.SelectedItem is string selectedTime)
        {
            priorityOrder.DeliveryTime = selectedTime;
        }
    }
}
