namespace RoutesManager.View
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
            tableLayoutPanel1 = new TableLayoutPanel();
            SelectedRouteGroupBox = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            RouteInfoControl = new RoutesManager.View.Panels.RouteInfoControl();
            RoutesListBox = new ListBox();
            panel1 = new Panel();
            ClearRoutesListButton = new Button();
            RemoveRouteButton = new Button();
            AddRouteButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            SelectedRouteGroupBox.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.Controls.Add(SelectedRouteGroupBox, 3, 1);
            tableLayoutPanel1.Controls.Add(RoutesListBox, 1, 1);
            tableLayoutPanel1.Controls.Add(panel1, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.Size = new Size(915, 413);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // SelectedRouteGroupBox
            // 
            SelectedRouteGroupBox.Controls.Add(tableLayoutPanel2);
            SelectedRouteGroupBox.Dock = DockStyle.Fill;
            SelectedRouteGroupBox.Location = new Point(377, 12);
            SelectedRouteGroupBox.Margin = new Padding(3, 2, 3, 2);
            SelectedRouteGroupBox.Name = "SelectedRouteGroupBox";
            SelectedRouteGroupBox.Padding = new Padding(3, 2, 3, 2);
            SelectedRouteGroupBox.Size = new Size(525, 319);
            SelectedRouteGroupBox.TabIndex = 9;
            SelectedRouteGroupBox.TabStop = false;
            SelectedRouteGroupBox.Text = "Selected Route";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 480F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(RouteInfoControl, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 18);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(519, 299);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // RouteInfoControl
            // 
            RouteInfoControl.BackColor = SystemColors.Window;
            RouteInfoControl.Location = new Point(22, 67);
            RouteInfoControl.Name = "RouteInfoControl";
            RouteInfoControl.SelectedRoute = null;
            RouteInfoControl.Size = new Size(474, 164);
            RouteInfoControl.TabIndex = 0;
            // 
            // RoutesListBox
            // 
            RoutesListBox.Dock = DockStyle.Fill;
            RoutesListBox.FormattingEnabled = true;
            RoutesListBox.Location = new Point(13, 12);
            RoutesListBox.Margin = new Padding(3, 2, 3, 2);
            RoutesListBox.Name = "RoutesListBox";
            RoutesListBox.Size = new Size(348, 319);
            RoutesListBox.TabIndex = 5;
            RoutesListBox.SelectedIndexChanged += RoutesListBox_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(ClearRoutesListButton);
            panel1.Controls.Add(RemoveRouteButton);
            panel1.Controls.Add(AddRouteButton);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(13, 336);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 74);
            panel1.TabIndex = 10;
            // 
            // ClearRoutesListButton
            // 
            ClearRoutesListButton.BackColor = Color.LightCoral;
            ClearRoutesListButton.Location = new Point(229, 23);
            ClearRoutesListButton.Name = "ClearRoutesListButton";
            ClearRoutesListButton.Size = new Size(78, 28);
            ClearRoutesListButton.TabIndex = 9;
            ClearRoutesListButton.Text = "Clear";
            ClearRoutesListButton.UseVisualStyleBackColor = false;
            ClearRoutesListButton.Click += ClearRoutesList;
            // 
            // RemoveRouteButton
            // 
            RemoveRouteButton.Location = new Point(135, 23);
            RemoveRouteButton.Margin = new Padding(3, 2, 3, 2);
            RemoveRouteButton.Name = "RemoveRouteButton";
            RemoveRouteButton.Size = new Size(78, 28);
            RemoveRouteButton.TabIndex = 8;
            RemoveRouteButton.Text = "Remove";
            RemoveRouteButton.UseVisualStyleBackColor = true;
            RemoveRouteButton.Click += RemoveSelectedRoute;
            // 
            // AddRouteButton
            // 
            AddRouteButton.Location = new Point(31, 23);
            AddRouteButton.Margin = new Padding(3, 2, 3, 2);
            AddRouteButton.Name = "AddRouteButton";
            AddRouteButton.Size = new Size(78, 28);
            AddRouteButton.TabIndex = 6;
            AddRouteButton.Text = "Add";
            AddRouteButton.UseVisualStyleBackColor = true;
            AddRouteButton.Click += AddRandomRoute;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(915, 413);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Routes InfoSystem";
            tableLayoutPanel1.ResumeLayout(false);
            SelectedRouteGroupBox.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox textBox3;
        private Label label2;
        private TextBox textBox5;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox SelectedRouteGroupBox;
        private Button RemoveRouteButton;
        private ListBox RoutesListBox;
        private Button AddRouteButton;
        private Panel panel1;
        private Button ClearRoutesListButton;
        private TableLayoutPanel tableLayoutPanel2;
        private Panels.RouteInfoControl RouteInfoControl;
    }
}
