using ObjectOrientedPractices.Model;
using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.View.Tabs;

/// <summary>
/// Вкладка для просмотра и редактирования списка товаров.
/// </summary>
public partial class ItemsTab : UserControl
{
    private List<Item> _items = [];

    private Item? _selectedItem;

    /// <summary>
    /// Возвращает и задает выбранный в списке товар.
    /// При задании выводит информацию о товаре на экран.
    /// </summary>
    private Item? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (_selectedItem != value)
            {
                _selectedItem = value;
                ShowItemInfo(value);
            }
        }
    }

    public List<Item> Items
    {
        get => _items;
        set
        {
            if (value != _items)
            {
                _items = value;
            }
            UpdateItemsList();
        }
    }

    public ItemsTab()
    {
        InitializeComponent();

        ItemsListBox.DisplayMember = "Name";

        CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
    }

    /// <summary>
    /// Обновляет список маршрутов на форме.
    /// </summary>
    private void UpdateItemsList()
    {
        ItemsListBox.Items.Clear();
        ItemsListBox.Items.AddRange(_items.ToArray());
    }

    private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ItemsListBox.SelectedIndex < 0)
        {
            SelectedItem = null;
        }
        else
        {
            SelectedItem = _items[ItemsListBox.SelectedIndex];
        }
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        _items.Add(ValueFactory.GetRandomItem());
        UpdateItemsList();
        ItemsListBox.SelectedIndex = _items.Count - 1;
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        int i = ItemsListBox.SelectedIndex;
        if (i < 0) return;

        _items.RemoveAt(i);
        UpdateItemsList();

        if (i == _items.Count)
        {
            i--;
        }
        ItemsListBox.SelectedIndex = i;
    }

    private void ClearButton_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Очистить список?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _items.Clear();
            UpdateItemsList();
        }
    }

    /// <summary>
    /// Выводит информацию о маршруте на экран.
    /// </summary>
    private void ShowItemInfo(Item? item)
    {
        if (item is not null)
        {
            IdTextBox.Text = item.Id.ToString();
            NameTextBox.Text = item.Name;
            DescriptionTextBox.Text = item.Info;
            CostTextBox.Text = item.Cost.ToString();
            CategoryComboBox.SelectedItem = item.Category;
        }
        else
        {
            IdTextBox.Text = "";
            NameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            CostTextBox.Text = "";
            CategoryComboBox.SelectedItem = null;
        }
    }

    #region Editing

    private void CostTextBox_TextChanged(object sender, EventArgs e)
    {
        if (SelectedItem is null) return;
        try
        {
            SelectedItem.Cost = double.Parse(CostTextBox.Text);
            ValidationErrorProvider.SetError(CostTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(CostTextBox, "Введите число от 0 до 100000");
        }
    }

    private void NameTextBox_TextChanged(object sender, EventArgs e)
    {
        if (SelectedItem is null) return;
        try
        {
            SelectedItem.Name = NameTextBox.Text;
            ValidationErrorProvider.SetError(NameTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(NameTextBox, "Введите имя товара длиной до 200 символов");
        }
    }

    private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
    {
        if (SelectedItem is null) return;
        try
        {
            SelectedItem.Info = DescriptionTextBox.Text;
            ValidationErrorProvider.SetError(DescriptionTextBox, null);
        }
        catch
        {
            ValidationErrorProvider.SetError(DescriptionTextBox, "Введите описание товара длиной до 1000 символов");
        }
    }

    private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (SelectedItem is null) return;
        
        SelectedItem.Category = (Category)(CategoryComboBox.SelectedItem ??
            throw new NullReferenceException("Выбранный элемент в CategoryComboBox.SelectedItem был null"));
    }

    #endregion
}
