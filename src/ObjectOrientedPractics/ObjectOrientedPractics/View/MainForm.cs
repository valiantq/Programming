using ObjectOrientedPractices.Model;
using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices;

public partial class MainForm : Form
{
    private Store _store;

    public MainForm()
    {
        InitializeComponent();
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

    private void MainForm_Load(object sender, EventArgs e)
    {
        Store? loadedStore = StoreSerializer.DeserializeStore();
        if (loadedStore is null)
        {
            MessageBox.Show("Failed to load store data. A new store will be created.", null, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        _store = loadedStore ?? new();

        itemsTab.Items = _store.Items;

        customersTab.Customers = _store.Customers;

        cartsTab.Items = _store.Items;
        cartsTab.Customers = _store.Customers;

        OrdersTab.Customers = _store.Customers;

        double res = Math.Round(10.5, MidpointRounding.ToPositiveInfinity);
        double res1 = Math.Round(11.5, MidpointRounding.ToPositiveInfinity);
        double res2 = Math.Round(10.6, MidpointRounding.ToPositiveInfinity);
        double res3 = Math.Round(10.3, MidpointRounding.ToPositiveInfinity);
        double res4 = Math.Round(10.5, MidpointRounding.ToPositiveInfinity);
    }

    private void SaveData(object sender, FormClosingEventArgs e)
    {
        StoreSerializer.SerializeStore(_store);
    }
}
