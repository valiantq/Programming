namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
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
            MainPanel = new TableLayoutPanel();
            CartPanel = new TableLayoutPanel();
            ButtonsTableLayoutPanel = new TableLayoutPanel();
            CreateOrderButton = new Button();
            RemoveItemButton = new Button();
            ClearCartButton = new Button();
            CartListBox = new ListBox();
            CartLabel = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            CustomerComboBox = new ComboBox();
            CustomerLabel = new Label();
            AmountLabel = new Label();
            AmountSumLabel = new Label();
            AddButtonPanel = new TableLayoutPanel();
            AddButton = new Button();
            ItemsLabel = new Label();
            ItemsListBox = new ListBox();
            MainPanel.SuspendLayout();
            CartPanel.SuspendLayout();
            ButtonsTableLayoutPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            AddButtonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 2;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            MainPanel.Controls.Add(CartPanel, 1, 1);
            MainPanel.Controls.Add(AddButtonPanel, 0, 2);
            MainPanel.Controls.Add(ItemsLabel, 0, 0);
            MainPanel.Controls.Add(ItemsListBox, 0, 1);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.ImeMode = ImeMode.NoControl;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Margin = new Padding(3, 4, 3, 4);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 3;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            MainPanel.Size = new Size(831, 664);
            MainPanel.TabIndex = 0;
            // 
            // CartPanel
            // 
            CartPanel.ColumnCount = 1;
            CartPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            CartPanel.Controls.Add(ButtonsTableLayoutPanel, 0, 6);
            CartPanel.Controls.Add(CartListBox, 0, 3);
            CartPanel.Controls.Add(CartLabel, 0, 2);
            CartPanel.Controls.Add(tableLayoutPanel1, 0, 0);
            CartPanel.Controls.Add(AmountLabel, 0, 4);
            CartPanel.Controls.Add(AmountSumLabel, 0, 5);
            CartPanel.Dock = DockStyle.Fill;
            CartPanel.Location = new Point(335, 31);
            CartPanel.Margin = new Padding(3, 4, 3, 4);
            CartPanel.Name = "CartPanel";
            CartPanel.RowCount = 8;
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            CartPanel.Size = new Size(493, 562);
            CartPanel.TabIndex = 0;
            // 
            // ButtonsTableLayoutPanel
            // 
            ButtonsTableLayoutPanel.ColumnCount = 4;
            ButtonsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsTableLayoutPanel.Controls.Add(CreateOrderButton, 0, 0);
            ButtonsTableLayoutPanel.Controls.Add(RemoveItemButton, 2, 0);
            ButtonsTableLayoutPanel.Controls.Add(ClearCartButton, 3, 0);
            ButtonsTableLayoutPanel.Dock = DockStyle.Fill;
            ButtonsTableLayoutPanel.Location = new Point(3, 339);
            ButtonsTableLayoutPanel.Margin = new Padding(3, 4, 3, 4);
            ButtonsTableLayoutPanel.Name = "ButtonsTableLayoutPanel";
            ButtonsTableLayoutPanel.RowCount = 1;
            ButtonsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ButtonsTableLayoutPanel.Size = new Size(487, 59);
            ButtonsTableLayoutPanel.TabIndex = 5;
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Dock = DockStyle.Fill;
            CreateOrderButton.Location = new Point(3, 4);
            CreateOrderButton.Margin = new Padding(3, 4, 3, 4);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(115, 51);
            CreateOrderButton.TabIndex = 0;
            CreateOrderButton.Text = "Create order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            CreateOrderButton.Click += CreateOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Dock = DockStyle.Fill;
            RemoveItemButton.Location = new Point(245, 4);
            RemoveItemButton.Margin = new Padding(3, 4, 3, 4);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(115, 51);
            RemoveItemButton.TabIndex = 1;
            RemoveItemButton.Text = "Remove item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // ClearCartButton
            // 
            ClearCartButton.Dock = DockStyle.Fill;
            ClearCartButton.Location = new Point(366, 4);
            ClearCartButton.Margin = new Padding(3, 4, 3, 4);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(118, 51);
            ClearCartButton.TabIndex = 2;
            ClearCartButton.Text = "Clear cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            ClearCartButton.Click += ClearCartButton_Click;
            // 
            // CartListBox
            // 
            CartListBox.Dock = DockStyle.Fill;
            CartListBox.FormattingEnabled = true;
            CartListBox.Location = new Point(3, 105);
            CartListBox.Margin = new Padding(3, 4, 3, 4);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(487, 152);
            CartListBox.TabIndex = 0;
            // 
            // CartLabel
            // 
            CartLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            CartLabel.AutoSize = true;
            CartLabel.Location = new Point(3, 81);
            CartLabel.Name = "CartLabel";
            CartLabel.Size = new Size(39, 20);
            CartLabel.TabIndex = 2;
            CartLabel.Text = "Cart:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(CustomerComboBox, 1, 0);
            tableLayoutPanel1.Controls.Add(CustomerLabel, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 4);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(487, 39);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // CustomerComboBox
            // 
            CustomerComboBox.Dock = DockStyle.Fill;
            CustomerComboBox.FormattingEnabled = true;
            CustomerComboBox.Location = new Point(117, 4);
            CustomerComboBox.Margin = new Padding(3, 4, 3, 4);
            CustomerComboBox.Name = "CustomerComboBox";
            CustomerComboBox.Size = new Size(367, 28);
            CustomerComboBox.TabIndex = 4;
            CustomerComboBox.SelectedIndexChanged += CustomerComboBox_SelectedIndexChanged;
            // 
            // CustomerLabel
            // 
            CustomerLabel.Anchor = AnchorStyles.Left;
            CustomerLabel.AutoSize = true;
            CustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            CustomerLabel.Location = new Point(3, 9);
            CustomerLabel.Name = "CustomerLabel";
            CustomerLabel.Size = new Size(82, 20);
            CustomerLabel.TabIndex = 3;
            CustomerLabel.Text = "Customer:";
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AmountLabel.Location = new Point(419, 268);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(71, 20);
            AmountLabel.TabIndex = 7;
            AmountLabel.Text = "Amount:";
            // 
            // AmountSumLabel
            // 
            AmountSumLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountSumLabel.AutoSize = true;
            AmountSumLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            AmountSumLabel.Location = new Point(385, 288);
            AmountSumLabel.Name = "AmountSumLabel";
            AmountSumLabel.Size = new Size(105, 32);
            AmountSumLabel.TabIndex = 8;
            AmountSumLabel.Text = "1234,56";
            // 
            // AddButtonPanel
            // 
            AddButtonPanel.ColumnCount = 3;
            AddButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            AddButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            AddButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            AddButtonPanel.Controls.Add(AddButton, 0, 0);
            AddButtonPanel.Dock = DockStyle.Fill;
            AddButtonPanel.Location = new Point(3, 601);
            AddButtonPanel.Margin = new Padding(3, 4, 3, 4);
            AddButtonPanel.Name = "AddButtonPanel";
            AddButtonPanel.RowCount = 1;
            AddButtonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AddButtonPanel.Size = new Size(326, 59);
            AddButtonPanel.TabIndex = 1;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 4);
            AddButton.Margin = new Padding(3, 4, 3, 4);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(102, 51);
            AddButton.TabIndex = 0;
            AddButton.Text = "Add to cart";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ItemsLabel.Location = new Point(3, 0);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(49, 20);
            ItemsLabel.TabIndex = 2;
            ItemsLabel.Text = "Items";
            // 
            // ItemsListBox
            // 
            ItemsListBox.Dock = DockStyle.Fill;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.Location = new Point(3, 31);
            ItemsListBox.Margin = new Padding(3, 4, 3, 4);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(326, 562);
            ItemsListBox.TabIndex = 3;
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CartsTab";
            Size = new Size(831, 664);
            MainPanel.ResumeLayout(false);
            MainPanel.PerformLayout();
            CartPanel.ResumeLayout(false);
            CartPanel.PerformLayout();
            ButtonsTableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            AddButtonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private TableLayoutPanel CartPanel;
        private TableLayoutPanel AddButtonPanel;
        private Button AddButton;
        private Label ItemsLabel;
        private ListBox CartListBox;
        private Label CartLabel;
        private Label CustomerLabel;
        private TableLayoutPanel ButtonsTableLayoutPanel;
        private Button CreateOrderButton;
        private Button RemoveItemButton;
        private Button ClearCartButton;
        private ListBox ItemsListBox;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox CustomerComboBox;
        private Label AmountLabel;
        private Label AmountSumLabel;
    }
}
