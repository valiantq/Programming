using ObjectOrientedPractices.Model;
using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.View.Tabs;

public partial class PriorityOrderTab : UserControl
{
    private PriorityOrder? _currentOrder = new()
    {
        DeliveryAddress = ValueFactory.GetRandomAddress(),
    };

    public PriorityOrder? CurrentOrder
    {
        get => _currentOrder;
        set
        {
            if (value != _currentOrder)
            {
                _currentOrder = value;
                ShowOrderInfo(_currentOrder);
            }
        }
    }

    public PriorityOrderTab()
    {
        InitializeComponent();

        OrderItemsListBox.DisplayMember = "Name";
        StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
        DeliveryTimeComboBox.DataSource = PriorityOrder.DeliveryTimeOptions;
    }

    private void ShowOrderInfo(PriorityOrder? order)
    {
        if (order is not null)
        {
            IdTextBox.Text = order.Id.ToString();
            CreatedTextBox.Text = order.Created.ToString();
            StatusComboBox.SelectedItem = order.Status;
            DeliveryTimeComboBox.SelectedItem = order.DeliveryTime;
            AddressControl.Address = order.DeliveryAddress;
            AmountValueLabel.Text = order.Amount.ToString();
        }
        else
        {
            IdTextBox.Text = null;
            CreatedTextBox.Text = null;
            StatusComboBox.SelectedItem = null;
            DeliveryTimeComboBox.SelectedItem = null;
            AddressControl.Address = null;
            AmountValueLabel.Text = null;
        }
        UpdateItemsList();
    }

    private void UpdateItemsList()
    {
        OrderItemsListBox.DataSource = null;
        if (CurrentOrder is not null)
        {
            OrderItemsListBox.DataSource = CurrentOrder.Items;
            OrderItemsListBox.DisplayMember = "Name";
        }
    }

    private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (CurrentOrder is not null && StatusComboBox.SelectedItem is not null)
        {
            CurrentOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;
        }
    }

    private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (CurrentOrder is not null && DeliveryTimeComboBox.SelectedItem is string selectedTime)
        {
            CurrentOrder.DeliveryTime = selectedTime;
        }
    }

    private void AddItemButton_Click(object sender, EventArgs e)
    {
        CurrentOrder?.Items.Add(ValueFactory.GetRandomItem());
        UpdateItemsList();
    }

    private void RemoveItemButton_Click(object sender, EventArgs e)
    {
        if (CurrentOrder is not PriorityOrder order) return;

        int i = OrderItemsListBox.SelectedIndex;
        if (i < 0) return;

        order.Items.RemoveAt(i);
        UpdateItemsList();

        if (i == order.Items.Count)
        {
            i--;
        }
        OrderItemsListBox.SelectedIndex = i;
    }

    private void ClearOrderButton_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Очистить заказ?", "", MessageBoxButtons.YesNo)
            == DialogResult.Yes)
        {
            CurrentOrder = new()
            {
                DeliveryAddress = ValueFactory.GetRandomAddress(),
            };
            UpdateItemsList();
        }
    }
}
