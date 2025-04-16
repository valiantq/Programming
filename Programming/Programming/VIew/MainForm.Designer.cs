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
            SeasonHandleGroupBox = new GroupBox();
            seasonHandleControl1 = new Programming.View.Panels.SeasonHandleControl();
            WeeklyParsingGroupBox = new GroupBox();
            weeklyParsingControl1 = new Programming.View.Panels.WeeklyParsingControl();
            EnumElementsGroupBox = new GroupBox();
            enumsListControl1 = new Programming.View.Panels.EnumsListControl();
            TabControl = new TabControl();
            RectanglesPage.SuspendLayout();
            ClassesPage.SuspendLayout();
            RectanglesGroupBox.SuspendLayout();
            FilmsGroupBox.SuspendLayout();
            EnumsPage.SuspendLayout();
            SeasonHandleGroupBox.SuspendLayout();
            WeeklyParsingGroupBox.SuspendLayout();
            EnumElementsGroupBox.SuspendLayout();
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
            ClassesPage.BackColor = SystemColors.Control;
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
            EnumsPage.BackColor = SystemColors.Control;
            EnumsPage.Controls.Add(SeasonHandleGroupBox);
            EnumsPage.Controls.Add(WeeklyParsingGroupBox);
            EnumsPage.Controls.Add(EnumElementsGroupBox);
            EnumsPage.Location = new Point(4, 24);
            EnumsPage.Name = "EnumsPage";
            EnumsPage.Padding = new Padding(7, 3, 7, 7);
            EnumsPage.Size = new Size(976, 533);
            EnumsPage.TabIndex = 0;
            EnumsPage.Text = "Enums";
            // 
            // SeasonHandleGroupBox
            // 
            SeasonHandleGroupBox.BackColor = SystemColors.Control;
            SeasonHandleGroupBox.Controls.Add(seasonHandleControl1);
            SeasonHandleGroupBox.Dock = DockStyle.Right;
            SeasonHandleGroupBox.Location = new Point(465, 380);
            SeasonHandleGroupBox.Margin = new Padding(5);
            SeasonHandleGroupBox.Name = "SeasonHandleGroupBox";
            SeasonHandleGroupBox.Size = new Size(504, 146);
            SeasonHandleGroupBox.TabIndex = 6;
            SeasonHandleGroupBox.TabStop = false;
            SeasonHandleGroupBox.Text = "Season Handle";
            // 
            // seasonHandleControl1
            // 
            seasonHandleControl1.Dock = DockStyle.Fill;
            seasonHandleControl1.Location = new Point(3, 19);
            seasonHandleControl1.Name = "seasonHandleControl1";
            seasonHandleControl1.Size = new Size(498, 124);
            seasonHandleControl1.TabIndex = 0;
            // 
            // WeeklyParsingGroupBox
            // 
            WeeklyParsingGroupBox.BackColor = SystemColors.Control;
            WeeklyParsingGroupBox.Controls.Add(weeklyParsingControl1);
            WeeklyParsingGroupBox.Dock = DockStyle.Left;
            WeeklyParsingGroupBox.Location = new Point(7, 380);
            WeeklyParsingGroupBox.Margin = new Padding(5);
            WeeklyParsingGroupBox.Name = "WeeklyParsingGroupBox";
            WeeklyParsingGroupBox.Size = new Size(448, 146);
            WeeklyParsingGroupBox.TabIndex = 5;
            WeeklyParsingGroupBox.TabStop = false;
            WeeklyParsingGroupBox.Text = "Weekly Parsing";
            // 
            // weeklyParsingControl1
            // 
            weeklyParsingControl1.Dock = DockStyle.Fill;
            weeklyParsingControl1.Location = new Point(3, 19);
            weeklyParsingControl1.Name = "weeklyParsingControl1";
            weeklyParsingControl1.Size = new Size(442, 124);
            weeklyParsingControl1.TabIndex = 0;
            // 
            // EnumElementsGroupBox
            // 
            EnumElementsGroupBox.BackColor = SystemColors.Control;
            EnumElementsGroupBox.Controls.Add(enumsListControl1);
            EnumElementsGroupBox.Dock = DockStyle.Top;
            EnumElementsGroupBox.Location = new Point(7, 3);
            EnumElementsGroupBox.Margin = new Padding(5);
            EnumElementsGroupBox.Name = "EnumElementsGroupBox";
            EnumElementsGroupBox.Size = new Size(962, 377);
            EnumElementsGroupBox.TabIndex = 4;
            EnumElementsGroupBox.TabStop = false;
            EnumElementsGroupBox.Text = "Enumerations";
            // 
            // enumsListControl1
            // 
            enumsListControl1.Dock = DockStyle.Fill;
            enumsListControl1.Location = new Point(3, 19);
            enumsListControl1.Name = "enumsListControl1";
            enumsListControl1.Size = new Size(956, 355);
            enumsListControl1.TabIndex = 0;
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
            SeasonHandleGroupBox.ResumeLayout(false);
            WeeklyParsingGroupBox.ResumeLayout(false);
            EnumElementsGroupBox.ResumeLayout(false);
            TabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage RectanglesPage;
        private TabPage ClassesPage;
        private GroupBox FilmsGroupBox;
        private GroupBox SeasonHandleGroupBox;
        private GroupBox WeeklyParsingGroupBox;
        private GroupBox EnumElementsGroupBox;
        private TabControl TabControl;
        private View.RectanglesCollisionControl rectanglesCollisionPageControl;
        private View.Panels.RectanglesControl rectanglesControl1;
        private View.Panels.FilmsControl filmsControl1;
        public TabPage EnumsPage;
        private View.Panels.WeeklyParsingControl weeklyParsingControl1;
        private View.Panels.EnumsListControl enumsListControl1;
        private View.Panels.SeasonHandleControl seasonHandleControl1;
        private GroupBox RectanglesGroupBox;
    }
}
