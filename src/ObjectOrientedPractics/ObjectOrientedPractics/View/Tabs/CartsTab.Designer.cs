namespace ObjectOrientedPractices.View.Tabs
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
            ButtonsPanel = new TableLayoutPanel();
            CreateOrderButton = new Button();
            RemoveItemButton = new Button();
            ClearCartButton = new Button();
            CartListBox = new ListBox();
            CustomerSelectPanel = new Panel();
            CustomerComboBox = new ComboBox();
            CustomerLabel = new Label();
            DiscountsPanel = new Panel();
            TotalValueLabel = new Label();
            DiscountValueLabel = new Label();
            TotalLabel = new Label();
            DiscountLabel = new Label();
            DiscountsLabel = new Label();
            DiscountsListBox = new CheckedListBox();
            AmountPanel = new Panel();
            AmountLabel = new Label();
            AmountValueLabel = new Label();
            ItemsPanel = new TableLayoutPanel();
            AddButton = new Button();
            ItemsListBox = new ListBox();
            ItemsLabel = new Label();
            MainPanel.SuspendLayout();
            CartPanel.SuspendLayout();
            ButtonsPanel.SuspendLayout();
            CustomerSelectPanel.SuspendLayout();
            DiscountsPanel.SuspendLayout();
            AmountPanel.SuspendLayout();
            ItemsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 2;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            MainPanel.Controls.Add(CartPanel, 1, 0);
            MainPanel.Controls.Add(ItemsPanel, 0, 0);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.ImeMode = ImeMode.NoControl;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 1;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            MainPanel.Size = new Size(927, 483);
            MainPanel.TabIndex = 0;
            // 
            // CartPanel
            // 
            CartPanel.ColumnCount = 1;
            CartPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            CartPanel.Controls.Add(ButtonsPanel, 0, 3);
            CartPanel.Controls.Add(CartListBox, 0, 1);
            CartPanel.Controls.Add(CustomerSelectPanel, 0, 0);
            CartPanel.Controls.Add(DiscountsPanel, 0, 4);
            CartPanel.Controls.Add(AmountPanel, 0, 2);
            CartPanel.Dock = DockStyle.Fill;
            CartPanel.Location = new Point(373, 3);
            CartPanel.Name = "CartPanel";
            CartPanel.RowCount = 5;
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            CartPanel.Size = new Size(551, 477);
            CartPanel.TabIndex = 5;
            // 
            // ButtonsPanel
            // 
            ButtonsPanel.ColumnCount = 4;
            ButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            ButtonsPanel.Controls.Add(CreateOrderButton, 0, 0);
            ButtonsPanel.Controls.Add(RemoveItemButton, 2, 0);
            ButtonsPanel.Controls.Add(ClearCartButton, 3, 0);
            ButtonsPanel.Dock = DockStyle.Fill;
            ButtonsPanel.Location = new Point(3, 250);
            ButtonsPanel.Name = "ButtonsPanel";
            ButtonsPanel.RowCount = 1;
            ButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ButtonsPanel.Size = new Size(545, 44);
            ButtonsPanel.TabIndex = 5;
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Dock = DockStyle.Fill;
            CreateOrderButton.Location = new Point(3, 3);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(130, 38);
            CreateOrderButton.TabIndex = 0;
            CreateOrderButton.Text = "Create order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            CreateOrderButton.Click += CreateOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Dock = DockStyle.Fill;
            RemoveItemButton.Location = new Point(275, 3);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(130, 38);
            RemoveItemButton.TabIndex = 1;
            RemoveItemButton.Text = "Remove item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // ClearCartButton
            // 
            ClearCartButton.Dock = DockStyle.Fill;
            ClearCartButton.Location = new Point(411, 3);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(131, 38);
            ClearCartButton.TabIndex = 2;
            ClearCartButton.Text = "Clear cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            ClearCartButton.Click += ClearCartButton_Click;
            // 
            // CartListBox
            // 
            CartListBox.Dock = DockStyle.Fill;
            CartListBox.FormattingEnabled = true;
            CartListBox.ItemHeight = 15;
            CartListBox.Location = new Point(3, 23);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(545, 171);
            CartListBox.TabIndex = 0;
            // 
            // CustomerSelectPanel
            // 
            CustomerSelectPanel.Controls.Add(CustomerComboBox);
            CustomerSelectPanel.Controls.Add(CustomerLabel);
            CustomerSelectPanel.Dock = DockStyle.Fill;
            CustomerSelectPanel.Location = new Point(3, 2);
            CustomerSelectPanel.Margin = new Padding(3, 2, 3, 2);
            CustomerSelectPanel.Name = "CustomerSelectPanel";
            CustomerSelectPanel.Size = new Size(545, 16);
            CustomerSelectPanel.TabIndex = 9;
            // 
            // CustomerComboBox
            // 
            CustomerComboBox.FormattingEnabled = true;
            CustomerComboBox.Location = new Point(133, -2);
            CustomerComboBox.Name = "CustomerComboBox";
            CustomerComboBox.Size = new Size(230, 23);
            CustomerComboBox.TabIndex = 5;
            CustomerComboBox.SelectedIndexChanged += CustomerComboBox_SelectedIndexChanged;
            // 
            // CustomerLabel
            // 
            CustomerLabel.Anchor = AnchorStyles.Left;
            CustomerLabel.AutoSize = true;
            CustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            CustomerLabel.Location = new Point(3, 0);
            CustomerLabel.Name = "CustomerLabel";
            CustomerLabel.Size = new Size(104, 15);
            CustomerLabel.TabIndex = 3;
            CustomerLabel.Text = "Cart of customer:";
            // 
            // DiscountsPanel
            // 
            DiscountsPanel.Controls.Add(TotalValueLabel);
            DiscountsPanel.Controls.Add(DiscountValueLabel);
            DiscountsPanel.Controls.Add(TotalLabel);
            DiscountsPanel.Controls.Add(DiscountLabel);
            DiscountsPanel.Controls.Add(DiscountsLabel);
            DiscountsPanel.Controls.Add(DiscountsListBox);
            DiscountsPanel.Dock = DockStyle.Fill;
            DiscountsPanel.Location = new Point(3, 300);
            DiscountsPanel.Name = "DiscountsPanel";
            DiscountsPanel.Size = new Size(545, 174);
            DiscountsPanel.TabIndex = 10;
            // 
            // TotalValueLabel
            // 
            TotalValueLabel.AutoSize = true;
            TotalValueLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            TotalValueLabel.Location = new Point(411, 82);
            TotalValueLabel.Name = "TotalValueLabel";
            TotalValueLabel.Size = new Size(83, 25);
            TotalValueLabel.TabIndex = 14;
            TotalValueLabel.Text = "1111,11";
            // 
            // DiscountValueLabel
            // 
            DiscountValueLabel.AutoSize = true;
            DiscountValueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DiscountValueLabel.Location = new Point(411, 45);
            DiscountValueLabel.Name = "DiscountValueLabel";
            DiscountValueLabel.Size = new Size(68, 21);
            DiscountValueLabel.TabIndex = 13;
            DiscountValueLabel.Text = "1234,56";
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            TotalLabel.Location = new Point(353, 82);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(52, 21);
            TotalLabel.TabIndex = 12;
            TotalLabel.Text = "Total:";
            // 
            // DiscountLabel
            // 
            DiscountLabel.AutoSize = true;
            DiscountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            DiscountLabel.Location = new Point(316, 51);
            DiscountLabel.Name = "DiscountLabel";
            DiscountLabel.Size = new Size(89, 15);
            DiscountLabel.TabIndex = 11;
            DiscountLabel.Text = "Total Discount:";
            // 
            // DiscountsLabel
            // 
            DiscountsLabel.AutoSize = true;
            DiscountsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            DiscountsLabel.Location = new Point(0, 8);
            DiscountsLabel.Name = "DiscountsLabel";
            DiscountsLabel.Size = new Size(64, 15);
            DiscountsLabel.TabIndex = 10;
            DiscountsLabel.Text = "Discounts:";
            // 
            // DiscountsListBox
            // 
            DiscountsListBox.BackColor = Color.White;
            DiscountsListBox.BorderStyle = BorderStyle.FixedSingle;
            DiscountsListBox.CheckOnClick = true;
            DiscountsListBox.FormattingEnabled = true;
            DiscountsListBox.Location = new Point(0, 26);
            DiscountsListBox.Name = "DiscountsListBox";
            DiscountsListBox.Size = new Size(274, 92);
            DiscountsListBox.TabIndex = 9;
            DiscountsListBox.ItemCheck += DiscountsListBox_ItemCheck;
            // 
            // AmountPanel
            // 
            AmountPanel.Controls.Add(AmountLabel);
            AmountPanel.Controls.Add(AmountValueLabel);
            AmountPanel.Dock = DockStyle.Fill;
            AmountPanel.Location = new Point(3, 200);
            AmountPanel.Name = "AmountPanel";
            AmountPanel.Size = new Size(545, 44);
            AmountPanel.TabIndex = 11;
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AmountLabel.Location = new Point(487, 0);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(55, 15);
            AmountLabel.TabIndex = 7;
            AmountLabel.Text = "Amount:";
            // 
            // AmountValueLabel
            // 
            AmountValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountValueLabel.AutoSize = true;
            AmountValueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            AmountValueLabel.Location = new Point(474, 15);
            AmountValueLabel.Name = "AmountValueLabel";
            AmountValueLabel.Size = new Size(68, 21);
            AmountValueLabel.TabIndex = 8;
            AmountValueLabel.Text = "1234,56";
            // 
            // ItemsPanel
            // 
            ItemsPanel.ColumnCount = 3;
            ItemsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ItemsPanel.Controls.Add(AddButton, 0, 2);
            ItemsPanel.Controls.Add(ItemsListBox, 0, 1);
            ItemsPanel.Controls.Add(ItemsLabel, 0, 0);
            ItemsPanel.Dock = DockStyle.Fill;
            ItemsPanel.Location = new Point(3, 2);
            ItemsPanel.Margin = new Padding(3, 2, 3, 2);
            ItemsPanel.Name = "ItemsPanel";
            ItemsPanel.RowCount = 3;
            ItemsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            ItemsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            ItemsPanel.Size = new Size(364, 479);
            ItemsPanel.TabIndex = 4;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 432);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(115, 44);
            AddButton.TabIndex = 5;
            AddButton.Text = "Add to cart";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // ItemsListBox
            // 
            ItemsPanel.SetColumnSpan(ItemsListBox, 3);
            ItemsListBox.Dock = DockStyle.Fill;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.ItemHeight = 15;
            ItemsListBox.Location = new Point(3, 23);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(358, 403);
            ItemsListBox.TabIndex = 4;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ItemsLabel.Location = new Point(3, 0);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(39, 15);
            ItemsLabel.TabIndex = 2;
            ItemsLabel.Text = "Items";
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Name = "CartsTab";
            Size = new Size(927, 483);
            MainPanel.ResumeLayout(false);
            CartPanel.ResumeLayout(false);
            ButtonsPanel.ResumeLayout(false);
            CustomerSelectPanel.ResumeLayout(false);
            CustomerSelectPanel.PerformLayout();
            DiscountsPanel.ResumeLayout(false);
            DiscountsPanel.PerformLayout();
            AmountPanel.ResumeLayout(false);
            AmountPanel.PerformLayout();
            ItemsPanel.ResumeLayout(false);
            ItemsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private TableLayoutPanel CartPanel;
        private TableLayoutPanel ButtonsPanel;
        private Button CreateOrderButton;
        private Button RemoveItemButton;
        private Button ClearCartButton;
        private ListBox CartListBox;
        private Label CustomerLabel;
        private Label AmountLabel;
        private Label AmountValueLabel;
        private TableLayoutPanel ItemsPanel;
        private ListBox ItemsListBox;
        private Label ItemsLabel;
        private Button AddButton;
        private Panel CustomerSelectPanel;
        private ComboBox CustomerComboBox;
        private Panel DiscountsPanel;
        private Label DiscountsLabel;
        private CheckedListBox DiscountsListBox;
        private Panel AmountPanel;
        private Label TotalValueLabel;
        private Label DiscountValueLabel;
        private Label TotalLabel;
        private Label DiscountLabel;
    }
}
