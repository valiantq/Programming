namespace Programming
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
            RectanglesPage = new TabPage();
            rectanglesCollisionPageControl = new Programming.View.RectanglesCollisionControl();
            ClassesPage = new TabPage();
            RectanglesGroupBox = new GroupBox();
            rectanglesControl1 = new Programming.View.Panels.RectanglesControl();
            FilmsGroupBox = new GroupBox();
            filmsControl1 = new Programming.View.Panels.FilmsControl();
            EnumsPage = new TabPage();
            EnumsPageLayoutPanel = new TableLayoutPanel();
            SeasonHandleGroupBox = new GroupBox();
            seasonHandleControl = new Programming.View.Panels.SeasonHandleControl();
            WeekdayParsingGroupBox = new GroupBox();
            weeklyParsingControl = new Programming.View.Panels.WeeklyParsingControl();
            EnumsListGroupBox = new GroupBox();
            enumsListControl = new Programming.View.Panels.EnumsListControl();
            TabControl = new TabControl();
            RectanglesPage.SuspendLayout();
            ClassesPage.SuspendLayout();
            RectanglesGroupBox.SuspendLayout();
            FilmsGroupBox.SuspendLayout();
            EnumsPage.SuspendLayout();
            EnumsPageLayoutPanel.SuspendLayout();
            SeasonHandleGroupBox.SuspendLayout();
            WeekdayParsingGroupBox.SuspendLayout();
            EnumsListGroupBox.SuspendLayout();
            TabControl.SuspendLayout();
            SuspendLayout();
            // 
            // RectanglesPage
            // 
            RectanglesPage.BackColor = Color.White;
            RectanglesPage.Controls.Add(rectanglesCollisionPageControl);
            RectanglesPage.Location = new Point(4, 24);
            RectanglesPage.Name = "RectanglesPage";
            RectanglesPage.Size = new Size(976, 533);
            RectanglesPage.TabIndex = 2;
            RectanglesPage.Text = "Rectangles";
            // 
            // rectanglesCollisionPageControl
            // 
            rectanglesCollisionPageControl.Dock = DockStyle.Fill;
            rectanglesCollisionPageControl.Location = new Point(0, 0);
            rectanglesCollisionPageControl.Margin = new Padding(3, 4, 3, 4);
            rectanglesCollisionPageControl.Name = "rectanglesCollisionPageControl";
            rectanglesCollisionPageControl.Size = new Size(976, 533);
            rectanglesCollisionPageControl.TabIndex = 0;
            // 
            // ClassesPage
            // 
            ClassesPage.BackColor = Color.White;
            ClassesPage.Controls.Add(RectanglesGroupBox);
            ClassesPage.Controls.Add(FilmsGroupBox);
            ClassesPage.Location = new Point(4, 24);
            ClassesPage.Name = "ClassesPage";
            ClassesPage.Padding = new Padding(7, 3, 7, 7);
            ClassesPage.Size = new Size(976, 533);
            ClassesPage.TabIndex = 1;
            ClassesPage.Text = "Classes";
            // 
            // RectanglesGroupBox
            // 
            RectanglesGroupBox.Controls.Add(rectanglesControl1);
            RectanglesGroupBox.Location = new Point(10, 5);
            RectanglesGroupBox.Margin = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Name = "RectanglesGroupBox";
            RectanglesGroupBox.Size = new Size(475, 343);
            RectanglesGroupBox.TabIndex = 3;
            RectanglesGroupBox.TabStop = false;
            RectanglesGroupBox.Text = "Rectangles";
            // 
            // rectanglesControl1
            // 
            rectanglesControl1.Dock = DockStyle.Fill;
            rectanglesControl1.Location = new Point(3, 19);
            rectanglesControl1.Margin = new Padding(3, 2, 3, 2);
            rectanglesControl1.Name = "rectanglesControl1";
            rectanglesControl1.Size = new Size(469, 321);
            rectanglesControl1.TabIndex = 2;
            // 
            // FilmsGroupBox
            // 
            FilmsGroupBox.Controls.Add(filmsControl1);
            FilmsGroupBox.Location = new Point(488, 5);
            FilmsGroupBox.Margin = new Padding(3, 2, 3, 2);
            FilmsGroupBox.Name = "FilmsGroupBox";
            FilmsGroupBox.Padding = new Padding(3, 2, 3, 2);
            FilmsGroupBox.Size = new Size(478, 343);
            FilmsGroupBox.TabIndex = 1;
            FilmsGroupBox.TabStop = false;
            FilmsGroupBox.Text = "Films";
            // 
            // filmsControl1
            // 
            filmsControl1.Dock = DockStyle.Fill;
            filmsControl1.Location = new Point(3, 18);
            filmsControl1.Name = "filmsControl1";
            filmsControl1.Size = new Size(472, 323);
            filmsControl1.TabIndex = 0;
            // 
            // EnumsPage
            // 
            EnumsPage.BackColor = Color.White;
            EnumsPage.Controls.Add(EnumsPageLayoutPanel);
            EnumsPage.Location = new Point(4, 24);
            EnumsPage.Name = "EnumsPage";
            EnumsPage.Padding = new Padding(7, 3, 7, 7);
            EnumsPage.Size = new Size(976, 533);
            EnumsPage.TabIndex = 0;
            EnumsPage.Text = "Enums";
            // 
            // EnumsPageLayoutPanel
            // 
            EnumsPageLayoutPanel.ColumnCount = 2;
            EnumsPageLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            EnumsPageLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            EnumsPageLayoutPanel.Controls.Add(SeasonHandleGroupBox, 0, 0);
            EnumsPageLayoutPanel.Controls.Add(WeekdayParsingGroupBox, 1, 0);
            EnumsPageLayoutPanel.Controls.Add(EnumsListGroupBox, 0, 0);
            EnumsPageLayoutPanel.Dock = DockStyle.Fill;
            EnumsPageLayoutPanel.Location = new Point(7, 3);
            EnumsPageLayoutPanel.Margin = new Padding(0);
            EnumsPageLayoutPanel.Name = "EnumsPageLayoutPanel";
            EnumsPageLayoutPanel.RowCount = 2;
            EnumsPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            EnumsPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            EnumsPageLayoutPanel.Size = new Size(962, 523);
            EnumsPageLayoutPanel.TabIndex = 0;
            // 
            // SeasonHandleGroupBox
            // 
            SeasonHandleGroupBox.Controls.Add(seasonHandleControl);
            SeasonHandleGroupBox.Dock = DockStyle.Fill;
            SeasonHandleGroupBox.Location = new Point(3, 369);
            SeasonHandleGroupBox.Margin = new Padding(3, 3, 4, 3);
            SeasonHandleGroupBox.Name = "SeasonHandleGroupBox";
            SeasonHandleGroupBox.Size = new Size(474, 151);
            SeasonHandleGroupBox.TabIndex = 8;
            SeasonHandleGroupBox.TabStop = false;
            SeasonHandleGroupBox.Text = "Season Handle";
            // 
            // seasonHandleControl
            // 
            seasonHandleControl.Dock = DockStyle.Fill;
            seasonHandleControl.Location = new Point(3, 19);
            seasonHandleControl.Name = "seasonHandleControl";
            seasonHandleControl.Size = new Size(468, 129);
            seasonHandleControl.TabIndex = 0;
            // 
            // WeekdayParsingGroupBox
            // 
            WeekdayParsingGroupBox.Controls.Add(weeklyParsingControl);
            WeekdayParsingGroupBox.Dock = DockStyle.Fill;
            WeekdayParsingGroupBox.Location = new Point(485, 369);
            WeekdayParsingGroupBox.Margin = new Padding(4, 3, 3, 3);
            WeekdayParsingGroupBox.Name = "WeekdayParsingGroupBox";
            WeekdayParsingGroupBox.Size = new Size(474, 151);
            WeekdayParsingGroupBox.TabIndex = 7;
            WeekdayParsingGroupBox.TabStop = false;
            WeekdayParsingGroupBox.Text = "Weekday Parsing";
            // 
            // weeklyParsingControl
            // 
            weeklyParsingControl.Dock = DockStyle.Fill;
            weeklyParsingControl.Location = new Point(3, 19);
            weeklyParsingControl.Name = "weeklyParsingControl";
            weeklyParsingControl.Size = new Size(468, 129);
            weeklyParsingControl.TabIndex = 0;
            // 
            // EnumsListGroupBox
            // 
            EnumsPageLayoutPanel.SetColumnSpan(EnumsListGroupBox, 2);
            EnumsListGroupBox.Controls.Add(enumsListControl);
            EnumsListGroupBox.Dock = DockStyle.Fill;
            EnumsListGroupBox.Location = new Point(3, 3);
            EnumsListGroupBox.Name = "EnumsListGroupBox";
            EnumsListGroupBox.Size = new Size(956, 360);
            EnumsListGroupBox.TabIndex = 6;
            EnumsListGroupBox.TabStop = false;
            EnumsListGroupBox.Text = "Enumerations";
            // 
            // enumsListControl
            // 
            enumsListControl.Dock = DockStyle.Fill;
            enumsListControl.Location = new Point(3, 19);
            enumsListControl.Name = "enumsListControl";
            enumsListControl.Size = new Size(950, 338);
            enumsListControl.TabIndex = 0;
            // 
            // TabControl
            // 
            TabControl.Controls.Add(EnumsPage);
            TabControl.Controls.Add(ClassesPage);
            TabControl.Controls.Add(RectanglesPage);
            TabControl.Dock = DockStyle.Fill;
            TabControl.Location = new Point(0, 0);
            TabControl.Name = "TabControl";
            TabControl.Padding = new Point(0, 0);
            TabControl.SelectedIndex = 0;
            TabControl.Size = new Size(984, 561);
            TabControl.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(984, 561);
            Controls.Add(TabControl);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(645, 596);
            Name = "MainForm";
            Text = "Programming";
            RectanglesPage.ResumeLayout(false);
            ClassesPage.ResumeLayout(false);
            RectanglesGroupBox.ResumeLayout(false);
            FilmsGroupBox.ResumeLayout(false);
            EnumsPage.ResumeLayout(false);
            EnumsPageLayoutPanel.ResumeLayout(false);
            SeasonHandleGroupBox.ResumeLayout(false);
            WeekdayParsingGroupBox.ResumeLayout(false);
            EnumsListGroupBox.ResumeLayout(false);
            TabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage RectanglesPage;
        private TabPage ClassesPage;
        private GroupBox FilmsGroupBox;
        private TabControl TabControl;
        private View.RectanglesCollisionControl rectanglesCollisionPageControl;
        private View.Panels.RectanglesControl rectanglesControl1;
        private View.Panels.FilmsControl filmsControl1;
        public TabPage EnumsPage;
        private View.Panels.EnumsListControl enumsListControl1;
        private GroupBox RectanglesGroupBox;
        private TableLayoutPanel EnumsPageLayoutPanel;
        private GroupBox SeasonHandleGroupBox;
        private GroupBox WeekdayParsingGroupBox;
        private GroupBox EnumsListGroupBox;
        private View.Panels.SeasonHandleControl seasonHandleControl;
        private View.Panels.WeeklyParsingControl weeklyParsingControl;
        private View.Panels.EnumsListControl enumsListControl;
    }
}
