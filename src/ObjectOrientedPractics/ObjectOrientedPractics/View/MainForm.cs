using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics;

public partial class MainForm : Form
{
    private readonly Store _store = new();

    public MainForm()
    {
        InitializeComponent();

        itemsTab.Items = _store.Items;

        customersTab.Customers = _store.Customers;

        cartsTab.Items = _store.Items;
        cartsTab.Customers = _store.Customers;

        OrdersTab.Customers = _store.Customers;
    }

    private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (MainTabControl.SelectedIndex)
        {
            case 2:
                cartsTab.RefreshData();
                break;
            case 3:
                OrdersTab.UpdateOrders();
                break;
        }
    }
}
