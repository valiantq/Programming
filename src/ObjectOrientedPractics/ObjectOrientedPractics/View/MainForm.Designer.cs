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
            MainTabControl = new TabControl();
            ItemsTabPage = new TabPage();
            itemsTab = new ObjectOrientedPractices.View.Tabs.ItemsTab();
            CustomersTabPage = new TabPage();
            customersTab = new ObjectOrientedPractices.View.Tabs.CustomersTab();
            CartsTabPage = new TabPage();
            cartsTab = new ObjectOrientedPractices.View.Tabs.CartsTab();
            OrdersTabPage = new TabPage();
            OrdersTab = new ObjectOrientedPractices.View.Tabs.OrdersTab();
            MainTabControl.SuspendLayout();
            ItemsTabPage.SuspendLayout();
            CustomersTabPage.SuspendLayout();
            CartsTabPage.SuspendLayout();
            OrdersTabPage.SuspendLayout();
            SuspendLayout();
            // 
            // MainTabControl
            // 
            MainTabControl.Controls.Add(ItemsTabPage);
            MainTabControl.Controls.Add(CustomersTabPage);
            MainTabControl.Controls.Add(CartsTabPage);
            MainTabControl.Controls.Add(OrdersTabPage);
            MainTabControl.Dock = DockStyle.Fill;
            MainTabControl.Location = new Point(0, 0);
            MainTabControl.Margin = new Padding(3, 4, 3, 4);
            MainTabControl.Name = "MainTabControl";
            MainTabControl.SelectedIndex = 0;
            MainTabControl.Size = new Size(1285, 761);
            MainTabControl.TabIndex = 0;
            MainTabControl.SelectedIndexChanged += MainTabControl_SelectedIndexChanged;
            // 
            // ItemsTabPage
            // 
            ItemsTabPage.Controls.Add(itemsTab);
            ItemsTabPage.Location = new Point(4, 29);
            ItemsTabPage.Margin = new Padding(3, 4, 3, 4);
            ItemsTabPage.Name = "ItemsTabPage";
            ItemsTabPage.Padding = new Padding(3, 4, 3, 4);
            ItemsTabPage.Size = new Size(1277, 728);
            ItemsTabPage.TabIndex = 0;
            ItemsTabPage.Text = "Items";
            ItemsTabPage.UseVisualStyleBackColor = true;
            // 
            // itemsTab
            // 
            itemsTab.Dock = DockStyle.Fill;
            itemsTab.Location = new Point(3, 4);
            itemsTab.Margin = new Padding(3, 5, 3, 5);
            itemsTab.Name = "itemsTab";
            itemsTab.Size = new Size(1271, 720);
            itemsTab.TabIndex = 0;
            // 
            // CustomersTabPage
            // 
            CustomersTabPage.Controls.Add(customersTab);
            CustomersTabPage.Location = new Point(4, 29);
            CustomersTabPage.Margin = new Padding(3, 4, 3, 4);
            CustomersTabPage.Name = "CustomersTabPage";
            CustomersTabPage.Padding = new Padding(3, 4, 3, 4);
            CustomersTabPage.Size = new Size(1277, 728);
            CustomersTabPage.TabIndex = 1;
            CustomersTabPage.Text = "Customers";
            CustomersTabPage.UseVisualStyleBackColor = true;
            // 
            // customersTab
            // 
            customersTab.Dock = DockStyle.Fill;
            customersTab.Location = new Point(3, 4);
            customersTab.Margin = new Padding(3, 5, 3, 5);
            customersTab.Name = "customersTab";
            customersTab.Size = new Size(1271, 720);
            customersTab.TabIndex = 0;
            // 
            // CartsTabPage
            // 
            CartsTabPage.Controls.Add(cartsTab);
            CartsTabPage.Location = new Point(4, 29);
            CartsTabPage.Margin = new Padding(3, 4, 3, 4);
            CartsTabPage.Name = "CartsTabPage";
            CartsTabPage.Size = new Size(1277, 728);
            CartsTabPage.TabIndex = 2;
            CartsTabPage.Text = "Carts";
            CartsTabPage.UseVisualStyleBackColor = true;
            // 
            // cartsTab
            // 
            cartsTab.Dock = DockStyle.Fill;
            cartsTab.Location = new Point(0, 0);
            cartsTab.Margin = new Padding(3, 5, 3, 5);
            cartsTab.Name = "cartsTab";
            cartsTab.Size = new Size(1277, 728);
            cartsTab.TabIndex = 0;
            // 
            // OrdersTabPage
            // 
            OrdersTabPage.Controls.Add(OrdersTab);
            OrdersTabPage.Location = new Point(4, 29);
            OrdersTabPage.Name = "OrdersTabPage";
            OrdersTabPage.Size = new Size(1277, 728);
            OrdersTabPage.TabIndex = 3;
            OrdersTabPage.Text = "Orders";
            OrdersTabPage.UseVisualStyleBackColor = true;
            // 
            // OrdersTab
            // 
            OrdersTab.Dock = DockStyle.Fill;
            OrdersTab.Location = new Point(0, 0);
            OrdersTab.MinimumSize = new Size(1200, 700);
            OrdersTab.Name = "OrdersTab";
            OrdersTab.SelectedOrder = null;
            OrdersTab.Size = new Size(1277, 728);
            OrdersTab.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1285, 761);
            Controls.Add(MainTabControl);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1300, 798);
            Name = "MainForm";
            Text = "Object Oriented Practices";
            FormClosing += SaveData;
            Load += MainForm_Load;
            MainTabControl.ResumeLayout(false);
            ItemsTabPage.ResumeLayout(false);
            CustomersTabPage.ResumeLayout(false);
            CartsTabPage.ResumeLayout(false);
            OrdersTabPage.ResumeLayout(false);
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
        private View.Tabs.PriorityOrderTab priorityOrderTab1;
    }
}
