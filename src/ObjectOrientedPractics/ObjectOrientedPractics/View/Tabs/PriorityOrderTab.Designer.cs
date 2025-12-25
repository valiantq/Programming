namespace ObjectOrientedPractices.View.Tabs
{
    partial class PriorityOrderTab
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
            SelectedOrderPanel = new TableLayoutPanel();
            AmountLabel = new Label();
            SelectedOrderInfoPanel = new Panel();
            DeliveryTimeLabel = new Label();
            DeliveryTimeComboBox = new ComboBox();
            PriorityOptionsLabel = new Label();
            SelectedOrderLabel = new Label();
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
            ButtonsPanel = new Panel();
            ClearOrderButton = new Button();
            RemoveItemButton = new Button();
            AddItemButton = new Button();
            SelectedOrderPanel.SuspendLayout();
            SelectedOrderInfoPanel.SuspendLayout();
            ButtonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // SelectedOrderPanel
            // 
            SelectedOrderPanel.ColumnCount = 1;
            SelectedOrderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SelectedOrderPanel.Controls.Add(AmountLabel, 0, 2);
            SelectedOrderPanel.Controls.Add(SelectedOrderInfoPanel, 0, 0);
            SelectedOrderPanel.Controls.Add(OrderItemsListBox, 0, 1);
            SelectedOrderPanel.Controls.Add(AmountValueLabel, 0, 3);
            SelectedOrderPanel.Controls.Add(ButtonsPanel, 0, 4);
            SelectedOrderPanel.Dock = DockStyle.Fill;
            SelectedOrderPanel.Location = new Point(0, 0);
            SelectedOrderPanel.Margin = new Padding(3, 2, 3, 2);
            SelectedOrderPanel.Name = "SelectedOrderPanel";
            SelectedOrderPanel.RowCount = 5;
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 278F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            SelectedOrderPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            SelectedOrderPanel.Size = new Size(593, 541);
            SelectedOrderPanel.TabIndex = 5;
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AmountLabel.Location = new Point(535, 446);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(55, 15);
            AmountLabel.TabIndex = 0;
            AmountLabel.Text = "Amount:";
            // 
            // SelectedOrderInfoPanel
            // 
            SelectedOrderInfoPanel.Controls.Add(DeliveryTimeLabel);
            SelectedOrderInfoPanel.Controls.Add(DeliveryTimeComboBox);
            SelectedOrderInfoPanel.Controls.Add(PriorityOptionsLabel);
            SelectedOrderInfoPanel.Controls.Add(SelectedOrderLabel);
            SelectedOrderInfoPanel.Controls.Add(OrderItemsLabel);
            SelectedOrderInfoPanel.Controls.Add(StatusComboBox);
            SelectedOrderInfoPanel.Controls.Add(CreatedTextBox);
            SelectedOrderInfoPanel.Controls.Add(IdTextBox);
            SelectedOrderInfoPanel.Controls.Add(StatusLabel);
            SelectedOrderInfoPanel.Controls.Add(CreatedLabel);
            SelectedOrderInfoPanel.Controls.Add(IdLabel);
            SelectedOrderInfoPanel.Controls.Add(AddressControl);
            SelectedOrderInfoPanel.Dock = DockStyle.Fill;
            SelectedOrderInfoPanel.Location = new Point(3, 2);
            SelectedOrderInfoPanel.Margin = new Padding(3, 2, 3, 2);
            SelectedOrderInfoPanel.Name = "SelectedOrderInfoPanel";
            SelectedOrderInfoPanel.Size = new Size(587, 274);
            SelectedOrderInfoPanel.TabIndex = 3;
            // 
            // DeliveryTimeLabel
            // 
            DeliveryTimeLabel.AutoSize = true;
            DeliveryTimeLabel.Location = new Point(256, 35);
            DeliveryTimeLabel.Name = "DeliveryTimeLabel";
            DeliveryTimeLabel.Size = new Size(82, 15);
            DeliveryTimeLabel.TabIndex = 11;
            DeliveryTimeLabel.Text = "Delivery Time:";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(362, 35);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(121, 23);
            DeliveryTimeComboBox.TabIndex = 10;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
            // 
            // PriorityOptionsLabel
            // 
            PriorityOptionsLabel.AutoSize = true;
            PriorityOptionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PriorityOptionsLabel.Location = new Point(256, 9);
            PriorityOptionsLabel.Name = "PriorityOptionsLabel";
            PriorityOptionsLabel.Size = new Size(97, 15);
            PriorityOptionsLabel.TabIndex = 9;
            PriorityOptionsLabel.Text = "Priority Options:";
            // 
            // SelectedOrderLabel
            // 
            SelectedOrderLabel.AutoSize = true;
            SelectedOrderLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            SelectedOrderLabel.Location = new Point(14, 9);
            SelectedOrderLabel.Name = "SelectedOrderLabel";
            SelectedOrderLabel.Size = new Size(95, 15);
            SelectedOrderLabel.TabIndex = 8;
            SelectedOrderLabel.Text = "Selected Order:";
            // 
            // OrderItemsLabel
            // 
            OrderItemsLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            OrderItemsLabel.AutoSize = true;
            OrderItemsLabel.Location = new Point(0, 433);
            OrderItemsLabel.Name = "OrderItemsLabel";
            OrderItemsLabel.Size = new Size(72, 15);
            OrderItemsLabel.TabIndex = 7;
            OrderItemsLabel.Text = "Order items:";
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(75, 76);
            StatusComboBox.Margin = new Padding(3, 2, 3, 2);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(133, 23);
            StatusComboBox.TabIndex = 6;
            StatusComboBox.Text = "New";
            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(75, 51);
            CreatedTextBox.Margin = new Padding(3, 2, 3, 2);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.ReadOnly = true;
            CreatedTextBox.Size = new Size(133, 23);
            CreatedTextBox.TabIndex = 5;
            CreatedTextBox.Text = "11.12.2013 22:55";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(75, 26);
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
            StatusLabel.Location = new Point(14, 78);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(42, 15);
            StatusLabel.TabIndex = 3;
            StatusLabel.Text = "Status:";
            // 
            // CreatedLabel
            // 
            CreatedLabel.AutoSize = true;
            CreatedLabel.Location = new Point(14, 56);
            CreatedLabel.Name = "CreatedLabel";
            CreatedLabel.Size = new Size(51, 15);
            CreatedLabel.TabIndex = 2;
            CreatedLabel.Text = "Created:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(14, 28);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(20, 15);
            IdLabel.TabIndex = 1;
            IdLabel.Text = "Id:";
            // 
            // AddressControl
            // 
            AddressControl.Address = null;
            AddressControl.IsReadOnly = true;
            AddressControl.Location = new Point(5, 102);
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
            OrderItemsListBox.Size = new Size(587, 157);
            OrderItemsListBox.TabIndex = 4;
            // 
            // AmountValueLabel
            // 
            AmountValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountValueLabel.AutoSize = true;
            AmountValueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            AmountValueLabel.Location = new Point(522, 461);
            AmountValueLabel.Name = "AmountValueLabel";
            AmountValueLabel.Size = new Size(68, 21);
            AmountValueLabel.TabIndex = 1;
            AmountValueLabel.Text = "3000,00";
            // 
            // ButtonsPanel
            // 
            ButtonsPanel.Controls.Add(ClearOrderButton);
            ButtonsPanel.Controls.Add(RemoveItemButton);
            ButtonsPanel.Controls.Add(AddItemButton);
            ButtonsPanel.Dock = DockStyle.Fill;
            ButtonsPanel.Location = new Point(3, 494);
            ButtonsPanel.Name = "ButtonsPanel";
            ButtonsPanel.Size = new Size(587, 44);
            ButtonsPanel.TabIndex = 5;
            // 
            // ClearOrderButton
            // 
            ClearOrderButton.Location = new Point(493, 3);
            ClearOrderButton.Name = "ClearOrderButton";
            ClearOrderButton.Size = new Size(91, 37);
            ClearOrderButton.TabIndex = 2;
            ClearOrderButton.Text = "Clear Order";
            ClearOrderButton.UseVisualStyleBackColor = true;
            ClearOrderButton.Click += ClearOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(111, 4);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(109, 37);
            RemoveItemButton.TabIndex = 1;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // AddItemButton
            // 
            AddItemButton.Location = new Point(14, 3);
            AddItemButton.Name = "AddItemButton";
            AddItemButton.Size = new Size(91, 38);
            AddItemButton.TabIndex = 0;
            AddItemButton.Text = "Add Item";
            AddItemButton.UseVisualStyleBackColor = true;
            AddItemButton.Click += AddItemButton_Click;
            // 
            // PriorityOrderTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SelectedOrderPanel);
            Name = "PriorityOrderTab";
            Size = new Size(593, 541);
            SelectedOrderPanel.ResumeLayout(false);
            SelectedOrderPanel.PerformLayout();
            SelectedOrderInfoPanel.ResumeLayout(false);
            SelectedOrderInfoPanel.PerformLayout();
            ButtonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel SelectedOrderPanel;
        private Label AmountLabel;
        private Panel SelectedOrderInfoPanel;
        private Label OrderItemsLabel;
        private ComboBox StatusComboBox;
        private TextBox CreatedTextBox;
        private TextBox IdTextBox;
        private Label StatusLabel;
        private Label CreatedLabel;
        private Label IdLabel;
        private AddressControl AddressControl;
        private ListBox OrderItemsListBox;
        private Label AmountValueLabel;
        private Label SelectedOrderLabel;
        private Label PriorityOptionsLabel;
        private Label DeliveryTimeLabel;
        private ComboBox DeliveryTimeComboBox;
        private Panel ButtonsPanel;
        private Button ClearOrderButton;
        private Button RemoveItemButton;
        private Button AddItemButton;
    }
}
