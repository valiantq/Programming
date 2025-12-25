namespace ObjectOrientedPractices.View.Tabs
{
    partial class ItemsTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            MainPanel = new TableLayoutPanel();
            ItemsListPanel = new TableLayoutPanel();
            ItemsListBox = new ListBox();
            AddButton = new Button();
            RemoveButton = new Button();
            ItemsLabel = new Label();
            ClearButton = new Button();
            SearchTextBox = new TextBox();
            SearchLabel = new Label();
            SortingMethodLabel = new Label();
            SortingMethodComboBox = new ComboBox();
            ItemsEditPanel = new TableLayoutPanel();
            IdAndCostPanel = new Panel();
            CategoryLabel = new Label();
            CategoryComboBox = new ComboBox();
            NameLabel = new Label();
            CostLabel = new Label();
            CostTextBox = new TextBox();
            IdTextBox = new TextBox();
            IdLabel = new Label();
            SelectedItemLabel = new Label();
            NameTextBox = new RichTextBox();
            DescriptionTextBox = new RichTextBox();
            DescriptionLabel = new Label();
            ValidationErrorProvider = new ErrorProvider(components);
            MainPanel.SuspendLayout();
            ItemsListPanel.SuspendLayout();
            ItemsEditPanel.SuspendLayout();
            IdAndCostPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ValidationErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 2;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            MainPanel.Controls.Add(ItemsListPanel, 0, 0);
            MainPanel.Controls.Add(ItemsEditPanel, 1, 0);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 1;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainPanel.Size = new Size(868, 492);
            MainPanel.TabIndex = 0;
            // 
            // ItemsListPanel
            // 
            ItemsListPanel.ColumnCount = 3;
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsListPanel.Controls.Add(ItemsListBox, 0, 2);
            ItemsListPanel.Controls.Add(AddButton, 0, 4);
            ItemsListPanel.Controls.Add(RemoveButton, 1, 4);
            ItemsListPanel.Controls.Add(ItemsLabel, 0, 0);
            ItemsListPanel.Controls.Add(ClearButton, 2, 4);
            ItemsListPanel.Controls.Add(SearchTextBox, 1, 1);
            ItemsListPanel.Controls.Add(SearchLabel, 0, 1);
            ItemsListPanel.Controls.Add(SortingMethodLabel, 0, 3);
            ItemsListPanel.Controls.Add(SortingMethodComboBox, 1, 3);
            ItemsListPanel.Dock = DockStyle.Fill;
            ItemsListPanel.Location = new Point(3, 3);
            ItemsListPanel.Name = "ItemsListPanel";
            ItemsListPanel.RowCount = 5;
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            ItemsListPanel.Size = new Size(341, 486);
            ItemsListPanel.TabIndex = 0;
            // 
            // ItemsListBox
            // 
            ItemsListPanel.SetColumnSpan(ItemsListBox, 3);
            ItemsListBox.Dock = DockStyle.Fill;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.ItemHeight = 15;
            ItemsListBox.Location = new Point(3, 53);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(335, 350);
            ItemsListBox.TabIndex = 0;
            ItemsListBox.SelectedIndexChanged += ItemsListBox_SelectedIndexChanged;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 439);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(107, 44);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(116, 439);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(107, 44);
            RemoveButton.TabIndex = 2;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Dock = DockStyle.Bottom;
            ItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ItemsLabel.Location = new Point(3, 5);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(107, 15);
            ItemsLabel.TabIndex = 3;
            ItemsLabel.Text = "Items";
            // 
            // ClearButton
            // 
            ClearButton.Dock = DockStyle.Fill;
            ClearButton.Location = new Point(229, 439);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(109, 44);
            ClearButton.TabIndex = 4;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // SearchTextBox
            // 
            SearchTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ItemsListPanel.SetColumnSpan(SearchTextBox, 2);
            SearchTextBox.Location = new Point(116, 23);
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.Size = new Size(222, 23);
            SearchTextBox.TabIndex = 5;
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
            // 
            // SearchLabel
            // 
            SearchLabel.Anchor = AnchorStyles.Right;
            SearchLabel.AutoSize = true;
            SearchLabel.Location = new Point(77, 27);
            SearchLabel.Name = "SearchLabel";
            SearchLabel.Size = new Size(33, 15);
            SearchLabel.TabIndex = 6;
            SearchLabel.Text = "Find:";
            // 
            // SortingMethodLabel
            // 
            SortingMethodLabel.Anchor = AnchorStyles.Right;
            SortingMethodLabel.AutoSize = true;
            SortingMethodLabel.Location = new Point(63, 413);
            SortingMethodLabel.Name = "SortingMethodLabel";
            SortingMethodLabel.Size = new Size(47, 15);
            SortingMethodLabel.TabIndex = 8;
            SortingMethodLabel.Text = "Sort by:";
            // 
            // SortingMethodComboBox
            // 
            SortingMethodComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ItemsListPanel.SetColumnSpan(SortingMethodComboBox, 2);
            SortingMethodComboBox.FormattingEnabled = true;
            SortingMethodComboBox.Location = new Point(116, 409);
            SortingMethodComboBox.Name = "SortingMethodComboBox";
            SortingMethodComboBox.Size = new Size(222, 23);
            SortingMethodComboBox.TabIndex = 9;
            SortingMethodComboBox.SelectedIndexChanged += SortingMethodComboBox_SelectedIndexChanged;
            // 
            // ItemsEditPanel
            // 
            ItemsEditPanel.ColumnCount = 1;
            ItemsEditPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ItemsEditPanel.Controls.Add(IdAndCostPanel, 0, 0);
            ItemsEditPanel.Controls.Add(NameTextBox, 0, 1);
            ItemsEditPanel.Controls.Add(DescriptionTextBox, 0, 3);
            ItemsEditPanel.Controls.Add(DescriptionLabel, 0, 2);
            ItemsEditPanel.Dock = DockStyle.Fill;
            ItemsEditPanel.Location = new Point(350, 3);
            ItemsEditPanel.Name = "ItemsEditPanel";
            ItemsEditPanel.RowCount = 5;
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsEditPanel.Size = new Size(515, 486);
            ItemsEditPanel.TabIndex = 1;
            // 
            // IdAndCostPanel
            // 
            IdAndCostPanel.Controls.Add(CategoryLabel);
            IdAndCostPanel.Controls.Add(CategoryComboBox);
            IdAndCostPanel.Controls.Add(NameLabel);
            IdAndCostPanel.Controls.Add(CostLabel);
            IdAndCostPanel.Controls.Add(CostTextBox);
            IdAndCostPanel.Controls.Add(IdTextBox);
            IdAndCostPanel.Controls.Add(IdLabel);
            IdAndCostPanel.Controls.Add(SelectedItemLabel);
            IdAndCostPanel.Dock = DockStyle.Fill;
            IdAndCostPanel.Location = new Point(3, 3);
            IdAndCostPanel.Name = "IdAndCostPanel";
            IdAndCostPanel.Size = new Size(509, 164);
            IdAndCostPanel.TabIndex = 0;
            // 
            // CategoryLabel
            // 
            CategoryLabel.AutoSize = true;
            CategoryLabel.Location = new Point(15, 105);
            CategoryLabel.Name = "CategoryLabel";
            CategoryLabel.Size = new Size(58, 15);
            CategoryLabel.TabIndex = 7;
            CategoryLabel.Text = "Category:";
            // 
            // CategoryComboBox
            // 
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Location = new Point(79, 102);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(135, 23);
            CategoryComboBox.TabIndex = 6;
            CategoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(3, 149);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(42, 15);
            NameLabel.TabIndex = 5;
            NameLabel.Text = "Name:";
            // 
            // CostLabel
            // 
            CostLabel.AutoSize = true;
            CostLabel.Location = new Point(15, 76);
            CostLabel.Name = "CostLabel";
            CostLabel.Size = new Size(34, 15);
            CostLabel.TabIndex = 4;
            CostLabel.Text = "Cost:";
            // 
            // CostTextBox
            // 
            CostTextBox.Location = new Point(79, 73);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(100, 23);
            CostTextBox.TabIndex = 3;
            CostTextBox.TextChanged += CostTextBox_TextChanged;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(79, 44);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(100, 23);
            IdTextBox.TabIndex = 2;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(15, 47);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 1;
            IdLabel.Text = "ID:";
            // 
            // SelectedItemLabel
            // 
            SelectedItemLabel.AutoSize = true;
            SelectedItemLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            SelectedItemLabel.Location = new Point(3, 20);
            SelectedItemLabel.Name = "SelectedItemLabel";
            SelectedItemLabel.Size = new Size(86, 15);
            SelectedItemLabel.TabIndex = 0;
            SelectedItemLabel.Text = "Selected Item";
            // 
            // NameTextBox
            // 
            NameTextBox.Dock = DockStyle.Fill;
            NameTextBox.Location = new Point(3, 173);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(509, 74);
            NameTextBox.TabIndex = 2;
            NameTextBox.Text = "";
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Dock = DockStyle.Fill;
            DescriptionTextBox.Location = new Point(3, 273);
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(509, 104);
            DescriptionTextBox.TabIndex = 3;
            DescriptionTextBox.Text = "";
            DescriptionTextBox.TextChanged += DescriptionTextBox_TextChanged;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Dock = DockStyle.Bottom;
            DescriptionLabel.Location = new Point(3, 255);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(509, 15);
            DescriptionLabel.TabIndex = 1;
            DescriptionLabel.Text = "Description:";
            // 
            // ValidationErrorProvider
            // 
            ValidationErrorProvider.ContainerControl = this;
            // 
            // ItemsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Name = "ItemsTab";
            Size = new Size(868, 492);
            MainPanel.ResumeLayout(false);
            ItemsListPanel.ResumeLayout(false);
            ItemsListPanel.PerformLayout();
            ItemsEditPanel.ResumeLayout(false);
            ItemsEditPanel.PerformLayout();
            IdAndCostPanel.ResumeLayout(false);
            IdAndCostPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ValidationErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private TableLayoutPanel ItemsListPanel;
        private TableLayoutPanel ItemsEditPanel;
        private ListBox ItemsListBox;
        private Button AddButton;
        private Button RemoveButton;
        private Label ItemsLabel;
        private Panel IdAndCostPanel;
        private Label CostLabel;
        private TextBox CostTextBox;
        private TextBox IdTextBox;
        private Label IdLabel;
        private Label SelectedItemLabel;
        private Label NameLabel;
        private Label DescriptionLabel;
        private RichTextBox NameTextBox;
        private RichTextBox DescriptionTextBox;
        private Button ClearButton;
        private ErrorProvider ValidationErrorProvider;
        private Label CategoryLabel;
        private ComboBox CategoryComboBox;
        private TextBox SearchTextBox;
        private Label SearchLabel;
        private TextBox textBox1;
        private Label SortingMethodLabel;
        private ComboBox SortingMethodComboBox;
    }
}
