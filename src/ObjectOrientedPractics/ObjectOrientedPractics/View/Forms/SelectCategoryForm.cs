using ObjectOrientedPractices.Model;

namespace ObjectOrientedPractices.View.Forms;

public partial class SelectCategoryForm : Form
{
    public Category? ShowSelectCategoryDialog()
    {
        DialogResult result = ShowDialog();
        if (result == DialogResult.OK)
        {
            return (Category)CategoryComboBox.SelectedItem!;
        }
        return null;
    }

    public SelectCategoryForm()
    {
        InitializeComponent();

        CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
    }
}
