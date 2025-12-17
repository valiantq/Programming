namespace ObjectOrientedPractices
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Model.PriorityOrder priorityOrder1 = new Model.PriorityOrder();
            Model.Address address1 = new Model.Address();
            MainTabControl = new TabControl();
            ItemsTabPage = new TabPage();
            itemsTab = new ObjectOrientedPractices.View.Tabs.ItemsTab();
            CustomersTabPage = new TabPage();
            customersTab = new ObjectOrientedPractices.View.Tabs.CustomersTab();
            CartsTabPage = new TabPage();
            cartsTab = new ObjectOrientedPractices.View.Tabs.CartsTab();
            OrdersTabPage = new TabPage();
            OrdersTab = new ObjectOrientedPractices.View.Tabs.OrdersTab();
            PriorityOrderTabPage = new TabPage();
            priorityOrderTab1 = new ObjectOrientedPractices.View.Tabs.PriorityOrderTab();
            MainTabControl.SuspendLayout();
            ItemsTabPage.SuspendLayout();
            CustomersTabPage.SuspendLayout();
            CartsTabPage.SuspendLayout();
            OrdersTabPage.SuspendLayout();
            PriorityOrderTabPage.SuspendLayout();
            SuspendLayout();
            // 
            // MainTabControl
            // 
            MainTabControl.Controls.Add(ItemsTabPage);
            MainTabControl.Controls.Add(CustomersTabPage);
            MainTabControl.Controls.Add(CartsTabPage);
            MainTabControl.Controls.Add(OrdersTabPage);
            MainTabControl.Controls.Add(PriorityOrderTabPage);
            MainTabControl.Dock = DockStyle.Fill;
            MainTabControl.Location = new Point(0, 0);
            MainTabControl.Name = "MainTabControl";
            MainTabControl.SelectedIndex = 0;
            MainTabControl.Size = new Size(1124, 571);
            MainTabControl.TabIndex = 0;
            MainTabControl.SelectedIndexChanged += MainTabControl_SelectedIndexChanged;
            // 
            // ItemsTabPage
            // 
            ItemsTabPage.Controls.Add(itemsTab);
            ItemsTabPage.Location = new Point(4, 24);
            ItemsTabPage.Name = "ItemsTabPage";
            ItemsTabPage.Padding = new Padding(3);
            ItemsTabPage.Size = new Size(1116, 543);
            ItemsTabPage.TabIndex = 0;
            ItemsTabPage.Text = "Items";
            ItemsTabPage.UseVisualStyleBackColor = true;
            // 
            // itemsTab
            // 
            itemsTab.Dock = DockStyle.Fill;
            itemsTab.Location = new Point(3, 3);
            itemsTab.Margin = new Padding(3, 4, 3, 4);
            itemsTab.Name = "itemsTab";
            itemsTab.Size = new Size(1110, 537);
            itemsTab.TabIndex = 0;
            // 
            // CustomersTabPage
            // 
            CustomersTabPage.Controls.Add(customersTab);
            CustomersTabPage.Location = new Point(4, 24);
            CustomersTabPage.Name = "CustomersTabPage";
            CustomersTabPage.Padding = new Padding(3);
            CustomersTabPage.Size = new Size(192, 72);
            CustomersTabPage.TabIndex = 1;
            CustomersTabPage.Text = "Customers";
            CustomersTabPage.UseVisualStyleBackColor = true;
            // 
            // customersTab
            // 
            customersTab.Dock = DockStyle.Fill;
            customersTab.Location = new Point(3, 3);
            customersTab.Margin = new Padding(3, 4, 3, 4);
            customersTab.Name = "customersTab";
            customersTab.Size = new Size(186, 66);
            customersTab.TabIndex = 0;
            // 
            // CartsTabPage
            // 
            CartsTabPage.Controls.Add(cartsTab);
            CartsTabPage.Location = new Point(4, 24);
            CartsTabPage.Name = "CartsTabPage";
            CartsTabPage.Size = new Size(192, 72);
            CartsTabPage.TabIndex = 2;
            CartsTabPage.Text = "Carts";
            CartsTabPage.UseVisualStyleBackColor = true;
            // 
            // cartsTab
            // 
            cartsTab.Dock = DockStyle.Fill;
            cartsTab.Location = new Point(0, 0);
            cartsTab.Margin = new Padding(3, 4, 3, 4);
            cartsTab.Name = "cartsTab";
            cartsTab.Size = new Size(192, 72);
            cartsTab.TabIndex = 0;
            // 
            // OrdersTabPage
            // 
            OrdersTabPage.Controls.Add(OrdersTab);
            OrdersTabPage.Location = new Point(4, 24);
            OrdersTabPage.Margin = new Padding(3, 2, 3, 2);
            OrdersTabPage.Name = "OrdersTabPage";
            OrdersTabPage.Size = new Size(192, 72);
            OrdersTabPage.TabIndex = 3;
            OrdersTabPage.Text = "Orders";
            OrdersTabPage.UseVisualStyleBackColor = true;
            // 
            // OrdersTab
            // 
            OrdersTab.Dock = DockStyle.Fill;
            OrdersTab.Location = new Point(0, 0);
            OrdersTab.Margin = new Padding(3, 2, 3, 2);
            OrdersTab.MinimumSize = new Size(1050, 525);
            OrdersTab.Name = "OrdersTab";
            OrdersTab.SelectedOrder = null;
            OrdersTab.Size = new Size(1050, 525);
            OrdersTab.TabIndex = 0;
            // 
            // PriorityOrderTabPage
            // 
            PriorityOrderTabPage.Controls.Add(priorityOrderTab1);
            PriorityOrderTabPage.Location = new Point(4, 24);
            PriorityOrderTabPage.Name = "PriorityOrderTabPage";
            PriorityOrderTabPage.Size = new Size(1116, 543);
            PriorityOrderTabPage.TabIndex = 4;
            PriorityOrderTabPage.Text = "PriorityOrder";
            PriorityOrderTabPage.UseVisualStyleBackColor = true;
            // 
            // priorityOrderTab1
            // 
            address1.Apartment = "";
            address1.Building = "";
            address1.City = "";
            address1.Country = "";
            address1.Index = 0;
            address1.Street = "";
            priorityOrder1.DeliveryAddress = address1;
            priorityOrder1.DeliveryDate = new DateTime(2026, 1, 2, 1, 2, 33, 219);
            priorityOrder1.DeliveryTime = "15:00 – 17:00";
            priorityOrder1.Status = Model.OrderStatus.New;
            priorityOrderTab1.CurrentOrder = priorityOrder1;
            priorityOrderTab1.Dock = DockStyle.Fill;
            priorityOrderTab1.Location = new Point(0, 0);
            priorityOrderTab1.Name = "priorityOrderTab1";
            priorityOrderTab1.Size = new Size(1116, 543);
            priorityOrderTab1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1124, 571);
            Controls.Add(MainTabControl);
            MinimumSize = new Size(1140, 610);
            Name = "MainForm";
            Text = "Object Oriented Practices";
            FormClosing += SaveData;
            Load += MainForm_Load;
            MainTabControl.ResumeLayout(false);
            ItemsTabPage.ResumeLayout(false);
            CustomersTabPage.ResumeLayout(false);
            CartsTabPage.ResumeLayout(false);
            OrdersTabPage.ResumeLayout(false);
            PriorityOrderTabPage.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl MainTabControl;
        private TabPage CustomersTabPage;
        private TabPage ItemsTabPage;
        private View.Tabs.CustomersTab customersTab;
        private View.Tabs.ItemsTab itemsTab;
        private TabPage CartsTabPage;
        private View.Tabs.CartsTab cartsTab;
        private TabPage OrdersTabPage;
        private View.Tabs.OrdersTab OrdersTab;
        private TabPage PriorityOrderTabPage;
        private View.Tabs.PriorityOrderTab priorityOrderTab1;
    }
}
