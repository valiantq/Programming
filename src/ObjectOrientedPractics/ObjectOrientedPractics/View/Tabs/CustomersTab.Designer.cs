namespace ObjectOrientedPractices.View.Tabs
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
            CustomersListPanel = new TableLayoutPanel();
            CustomersListBox = new ListBox();
            AddButton = new Button();
            RemoveButton = new Button();
            CustomersLabel = new Label();
            ClearButton = new Button();
            CustomersEditPanel = new TableLayoutPanel();
            IdAndCostPanel = new Panel();
            IsPriorityCheckBox = new CheckBox();
            FullNameLabel = new Label();
            IdTextBox = new TextBox();
            IdLabel = new Label();
            SelectedItemLabel = new Label();
            FullNameTextBox = new RichTextBox();
            AddressControl = new AddressControl();
            DiscountsPanel = new Panel();
            RemoveDiscountButton = new Button();
            AddDiscountButton = new Button();
            DiscountsListBox = new ListBox();
            DiscountsLabel = new Label();
            ValidationErrorProvider = new ErrorProvider(components);
            MainPanel.SuspendLayout();
            CustomersListPanel.SuspendLayout();
            CustomersEditPanel.SuspendLayout();
            IdAndCostPanel.SuspendLayout();
            DiscountsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ValidationErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 2;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            MainPanel.Controls.Add(CustomersListPanel, 0, 0);
            MainPanel.Controls.Add(CustomersEditPanel, 1, 0);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 1;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainPanel.Size = new Size(788, 608);
            MainPanel.TabIndex = 1;
            // 
            // CustomersListPanel
            // 
            CustomersListPanel.ColumnCount = 3;
            CustomersListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            CustomersListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            CustomersListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            CustomersListPanel.Controls.Add(CustomersListBox, 0, 1);
            CustomersListPanel.Controls.Add(AddButton, 0, 2);
            CustomersListPanel.Controls.Add(RemoveButton, 1, 2);
            CustomersListPanel.Controls.Add(CustomersLabel, 0, 0);
            CustomersListPanel.Controls.Add(ClearButton, 2, 2);
            CustomersListPanel.Dock = DockStyle.Fill;
            CustomersListPanel.Location = new Point(3, 3);
            CustomersListPanel.Name = "CustomersListPanel";
            CustomersListPanel.RowCount = 3;
            CustomersListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            CustomersListPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            CustomersListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            CustomersListPanel.Size = new Size(309, 602);
            CustomersListPanel.TabIndex = 0;
            // 
            // CustomersListBox
            // 
            CustomersListPanel.SetColumnSpan(CustomersListBox, 3);
            CustomersListBox.Dock = DockStyle.Fill;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.ItemHeight = 15;
            CustomersListBox.Location = new Point(3, 23);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(303, 526);
            CustomersListBox.TabIndex = 0;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 555);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(96, 44);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(105, 555);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(97, 44);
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
            CustomersLabel.Size = new Size(96, 15);
            CustomersLabel.TabIndex = 3;
            CustomersLabel.Text = "Customers";
            // 
            // ClearButton
            // 
            ClearButton.Dock = DockStyle.Fill;
            ClearButton.Location = new Point(208, 555);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(98, 44);
            ClearButton.TabIndex = 4;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // CustomersEditPanel
            // 
            CustomersEditPanel.ColumnCount = 1;
            CustomersEditPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            CustomersEditPanel.Controls.Add(IdAndCostPanel, 0, 0);
            CustomersEditPanel.Controls.Add(FullNameTextBox, 0, 1);
            CustomersEditPanel.Controls.Add(AddressControl, 0, 2);
            CustomersEditPanel.Controls.Add(DiscountsPanel, 0, 3);
            CustomersEditPanel.Dock = DockStyle.Fill;
            CustomersEditPanel.Location = new Point(318, 3);
            CustomersEditPanel.Name = "CustomersEditPanel";
            CustomersEditPanel.RowCount = 4;
            CustomersEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            CustomersEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            CustomersEditPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            CustomersEditPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            CustomersEditPanel.Size = new Size(467, 602);
            CustomersEditPanel.TabIndex = 1;
            // 
            // IdAndCostPanel
            // 
            IdAndCostPanel.Controls.Add(IsPriorityCheckBox);
            IdAndCostPanel.Controls.Add(FullNameLabel);
            IdAndCostPanel.Controls.Add(IdTextBox);
            IdAndCostPanel.Controls.Add(IdLabel);
            IdAndCostPanel.Controls.Add(SelectedItemLabel);
            IdAndCostPanel.Dock = DockStyle.Fill;
            IdAndCostPanel.Location = new Point(3, 3);
            IdAndCostPanel.Name = "IdAndCostPanel";
            IdAndCostPanel.Size = new Size(461, 94);
            IdAndCostPanel.TabIndex = 0;
            // 
            // IsPriorityCheckBox
            // 
            IsPriorityCheckBox.AutoSize = true;
            IsPriorityCheckBox.Location = new Point(172, 46);
            IsPriorityCheckBox.Name = "IsPriorityCheckBox";
            IsPriorityCheckBox.Size = new Size(64, 19);
            IsPriorityCheckBox.TabIndex = 6;
            IsPriorityCheckBox.Text = "Priority";
            IsPriorityCheckBox.UseVisualStyleBackColor = true;
            IsPriorityCheckBox.CheckedChanged += IsPriorityCheckBox_CheckedChanged;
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
            FullNameTextBox.Size = new Size(461, 74);
            FullNameTextBox.TabIndex = 2;
            FullNameTextBox.Text = "";
            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            // 
            // AddressControl
            // 
            AddressControl.Address = null;
            AddressControl.Dock = DockStyle.Fill;
            AddressControl.IsReadOnly = false;
            AddressControl.Location = new Point(3, 184);
            AddressControl.Margin = new Padding(3, 4, 3, 4);
            AddressControl.MinimumSize = new Size(500, 180);
            AddressControl.Name = "AddressControl";
            AddressControl.Size = new Size(500, 180);
            AddressControl.TabIndex = 3;
            // 
            // DiscountsPanel
            // 
            DiscountsPanel.Controls.Add(RemoveDiscountButton);
            DiscountsPanel.Controls.Add(AddDiscountButton);
            DiscountsPanel.Controls.Add(DiscountsListBox);
            DiscountsPanel.Controls.Add(DiscountsLabel);
            DiscountsPanel.Dock = DockStyle.Fill;
            DiscountsPanel.Location = new Point(3, 363);
            DiscountsPanel.Name = "DiscountsPanel";
            DiscountsPanel.Size = new Size(461, 236);
            DiscountsPanel.TabIndex = 4;
            // 
            // RemoveDiscountButton
            // 
            RemoveDiscountButton.Location = new Point(290, 84);
            RemoveDiscountButton.Name = "RemoveDiscountButton";
            RemoveDiscountButton.Size = new Size(90, 44);
            RemoveDiscountButton.TabIndex = 3;
            RemoveDiscountButton.Text = "Remove";
            RemoveDiscountButton.UseVisualStyleBackColor = true;
            RemoveDiscountButton.Click += RemoveDiscountButton_Click;
            // 
            // AddDiscountButton
            // 
            AddDiscountButton.Location = new Point(290, 35);
            AddDiscountButton.Name = "AddDiscountButton";
            AddDiscountButton.Size = new Size(90, 43);
            AddDiscountButton.TabIndex = 2;
            AddDiscountButton.Text = "Add";
            AddDiscountButton.UseVisualStyleBackColor = true;
            AddDiscountButton.Click += AddDiscountButton_Click;
            // 
            // DiscountsListBox
            // 
            DiscountsListBox.FormattingEnabled = true;
            DiscountsListBox.ItemHeight = 15;
            DiscountsListBox.Location = new Point(3, 34);
            DiscountsListBox.Name = "DiscountsListBox";
            DiscountsListBox.Size = new Size(281, 94);
            DiscountsListBox.TabIndex = 1;
            // 
            // DiscountsLabel
            // 
            DiscountsLabel.AutoSize = true;
            DiscountsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            DiscountsLabel.Location = new Point(3, 16);
            DiscountsLabel.Name = "DiscountsLabel";
            DiscountsLabel.Size = new Size(64, 15);
            DiscountsLabel.TabIndex = 0;
            DiscountsLabel.Text = "Discounts:";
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
            Size = new Size(788, 608);
            MainPanel.ResumeLayout(false);
            CustomersListPanel.ResumeLayout(false);
            CustomersListPanel.PerformLayout();
            CustomersEditPanel.ResumeLayout(false);
            IdAndCostPanel.ResumeLayout(false);
            IdAndCostPanel.PerformLayout();
            DiscountsPanel.ResumeLayout(false);
            DiscountsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ValidationErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private TableLayoutPanel CustomersListPanel;
        private ListBox CustomersListBox;
        private Button AddButton;
        private Button RemoveButton;
        private Label CustomersLabel;
        private Button ClearButton;
        private TableLayoutPanel CustomersEditPanel;
        private Panel IdAndCostPanel;
        private Label FullNameLabel;
        private TextBox IdTextBox;
        private Label IdLabel;
        private Label SelectedItemLabel;
        private RichTextBox FullNameTextBox;
        private ErrorProvider ValidationErrorProvider;
        private AddressControl AddressControl;
        private CheckBox IsPriorityCheckBox;
        private Panel DiscountsPanel;
        private Label DiscountsLabel;
        private ListBox DiscountsListBox;
        private Button RemoveDiscountButton;
        private Button AddDiscountButton;
    }
}
