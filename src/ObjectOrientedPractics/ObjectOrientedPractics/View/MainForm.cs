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
    }

    private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MainTabControl.SelectedIndex == 2)
        {
            cartsTab.RefreshData();
        }
    }
}
