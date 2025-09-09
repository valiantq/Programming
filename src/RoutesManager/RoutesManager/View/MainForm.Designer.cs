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
            MainPanel = new TableLayoutPanel();
            SelectedRouteGroupBox = new GroupBox();
            RouteEditor = new RoutesManager.View.Panels.RouteEditor();
            RoutesListBox = new ListBox();
            ListControlPanel = new Panel();
            ClearButton = new Button();
            RemoveButton = new Button();
            AddButton = new Button();
            MainPanel.SuspendLayout();
            SelectedRouteGroupBox.SuspendLayout();
            ListControlPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 5;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 11F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 11F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 11F));
            MainPanel.Controls.Add(SelectedRouteGroupBox, 3, 1);
            MainPanel.Controls.Add(RoutesListBox, 1, 1);
            MainPanel.Controls.Add(ListControlPanel, 1, 2);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Margin = new Padding(3, 4, 3, 4);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 3;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 13F));
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 107F));
            MainPanel.Size = new Size(1125, 615);
            MainPanel.TabIndex = 0;
            // 
            // SelectedRouteGroupBox
            // 
            SelectedRouteGroupBox.Controls.Add(RouteEditor);
            SelectedRouteGroupBox.Dock = DockStyle.Fill;
            SelectedRouteGroupBox.Location = new Point(461, 16);
            SelectedRouteGroupBox.Name = "SelectedRouteGroupBox";
            SelectedRouteGroupBox.Size = new Size(649, 489);
            SelectedRouteGroupBox.TabIndex = 9;
            SelectedRouteGroupBox.TabStop = false;
            SelectedRouteGroupBox.Text = "Selected Route";
            // 
            // RouteEditor
            // 
            RouteEditor.BackColor = SystemColors.Window;
            RouteEditor.Location = new Point(7, 28);
            RouteEditor.Margin = new Padding(3, 5, 3, 5);
            RouteEditor.Name = "RouteEditor";
            RouteEditor.RouteCopy = null;
            RouteEditor.Size = new Size(611, 373);
            RouteEditor.TabIndex = 0;
            // 
            // RoutesListBox
            // 
            RoutesListBox.Dock = DockStyle.Fill;
            RoutesListBox.FormattingEnabled = true;
            RoutesListBox.Location = new Point(14, 16);
            RoutesListBox.Name = "RoutesListBox";
            RoutesListBox.Size = new Size(430, 489);
            RoutesListBox.TabIndex = 5;
            RoutesListBox.SelectedIndexChanged += RoutesListBox_SelectedIndexChanged;
            // 
            // ListControlPanel
            // 
            ListControlPanel.Controls.Add(ClearButton);
            ListControlPanel.Controls.Add(RemoveButton);
            ListControlPanel.Controls.Add(AddButton);
            ListControlPanel.Dock = DockStyle.Fill;
            ListControlPanel.Location = new Point(14, 512);
            ListControlPanel.Margin = new Padding(3, 4, 3, 4);
            ListControlPanel.Name = "ListControlPanel";
            ListControlPanel.Size = new Size(430, 99);
            ListControlPanel.TabIndex = 10;
            // 
            // ClearButton
            // 
            ClearButton.BackColor = Color.LightCoral;
            ClearButton.Location = new Point(262, 31);
            ClearButton.Margin = new Padding(3, 4, 3, 4);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(89, 37);
            ClearButton.TabIndex = 9;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = false;
            ClearButton.Click += ClearRoutesList;
            // 
            // RemoveButton
            // 
            RemoveButton.Location = new Point(154, 31);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(89, 37);
            RemoveButton.TabIndex = 8;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveSelectedRoute;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(35, 31);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(89, 37);
            AddButton.TabIndex = 6;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddRandomRoute;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1125, 615);
            Controls.Add(MainPanel);
            Name = "MainForm";
            Text = "Routes InfoSystem";
            FormClosing += MainForm_Closing;
            Load += MainForm_Load;
            MainPanel.ResumeLayout(false);
            SelectedRouteGroupBox.ResumeLayout(false);
            ListControlPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox textBox3;
        private Label label2;
        private TextBox textBox5;
        private TableLayoutPanel MainPanel;
        private GroupBox SelectedRouteGroupBox;
        private Button RemoveButton;
        private Button AddButton;
        private Panel ListControlPanel;
        private Button ClearButton;
        private Panels.RouteEditor RouteEditor;
        private ListBox RoutesListBox;
    }
}
