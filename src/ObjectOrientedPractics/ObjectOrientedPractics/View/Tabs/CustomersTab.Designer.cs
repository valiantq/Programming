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
            AddressTextBox = new RichTextBox();
            AddressLabel = new Label();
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
            MainPanel.Size = new Size(825, 486);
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
            ItemsListPanel.Location = new Point(3, 3);
            ItemsListPanel.Name = "ItemsListPanel";
            ItemsListPanel.RowCount = 3;
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            ItemsListPanel.Size = new Size(324, 480);
            ItemsListPanel.TabIndex = 0;
            // 
            // CustomersListBox
            // 
            ItemsListPanel.SetColumnSpan(CustomersListBox, 3);
            CustomersListBox.Dock = DockStyle.Fill;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.ItemHeight = 15;
            CustomersListBox.Location = new Point(3, 23);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(318, 404);
            CustomersListBox.TabIndex = 0;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 433);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(102, 44);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(111, 433);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(102, 44);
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
            CustomersLabel.Location = new Point(3, 5);
            CustomersLabel.Name = "CustomersLabel";
            CustomersLabel.Size = new Size(102, 15);
            CustomersLabel.TabIndex = 3;
            CustomersLabel.Text = "Customers";
            // 
            // ClearButton
            // 
            ClearButton.Dock = DockStyle.Fill;
            ClearButton.Location = new Point(219, 433);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(102, 44);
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
            ItemsEditPanel.Controls.Add(AddressTextBox, 0, 3);
            ItemsEditPanel.Controls.Add(AddressLabel, 0, 2);
            ItemsEditPanel.Dock = DockStyle.Fill;
            ItemsEditPanel.Location = new Point(333, 3);
            ItemsEditPanel.Name = "ItemsEditPanel";
            ItemsEditPanel.RowCount = 5;
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            ItemsEditPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsEditPanel.Size = new Size(489, 480);
            ItemsEditPanel.TabIndex = 1;
            // 
            // IdAndCostPanel
            // 
            IdAndCostPanel.Controls.Add(FullNameLabel);
            IdAndCostPanel.Controls.Add(IdTextBox);
            IdAndCostPanel.Controls.Add(IdLabel);
            IdAndCostPanel.Controls.Add(SelectedItemLabel);
            IdAndCostPanel.Dock = DockStyle.Fill;
            IdAndCostPanel.Location = new Point(3, 3);
            IdAndCostPanel.Name = "IdAndCostPanel";
            IdAndCostPanel.Size = new Size(483, 94);
            IdAndCostPanel.TabIndex = 0;
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Location = new Point(0, 79);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(64, 15);
            FullNameLabel.TabIndex = 5;
            FullNameLabel.Text = "Full Name:";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(51, 44);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(100, 23);
            IdTextBox.TabIndex = 2;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 47);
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
            SelectedItemLabel.Size = new Size(113, 15);
            SelectedItemLabel.TabIndex = 0;
            SelectedItemLabel.Text = "Selected Customer";
            // 
            // FullNameTextBox
            // 
            FullNameTextBox.Dock = DockStyle.Fill;
            FullNameTextBox.Location = new Point(3, 103);
            FullNameTextBox.Name = "FullNameTextBox";
            FullNameTextBox.Size = new Size(483, 74);
            FullNameTextBox.TabIndex = 2;
            FullNameTextBox.Text = "";
            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            // 
            // AddressTextBox
            // 
            AddressTextBox.Dock = DockStyle.Fill;
            AddressTextBox.Location = new Point(3, 203);
            AddressTextBox.Name = "AddressTextBox";
            AddressTextBox.Size = new Size(483, 104);
            AddressTextBox.TabIndex = 3;
            AddressTextBox.Text = "";
            AddressTextBox.TextChanged += AddressTextBox_TextChanged;
            // 
            // AddressLabel
            // 
            AddressLabel.AutoSize = true;
            AddressLabel.Dock = DockStyle.Bottom;
            AddressLabel.Location = new Point(3, 185);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(483, 15);
            AddressLabel.TabIndex = 1;
            AddressLabel.Text = "Address:";
            // 
            // ValidationErrorProvider
            // 
            ValidationErrorProvider.ContainerControl = this;
            // 
            // CustomersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Name = "CustomersTab";
            Size = new Size(825, 486);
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
        private RichTextBox AddressTextBox;
        private Label AddressLabel;
        private ErrorProvider ValidationErrorProvider;
    }
}
