namespace ObjectOrientedPractices.View.Tabs
{
    partial class OrdersTab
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
            OrdersDataGridView = new DataGridView();
            SelectedOrderLabel = new Label();
            SelectedOrderPanel = new TableLayoutPanel();
            AmountLabel = new Label();
            SelectedOrderInfoPanel = new Panel();
            PriorityOptionsPanel = new Panel();
            DeliveryTimeLabel = new Label();
            DeliveryTimeComboBox = new ComboBox();
            PriorityOptionsLabel = new Label();
            OrderItemsLabel = new Label();
            StatusComboBox = new ComboBox();
            CreatedTextBox = new TextBox();
            IdTextBox = new TextBox();
            StatusLabel = new Label();
            CreatedLabel = new Label();
            IdLabel = new Label();
            AddressControl = new AddressControl();
            OrderItemsListBox = new ListBox();
            AmountValueLabel = new Label();
            OrdersLabel = new Label();
            MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            SelectedOrderPanel.SuspendLayout();
            SelectedOrderInfoPanel.SuspendLayout();
            PriorityOptionsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 2;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            MainPanel.Controls.Add(OrdersDataGridView, 0, 1);
            MainPanel.Controls.Add(SelectedOrderLabel, 1, 0);
            MainPanel.Controls.Add(SelectedOrderPanel, 1, 1);
            MainPanel.Controls.Add(OrdersLabel, 0, 0);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Margin = new Padding(3, 2, 3, 2);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 2;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainPanel.Size = new Size(1050, 525);
            MainPanel.TabIndex = 0;
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.AllowUserToDeleteRows = false;
            OrdersDataGridView.AllowUserToResizeRows = false;
            OrdersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Dock = DockStyle.Fill;
            OrdersDataGridView.Location = new Point(3, 21);
            OrdersDataGridView.Margin = new Padding(3, 2, 3, 2);
            OrdersDataGridView.MultiSelect = false;
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.RowHeadersVisible = false;
            OrdersDataGridView.RowHeadersWidth = 51;
            OrdersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            OrdersDataGridView.Size = new Size(519, 502);
            OrdersDataGridView.TabIndex = 0;
            OrdersDataGridView.CellFormatting += OrdersDataGridView_CellFormatting;
            OrdersDataGridView.SelectionChanged += OrdersDataGridView_SelectionChanged;
            // 
            // SelectedOrderLabel
            // 
            SelectedOrderLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SelectedOrderLabel.AutoSize = true;
            SelectedOrderLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            SelectedOrderLabel.Location = new Point(528, 4);
            SelectedOrderLabel.Name = "SelectedOrderLabel";
            SelectedOrderLabel.Size = new Size(93, 15);
            SelectedOrderLabel.TabIndex = 2;
            SelectedOrderLabel.Text = "Selected order:";
            // 
            // SelectedOrderPanel
            // 
            SelectedOrderPanel.ColumnCount = 1;
            SelectedOrderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SelectedOrderPanel.Controls.Add(AmountLabel, 0, 2);
            SelectedOrderPanel.Controls.Add(SelectedOrderInfoPanel, 0, 0);
            SelectedOrderPanel.Controls.Add(OrderItemsListBox, 0, 1);
            SelectedOrderPanel.Controls.Add(AmountValueLabel, 0, 3);
            SelectedOrderPanel.Dock = DockStyle.Fill;
            SelectedOrderPanel.Location = new Point(528, 21);
            SelectedOrderPanel.Margin = new Padding(3, 2, 3, 2);
            SelectedOrderPanel.Name = "SelectedOrderPanel";
            SelectedOrderPanel.RowCount = 4;
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 278F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            SelectedOrderPanel.Size = new Size(519, 502);
            SelectedOrderPanel.TabIndex = 4;
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AmountLabel.Location = new Point(461, 457);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(55, 15);
            AmountLabel.TabIndex = 0;
            AmountLabel.Text = "Amount:";
            // 
            // SelectedOrderInfoPanel
            // 
            SelectedOrderInfoPanel.Controls.Add(AddressControl);
            SelectedOrderInfoPanel.Controls.Add(PriorityOptionsPanel);
            SelectedOrderInfoPanel.Controls.Add(OrderItemsLabel);
            SelectedOrderInfoPanel.Controls.Add(StatusComboBox);
            SelectedOrderInfoPanel.Controls.Add(CreatedTextBox);
            SelectedOrderInfoPanel.Controls.Add(IdTextBox);
            SelectedOrderInfoPanel.Controls.Add(StatusLabel);
            SelectedOrderInfoPanel.Controls.Add(CreatedLabel);
            SelectedOrderInfoPanel.Controls.Add(IdLabel);
            SelectedOrderInfoPanel.Dock = DockStyle.Fill;
            SelectedOrderInfoPanel.Location = new Point(3, 2);
            SelectedOrderInfoPanel.Margin = new Padding(3, 2, 3, 2);
            SelectedOrderInfoPanel.Name = "SelectedOrderInfoPanel";
            SelectedOrderInfoPanel.Size = new Size(513, 274);
            SelectedOrderInfoPanel.TabIndex = 3;
            // 
            // PriorityOptionsPanel
            // 
            PriorityOptionsPanel.Controls.Add(DeliveryTimeLabel);
            PriorityOptionsPanel.Controls.Add(DeliveryTimeComboBox);
            PriorityOptionsPanel.Controls.Add(PriorityOptionsLabel);
            PriorityOptionsPanel.Location = new Point(239, 12);
            PriorityOptionsPanel.Name = "PriorityOptionsPanel";
            PriorityOptionsPanel.Size = new Size(248, 87);
            PriorityOptionsPanel.TabIndex = 8;
            // 
            // DeliveryTimeLabel
            // 
            DeliveryTimeLabel.AutoSize = true;
            DeliveryTimeLabel.Location = new Point(11, 32);
            DeliveryTimeLabel.Name = "DeliveryTimeLabel";
            DeliveryTimeLabel.Size = new Size(82, 15);
            DeliveryTimeLabel.TabIndex = 13;
            DeliveryTimeLabel.Text = "Delivery Time:";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(99, 25);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(121, 23);
            DeliveryTimeComboBox.TabIndex = 12;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
            // 
            // PriorityOptionsLabel
            // 
            PriorityOptionsLabel.AutoSize = true;
            PriorityOptionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PriorityOptionsLabel.Location = new Point(3, 0);
            PriorityOptionsLabel.Name = "PriorityOptionsLabel";
            PriorityOptionsLabel.Size = new Size(94, 15);
            PriorityOptionsLabel.TabIndex = 0;
            PriorityOptionsLabel.Text = "Priority Oprions";
            // 
            // OrderItemsLabel
            // 
            OrderItemsLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            OrderItemsLabel.AutoSize = true;
            OrderItemsLabel.Location = new Point(0, 259);
            OrderItemsLabel.Name = "OrderItemsLabel";
            OrderItemsLabel.Size = new Size(72, 15);
            OrderItemsLabel.TabIndex = 7;
            OrderItemsLabel.Text = "Order items:";
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(76, 62);
            StatusComboBox.Margin = new Padding(3, 2, 3, 2);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(133, 23);
            StatusComboBox.TabIndex = 6;
            StatusComboBox.Text = "New";
            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(76, 37);
            CreatedTextBox.Margin = new Padding(3, 2, 3, 2);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.ReadOnly = true;
            CreatedTextBox.Size = new Size(133, 23);
            CreatedTextBox.TabIndex = 5;
            CreatedTextBox.Text = "11.12.2013 22:55";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(76, 12);
            IdTextBox.Margin = new Padding(3, 2, 3, 2);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(133, 23);
            IdTextBox.TabIndex = 4;
            IdTextBox.Text = "123";
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(15, 64);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(42, 15);
            StatusLabel.TabIndex = 3;
            StatusLabel.Text = "Status:";
            // 
            // CreatedLabel
            // 
            CreatedLabel.AutoSize = true;
            CreatedLabel.Location = new Point(15, 42);
            CreatedLabel.Name = "CreatedLabel";
            CreatedLabel.Size = new Size(51, 15);
            CreatedLabel.TabIndex = 2;
            CreatedLabel.Text = "Created:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(15, 14);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(20, 15);
            IdLabel.TabIndex = 1;
            IdLabel.Text = "Id:";
            // 
            // AddressControl
            // 
            AddressControl.Address = null;
            AddressControl.IsReadOnly = true;
            AddressControl.Location = new Point(6, 88);
            AddressControl.MinimumSize = new Size(500, 180);
            AddressControl.Name = "AddressControl";
            AddressControl.Size = new Size(500, 198);
            AddressControl.TabIndex = 0;
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.Dock = DockStyle.Fill;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.ItemHeight = 15;
            OrderItemsListBox.Location = new Point(3, 280);
            OrderItemsListBox.Margin = new Padding(3, 2, 3, 2);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(513, 168);
            OrderItemsListBox.TabIndex = 4;
            // 
            // AmountValueLabel
            // 
            AmountValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountValueLabel.AutoSize = true;
            AmountValueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            AmountValueLabel.Location = new Point(448, 472);
            AmountValueLabel.Name = "AmountValueLabel";
            AmountValueLabel.Size = new Size(68, 21);
            AmountValueLabel.TabIndex = 1;
            AmountValueLabel.Text = "3000,00";
            // 
            // OrdersLabel
            // 
            OrdersLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            OrdersLabel.AutoSize = true;
            OrdersLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            OrdersLabel.Location = new Point(3, 4);
            OrdersLabel.Name = "OrdersLabel";
            OrdersLabel.Size = new Size(48, 15);
            OrdersLabel.TabIndex = 5;
            OrdersLabel.Text = "Orders:";
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(1050, 525);
            Name = "OrdersTab";
            Size = new Size(1050, 525);
            MainPanel.ResumeLayout(false);
            MainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            SelectedOrderPanel.ResumeLayout(false);
            SelectedOrderPanel.PerformLayout();
            SelectedOrderInfoPanel.ResumeLayout(false);
            SelectedOrderInfoPanel.PerformLayout();
            PriorityOptionsPanel.ResumeLayout(false);
            PriorityOptionsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainPanel;
        private DataGridView OrdersDataGridView;
        private Label SelectedOrderLabel;
        private Panel SelectedOrderInfoPanel;
        private AddressControl AddressControl;
        private TextBox CreatedTextBox;
        private TextBox IdTextBox;
        private Label StatusLabel;
        private Label CreatedLabel;
        private Label IdLabel;
        private ComboBox StatusComboBox;
        private TableLayoutPanel SelectedOrderPanel;
        private Label OrderItemsLabel;
        private ListBox OrderItemsListBox;
        private Label AmountValueLabel;
        private Label AmountLabel;
        private Label OrdersLabel;
        private Panel PriorityOptionsPanel;
        private Label PriorityOptionsLabel;
        private Label DeliveryTimeLabel;
        private ComboBox DeliveryTimeComboBox;
    }
}
