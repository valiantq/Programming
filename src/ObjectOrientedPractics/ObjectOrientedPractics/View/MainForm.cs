using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics;

public partial class MainForm : Form
{
    private Store _store = new();

    public MainForm()
    {
        InitializeComponent();

        itemsTab.Items = _store.Items;
        customersTab.Customers = _store.Customers;
    }
}
