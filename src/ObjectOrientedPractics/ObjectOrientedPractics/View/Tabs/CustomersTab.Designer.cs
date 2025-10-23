namespace ObjectOrientedPractics.View.Tabs
{
    partial class CustomersTab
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
            CustomersListBox = new ListBox();
            AddButton = new Button();
            RemoveButton = new Button();
            CustomersLabel = new Label();
            ClearButton = new Button();
            ItemsEditPanel = new TableLayoutPanel();
            IdAndCostPanel = new Panel();
            FullNameLabel = new Label();
            IdTextBox = new TextBox();
            IdLabel = new Label();
            SelectedItemLabel = new Label();
            FullNameTextBox = new RichTextBox();
            AddressControl = new AddressControl();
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
            MainPanel.Size = new Size(971, 576);
            MainPanel.TabIndex = 1;
            // 
            // ItemsListPanel
            // 
            ItemsListPanel.ColumnCount = 3;
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsListPanel.Controls.Add(CustomersListBox, 0, 1);
            ItemsListPanel.Controls.Add(AddButton, 0, 2);
            ItemsListPanel.Controls.Add(RemoveButton, 1, 2);
            ItemsListPanel.Controls.Add(CustomersLabel, 0, 0);
            ItemsListPanel.Controls.Add(ClearButton, 2, 2);
            ItemsListPanel.Dock = DockStyle.Fill;
            ItemsListPanel.Location = new Point(3, 4);
            ItemsListPanel.Margin = new Padding(3, 4, 3, 4);
            ItemsListPanel.Name = "ItemsListPanel";
            ItemsListPanel.RowCount = 3;
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            ItemsListPanel.Size = new Size(382, 568);
            ItemsListPanel.TabIndex = 0;
            // 
            // CustomersListBox
            // 
            ItemsListPanel.SetColumnSpan(CustomersListBox, 3);
            CustomersListBox.Dock = DockStyle.Fill;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.Location = new Point(3, 31);
            CustomersListBox.Margin = new Padding(3, 4, 3, 4);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(376, 466);
            CustomersListBox.TabIndex = 0;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 505);
            AddButton.Margin = new Padding(3, 4, 3, 4);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(121, 59);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(130, 505);
            RemoveButton.Margin = new Padding(3, 4, 3, 4);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(121, 59);
            RemoveButton.TabIndex = 2;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // CustomersLabel
            // 
            CustomersLabel.AutoSize = true;
            CustomersLabel.Dock = DockStyle.Bottom;
            CustomersLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            CustomersLabel.Location = new Point(3, 7);
            CustomersLabel.Name = "CustomersLabel";
            CustomersLabel.Size = new Size(121, 20);
            CustomersLabel.TabIndex = 3;
            CustomersLabel.Text = "Customers";
            // 
            // ClearButton
            // 
            ClearButton.Dock = DockStyle.Fill;
            ClearButton.Location = new Point(257, 505);
            ClearButton.Margin = new Padding(3, 4, 3, 4);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(122, 59);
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
            ItemsEditPanel.Controls.Add(FullNameTextBox, 0, 1);
            ItemsEditPanel.Controls.Add(AddressControl, 0, 2);
            ItemsEditPanel.Dock = DockStyle.Fill;
            ItemsEditPanel.Location = new Point(391, 4);
            ItemsEditPanel.Margin = new Padding(3, 4, 3, 4);
            ItemsEditPanel.Name = "ItemsEditPanel";
            ItemsEditPanel.RowCount = 4;
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 133F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 107F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsEditPanel.Size = new Size(577, 568);
            ItemsEditPanel.TabIndex = 1;
            // 
            // IdAndCostPanel
            // 
            IdAndCostPanel.Controls.Add(FullNameLabel);
            IdAndCostPanel.Controls.Add(IdTextBox);
            IdAndCostPanel.Controls.Add(IdLabel);
            IdAndCostPanel.Controls.Add(SelectedItemLabel);
            IdAndCostPanel.Dock = DockStyle.Fill;
            IdAndCostPanel.Location = new Point(3, 4);
            IdAndCostPanel.Margin = new Padding(3, 4, 3, 4);
            IdAndCostPanel.Name = "IdAndCostPanel";
            IdAndCostPanel.Size = new Size(571, 125);
            IdAndCostPanel.TabIndex = 0;
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Location = new Point(0, 105);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(79, 20);
            FullNameLabel.TabIndex = 5;
            FullNameLabel.Text = "Full Name:";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(58, 59);
            IdTextBox.Margin = new Padding(3, 4, 3, 4);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(114, 27);
            IdTextBox.TabIndex = 2;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 63);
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
            SelectedItemLabel.Size = new Size(139, 20);
            SelectedItemLabel.TabIndex = 0;
            SelectedItemLabel.Text = "Selected Customer";
            // 
            // FullNameTextBox
            // 
            FullNameTextBox.Dock = DockStyle.Fill;
            FullNameTextBox.Location = new Point(3, 137);
            FullNameTextBox.Margin = new Padding(3, 4, 3, 4);
            FullNameTextBox.Name = "FullNameTextBox";
            FullNameTextBox.Size = new Size(571, 99);
            FullNameTextBox.TabIndex = 2;
            FullNameTextBox.Text = "";
            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            // 
            // AddressControl
            // 
            AddressControl.Address = null;
            AddressControl.Location = new Point(3, 245);
            AddressControl.Margin = new Padding(3, 5, 3, 5);
            AddressControl.MinimumSize = new Size(571, 240);
            AddressControl.Name = "AddressControl";
            AddressControl.Size = new Size(571, 240);
            AddressControl.TabIndex = 3;
            // 
            // ValidationErrorProvider
            // 
            ValidationErrorProvider.ContainerControl = this;
            // 
            // CustomersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CustomersTab";
            Size = new Size(971, 576);
            MainPanel.ResumeLayout(false);
            ItemsListPanel.ResumeLayout(false);
            ItemsListPanel.PerformLayout();
            ItemsEditPanel.ResumeLayout(false);
            IdAndCostPanel.ResumeLayout(false);
            IdAndCostPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ValidationErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private TableLayoutPanel ItemsListPanel;
        private ListBox CustomersListBox;
        private Button AddButton;
        private Button RemoveButton;
        private Label CustomersLabel;
        private Button ClearButton;
        private TableLayoutPanel ItemsEditPanel;
        private Panel IdAndCostPanel;
        private Label FullNameLabel;
        private TextBox IdTextBox;
        private Label IdLabel;
        private Label SelectedItemLabel;
        private RichTextBox FullNameTextBox;
        private ErrorProvider ValidationErrorProvider;
        private AddressControl AddressControl;
    }
}
