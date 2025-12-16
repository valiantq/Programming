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
            ButtonsTableLayoutPanel = new TableLayoutPanel();
            CreateOrderButton = new Button();
            RemoveItemButton = new Button();
            ClearCartButton = new Button();
            CartListBox = new ListBox();
            AmountLabel = new Label();
            AmountSumLabel = new Label();
            panel1 = new Panel();
            CustomerComboBox = new ComboBox();
            CustomerLabel = new Label();
            ItemsPanel = new TableLayoutPanel();
            AddButton = new Button();
            ItemsListBox = new ListBox();
            ItemsLabel = new Label();
            MainPanel.SuspendLayout();
            CartPanel.SuspendLayout();
            ButtonsTableLayoutPanel.SuspendLayout();
            panel1.SuspendLayout();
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
            MainPanel.Margin = new Padding(3, 4, 3, 4);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 1;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            MainPanel.Size = new Size(900, 550);
            MainPanel.TabIndex = 0;
            // 
            // CartPanel
            // 
            CartPanel.ColumnCount = 1;
            CartPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            CartPanel.Controls.Add(ButtonsTableLayoutPanel, 0, 4);
            CartPanel.Controls.Add(CartListBox, 0, 1);
            CartPanel.Controls.Add(AmountLabel, 0, 2);
            CartPanel.Controls.Add(AmountSumLabel, 0, 3);
            CartPanel.Controls.Add(panel1, 0, 0);
            CartPanel.Dock = DockStyle.Fill;
            CartPanel.Location = new Point(363, 4);
            CartPanel.Margin = new Padding(3, 4, 3, 4);
            CartPanel.Name = "CartPanel";
            CartPanel.RowCount = 5;
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            CartPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            CartPanel.Size = new Size(534, 542);
            CartPanel.TabIndex = 5;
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
            ButtonsTableLayoutPanel.Location = new Point(3, 479);
            ButtonsTableLayoutPanel.Margin = new Padding(3, 4, 3, 4);
            ButtonsTableLayoutPanel.Name = "ButtonsTableLayoutPanel";
            ButtonsTableLayoutPanel.RowCount = 1;
            ButtonsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ButtonsTableLayoutPanel.Size = new Size(528, 59);
            ButtonsTableLayoutPanel.TabIndex = 5;
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Dock = DockStyle.Fill;
            CreateOrderButton.Location = new Point(3, 4);
            CreateOrderButton.Margin = new Padding(3, 4, 3, 4);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(126, 51);
            CreateOrderButton.TabIndex = 0;
            CreateOrderButton.Text = "Create order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            CreateOrderButton.Click += CreateOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Dock = DockStyle.Fill;
            RemoveItemButton.Location = new Point(267, 4);
            RemoveItemButton.Margin = new Padding(3, 4, 3, 4);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(126, 51);
            RemoveItemButton.TabIndex = 1;
            RemoveItemButton.Text = "Remove item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // ClearCartButton
            // 
            ClearCartButton.Dock = DockStyle.Fill;
            ClearCartButton.Location = new Point(399, 4);
            ClearCartButton.Margin = new Padding(3, 4, 3, 4);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(126, 51);
            ClearCartButton.TabIndex = 2;
            ClearCartButton.Text = "Clear cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            ClearCartButton.Click += ClearCartButton_Click;
            // 
            // CartListBox
            // 
            CartListBox.Dock = DockStyle.Fill;
            CartListBox.FormattingEnabled = true;
            CartListBox.Location = new Point(3, 31);
            CartListBox.Margin = new Padding(3, 4, 3, 4);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(528, 366);
            CartListBox.TabIndex = 0;
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AmountLabel.Location = new Point(460, 408);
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
            AmountSumLabel.Location = new Point(426, 428);
            AmountSumLabel.Name = "AmountSumLabel";
            AmountSumLabel.Size = new Size(105, 32);
            AmountSumLabel.TabIndex = 8;
            AmountSumLabel.Text = "1234,56";
            // 
            // panel1
            // 
            panel1.Controls.Add(CustomerComboBox);
            panel1.Controls.Add(CustomerLabel);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(528, 21);
            panel1.TabIndex = 9;
            // 
            // CustomerComboBox
            // 
            CustomerComboBox.FormattingEnabled = true;
            CustomerComboBox.Location = new Point(152, -3);
            CustomerComboBox.Margin = new Padding(3, 4, 3, 4);
            CustomerComboBox.Name = "CustomerComboBox";
            CustomerComboBox.Size = new Size(262, 28);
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
            CustomerLabel.Size = new Size(132, 20);
            CustomerLabel.TabIndex = 3;
            CustomerLabel.Text = "Cart of customer:";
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
            ItemsPanel.Location = new Point(3, 3);
            ItemsPanel.Name = "ItemsPanel";
            ItemsPanel.RowCount = 3;
            ItemsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            ItemsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            ItemsPanel.Size = new Size(354, 544);
            ItemsPanel.TabIndex = 4;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 481);
            AddButton.Margin = new Padding(3, 4, 3, 4);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(112, 59);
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
            ItemsListBox.Location = new Point(3, 31);
            ItemsListBox.Margin = new Padding(3, 4, 3, 4);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(348, 442);
            ItemsListBox.TabIndex = 4;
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
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CartsTab";
            Size = new Size(900, 550);
            MainPanel.ResumeLayout(false);
            CartPanel.ResumeLayout(false);
            CartPanel.PerformLayout();
            ButtonsTableLayoutPanel.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ItemsPanel.ResumeLayout(false);
            ItemsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private TableLayoutPanel CartPanel;
        private TableLayoutPanel ButtonsTableLayoutPanel;
        private Button CreateOrderButton;
        private Button RemoveItemButton;
        private Button ClearCartButton;
        private ListBox CartListBox;
        private Label CustomerLabel;
        private Label AmountLabel;
        private Label AmountSumLabel;
        private TableLayoutPanel ItemsPanel;
        private ListBox ItemsListBox;
        private Label ItemsLabel;
        private Button AddButton;
        private Panel panel1;
        private ComboBox CustomerComboBox;
    }
}
