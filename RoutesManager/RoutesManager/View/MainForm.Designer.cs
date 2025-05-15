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
            routeInfoControl1 = new RoutesManager.View.Panels.RouteInfoControl();
            RoutesListBox = new ListBox();
            panel1 = new Panel();
            RemoveRouteButton = new Button();
            ChangeRouteButton = new Button();
            AddRouteButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            SelectedRouteGroupBox.SuspendLayout();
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
            tableLayoutPanel1.Size = new Size(859, 415);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // SelectedRouteGroupBox
            // 
            SelectedRouteGroupBox.Controls.Add(routeInfoControl1);
            SelectedRouteGroupBox.Dock = DockStyle.Fill;
            SelectedRouteGroupBox.Location = new Point(354, 12);
            SelectedRouteGroupBox.Margin = new Padding(3, 2, 3, 2);
            SelectedRouteGroupBox.Name = "SelectedRouteGroupBox";
            SelectedRouteGroupBox.Padding = new Padding(3, 2, 3, 2);
            SelectedRouteGroupBox.Size = new Size(491, 321);
            SelectedRouteGroupBox.TabIndex = 9;
            SelectedRouteGroupBox.TabStop = false;
            SelectedRouteGroupBox.Text = "Selected Route";
            // 
            // routeInfoControl1
            // 
            routeInfoControl1.BackColor = SystemColors.Control;
            routeInfoControl1.Location = new Point(96, 44);
            routeInfoControl1.Name = "routeInfoControl1";
            routeInfoControl1.Size = new Size(312, 220);
            routeInfoControl1.TabIndex = 0;
            // 
            // RoutesListBox
            // 
            RoutesListBox.Dock = DockStyle.Fill;
            RoutesListBox.FormattingEnabled = true;
            RoutesListBox.Location = new Point(13, 12);
            RoutesListBox.Margin = new Padding(3, 2, 3, 2);
            RoutesListBox.Name = "RoutesListBox";
            RoutesListBox.Size = new Size(325, 321);
            RoutesListBox.TabIndex = 5;
            RoutesListBox.SelectedIndexChanged += SelectedRouteChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(RemoveRouteButton);
            panel1.Controls.Add(ChangeRouteButton);
            panel1.Controls.Add(AddRouteButton);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(13, 338);
            panel1.Name = "panel1";
            panel1.Size = new Size(325, 74);
            panel1.TabIndex = 10;
            // 
            // RemoveRouteButton
            // 
            RemoveRouteButton.Location = new Point(211, 23);
            RemoveRouteButton.Margin = new Padding(3, 2, 3, 2);
            RemoveRouteButton.Name = "RemoveRouteButton";
            RemoveRouteButton.Size = new Size(78, 28);
            RemoveRouteButton.TabIndex = 8;
            RemoveRouteButton.Text = "Remove";
            RemoveRouteButton.UseVisualStyleBackColor = true;
            RemoveRouteButton.Click += RemoveSelectedRoute;
            // 
            // ChangeRouteButton
            // 
            ChangeRouteButton.Location = new Point(118, 23);
            ChangeRouteButton.Margin = new Padding(3, 2, 3, 2);
            ChangeRouteButton.Name = "ChangeRouteButton";
            ChangeRouteButton.Size = new Size(78, 28);
            ChangeRouteButton.TabIndex = 7;
            ChangeRouteButton.Text = "Change";
            ChangeRouteButton.UseVisualStyleBackColor = true;
            // 
            // AddRouteButton
            // 
            AddRouteButton.Location = new Point(25, 23);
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
            ClientSize = new Size(859, 415);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Routes InfoSystem";
            Load += MainForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            SelectedRouteGroupBox.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox textBox3;
        private Label label2;
        private TextBox textBox5;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox SelectedRouteGroupBox;
        private Panels.RouteInfoControl routeInfoControl1;
        private Button RemoveRouteButton;
        private Button ChangeRouteButton;
        private ListBox RoutesListBox;
        private Button AddRouteButton;
        private Panel panel1;
    }
}
