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
            MainPanel.Margin = new Padding(3, 4, 3, 4);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 1;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainPanel.Size = new Size(900, 550);
            MainPanel.TabIndex = 0;
            // 
            // ItemsListPanel
            // 
            ItemsListPanel.ColumnCount = 3;
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsListPanel.Controls.Add(ItemsListBox, 0, 1);
            ItemsListPanel.Controls.Add(AddButton, 0, 2);
            ItemsListPanel.Controls.Add(RemoveButton, 1, 2);
            ItemsListPanel.Controls.Add(ItemsLabel, 0, 0);
            ItemsListPanel.Controls.Add(ClearButton, 2, 2);
            ItemsListPanel.Dock = DockStyle.Fill;
            ItemsListPanel.Location = new Point(3, 4);
            ItemsListPanel.Margin = new Padding(3, 4, 3, 4);
            ItemsListPanel.Name = "ItemsListPanel";
            ItemsListPanel.RowCount = 3;
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            ItemsListPanel.Size = new Size(354, 542);
            ItemsListPanel.TabIndex = 0;
            // 
            // ItemsListBox
            // 
            ItemsListPanel.SetColumnSpan(ItemsListBox, 3);
            ItemsListBox.Dock = DockStyle.Fill;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.Location = new Point(3, 31);
            ItemsListBox.Margin = new Padding(3, 4, 3, 4);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(348, 440);
            ItemsListBox.TabIndex = 0;
            ItemsListBox.SelectedIndexChanged += ItemsListBox_SelectedIndexChanged;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 479);
            AddButton.Margin = new Padding(3, 4, 3, 4);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(112, 59);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(121, 479);
            RemoveButton.Margin = new Padding(3, 4, 3, 4);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(112, 59);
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
            ItemsLabel.Location = new Point(3, 7);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(112, 20);
            ItemsLabel.TabIndex = 3;
            ItemsLabel.Text = "Items";
            // 
            // ClearButton
            // 
            ClearButton.Dock = DockStyle.Fill;
            ClearButton.Location = new Point(239, 479);
            ClearButton.Margin = new Padding(3, 4, 3, 4);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(112, 59);
            ClearButton.TabIndex = 4;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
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
            ItemsEditPanel.Location = new Point(363, 4);
            ItemsEditPanel.Margin = new Padding(3, 4, 3, 4);
            ItemsEditPanel.Name = "ItemsEditPanel";
            ItemsEditPanel.RowCount = 5;
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 227F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 107F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 147F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsEditPanel.Size = new Size(534, 542);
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
            IdAndCostPanel.Location = new Point(3, 4);
            IdAndCostPanel.Margin = new Padding(3, 4, 3, 4);
            IdAndCostPanel.Name = "IdAndCostPanel";
            IdAndCostPanel.Size = new Size(528, 219);
            IdAndCostPanel.TabIndex = 0;
            // 
            // CategoryLabel
            // 
            CategoryLabel.AutoSize = true;
            CategoryLabel.Location = new Point(17, 140);
            CategoryLabel.Name = "CategoryLabel";
            CategoryLabel.Size = new Size(72, 20);
            CategoryLabel.TabIndex = 7;
            CategoryLabel.Text = "Category:";
            // 
            // CategoryComboBox
            // 
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Location = new Point(90, 136);
            CategoryComboBox.Margin = new Padding(3, 4, 3, 4);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(154, 28);
            CategoryComboBox.TabIndex = 6;
            CategoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(3, 199);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(52, 20);
            NameLabel.TabIndex = 5;
            NameLabel.Text = "Name:";
            // 
            // CostLabel
            // 
            CostLabel.AutoSize = true;
            CostLabel.Location = new Point(17, 101);
            CostLabel.Name = "CostLabel";
            CostLabel.Size = new Size(41, 20);
            CostLabel.TabIndex = 4;
            CostLabel.Text = "Cost:";
            // 
            // CostTextBox
            // 
            CostTextBox.Location = new Point(90, 97);
            CostTextBox.Margin = new Padding(3, 4, 3, 4);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(114, 27);
            CostTextBox.TabIndex = 3;
            CostTextBox.TextChanged += CostTextBox_TextChanged;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(90, 59);
            IdTextBox.Margin = new Padding(3, 4, 3, 4);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(114, 27);
            IdTextBox.TabIndex = 2;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(17, 63);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(27, 20);
            IdLabel.TabIndex = 1;
            IdLabel.Text = "ID:";
            // 
            // SelectedItemLabel
            // 
            SelectedItemLabel.AutoSize = true;
            SelectedItemLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            SelectedItemLabel.Location = new Point(3, 27);
            SelectedItemLabel.Name = "SelectedItemLabel";
            SelectedItemLabel.Size = new Size(104, 20);
            SelectedItemLabel.TabIndex = 0;
            SelectedItemLabel.Text = "Selected Item";
            // 
            // NameTextBox
            // 
            NameTextBox.Dock = DockStyle.Fill;
            NameTextBox.Location = new Point(3, 231);
            NameTextBox.Margin = new Padding(3, 4, 3, 4);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(528, 99);
            NameTextBox.TabIndex = 2;
            NameTextBox.Text = "";
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Dock = DockStyle.Fill;
            DescriptionTextBox.Location = new Point(3, 365);
            DescriptionTextBox.Margin = new Padding(3, 4, 3, 4);
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(528, 139);
            DescriptionTextBox.TabIndex = 3;
            DescriptionTextBox.Text = "";
            DescriptionTextBox.TextChanged += DescriptionTextBox_TextChanged;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Dock = DockStyle.Bottom;
            DescriptionLabel.Location = new Point(3, 341);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(528, 20);
            DescriptionLabel.TabIndex = 1;
            DescriptionLabel.Text = "Description:";
            // 
            // ValidationErrorProvider
            // 
            ValidationErrorProvider.ContainerControl = this;
            // 
            // ItemsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ItemsTab";
            Size = new Size(900, 550);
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
    }
}
