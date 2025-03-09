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
            TabControl = new TabControl();
            EnumsPage = new TabPage();
            SeasonHandleGroupBox = new GroupBox();
            SeasonHandleButton = new Button();
            SeasonHandleLabel = new Label();
            SeasonHandleComboBox = new ComboBox();
            WeeklyParsingGroupBox = new GroupBox();
            WeekdayParsingResultLabel = new Label();
            WeekdayParsingLabel = new Label();
            WeekdayParsingButton = new Button();
            WeekdayParsingTextBox = new TextBox();
            EnumElementsGroupBox = new GroupBox();
            IntValueLabel = new Label();
            EnumsListBox = new ListBox();
            ValuesListBoxLabel = new Label();
            EnumsListBoxLabel = new Label();
            IntValueTextBox = new TextBox();
            ValuesListBox = new ListBox();
            ThemeFixGroupBox = new GroupBox();
            ClassesPage = new TabPage();
            FilmsGroupBox = new GroupBox();
            filmRateLabel = new Label();
            filmRateTextBox = new TextBox();
            findFilmButton = new Button();
            filmReleaseYearLabel = new Label();
            filmDurationLabel = new Label();
            filmTitleLabel = new Label();
            filmReleaseYearTextBox = new TextBox();
            filmDurationTextBox = new TextBox();
            filmTitleTextBox = new TextBox();
            FilmsListBox = new ListBox();
            RectanglesGroupBox = new GroupBox();
            RectCenterLabel = new Label();
            RectCenterTextBox = new TextBox();
            FindRectButton = new Button();
            RectColorLabel = new Label();
            RectHeightTextBox = new TextBox();
            RectWidthTextBox = new TextBox();
            RectListBox = new ListBox();
            RectColorTextBox = new TextBox();
            RectWidthLabel = new Label();
            RectHeightLabel = new Label();
            RectIDTextBox = new TextBox();
            RectIDLabel = new Label();
            TabControl.SuspendLayout();
            EnumsPage.SuspendLayout();
            SeasonHandleGroupBox.SuspendLayout();
            WeeklyParsingGroupBox.SuspendLayout();
            EnumElementsGroupBox.SuspendLayout();
            ClassesPage.SuspendLayout();
            FilmsGroupBox.SuspendLayout();
            RectanglesGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // TabControl
            // 
            TabControl.Controls.Add(EnumsPage);
            TabControl.Controls.Add(ClassesPage);
            TabControl.Dock = DockStyle.Fill;
            TabControl.Location = new Point(0, 0);
            TabControl.Name = "TabControl";
            TabControl.Padding = new Point(0, 0);
            TabControl.SelectedIndex = 0;
            TabControl.Size = new Size(984, 586);
            TabControl.TabIndex = 0;
            // 
            // EnumsPage
            // 
            EnumsPage.BackColor = SystemColors.Control;
            EnumsPage.Controls.Add(SeasonHandleGroupBox);
            EnumsPage.Controls.Add(WeeklyParsingGroupBox);
            EnumsPage.Controls.Add(EnumElementsGroupBox);
            EnumsPage.Controls.Add(ThemeFixGroupBox);
            EnumsPage.Location = new Point(4, 24);
            EnumsPage.Name = "EnumsPage";
            EnumsPage.Padding = new Padding(7, 3, 7, 7);
            EnumsPage.Size = new Size(976, 558);
            EnumsPage.TabIndex = 0;
            EnumsPage.Text = "Enums";
            // 
            // SeasonHandleGroupBox
            // 
            SeasonHandleGroupBox.BackColor = SystemColors.Control;
            SeasonHandleGroupBox.Controls.Add(SeasonHandleButton);
            SeasonHandleGroupBox.Controls.Add(SeasonHandleLabel);
            SeasonHandleGroupBox.Controls.Add(SeasonHandleComboBox);
            SeasonHandleGroupBox.Dock = DockStyle.Right;
            SeasonHandleGroupBox.Location = new Point(465, 380);
            SeasonHandleGroupBox.Margin = new Padding(5);
            SeasonHandleGroupBox.Name = "SeasonHandleGroupBox";
            SeasonHandleGroupBox.Size = new Size(504, 171);
            SeasonHandleGroupBox.TabIndex = 6;
            SeasonHandleGroupBox.TabStop = false;
            SeasonHandleGroupBox.Text = "Season Handle";
            // 
            // SeasonHandleButton
            // 
            SeasonHandleButton.Location = new Point(239, 58);
            SeasonHandleButton.Name = "SeasonHandleButton";
            SeasonHandleButton.Size = new Size(75, 23);
            SeasonHandleButton.TabIndex = 2;
            SeasonHandleButton.Text = "Go!";
            SeasonHandleButton.UseVisualStyleBackColor = true;
            SeasonHandleButton.Click += ChangeSeason;
            // 
            // SeasonHandleLabel
            // 
            SeasonHandleLabel.AutoSize = true;
            SeasonHandleLabel.Location = new Point(30, 40);
            SeasonHandleLabel.Name = "SeasonHandleLabel";
            SeasonHandleLabel.Size = new Size(89, 15);
            SeasonHandleLabel.TabIndex = 1;
            SeasonHandleLabel.Text = "Choose season:";
            // 
            // SeasonHandleComboBox
            // 
            SeasonHandleComboBox.FormattingEnabled = true;
            SeasonHandleComboBox.Location = new Point(30, 58);
            SeasonHandleComboBox.Name = "SeasonHandleComboBox";
            SeasonHandleComboBox.Size = new Size(203, 23);
            SeasonHandleComboBox.TabIndex = 0;
            SeasonHandleComboBox.Text = "Spring";
            // 
            // WeeklyParsingGroupBox
            // 
            WeeklyParsingGroupBox.BackColor = SystemColors.Control;
            WeeklyParsingGroupBox.Controls.Add(WeekdayParsingResultLabel);
            WeeklyParsingGroupBox.Controls.Add(WeekdayParsingLabel);
            WeeklyParsingGroupBox.Controls.Add(WeekdayParsingButton);
            WeeklyParsingGroupBox.Controls.Add(WeekdayParsingTextBox);
            WeeklyParsingGroupBox.Dock = DockStyle.Left;
            WeeklyParsingGroupBox.Location = new Point(7, 380);
            WeeklyParsingGroupBox.Margin = new Padding(5);
            WeeklyParsingGroupBox.Name = "WeeklyParsingGroupBox";
            WeeklyParsingGroupBox.Size = new Size(448, 171);
            WeeklyParsingGroupBox.TabIndex = 5;
            WeeklyParsingGroupBox.TabStop = false;
            WeeklyParsingGroupBox.Text = "Weekly Parsing";
            // 
            // WeekdayParsingResultLabel
            // 
            WeekdayParsingResultLabel.AutoSize = true;
            WeekdayParsingResultLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            WeekdayParsingResultLabel.ForeColor = SystemColors.GrayText;
            WeekdayParsingResultLabel.Location = new Point(18, 97);
            WeekdayParsingResultLabel.Name = "WeekdayParsingResultLabel";
            WeekdayParsingResultLabel.Size = new Size(179, 15);
            WeekdayParsingResultLabel.TabIndex = 3;
            WeekdayParsingResultLabel.Text = "Это день недели (Tuesday = 1)";
            // 
            // WeekdayParsingLabel
            // 
            WeekdayParsingLabel.AutoSize = true;
            WeekdayParsingLabel.Location = new Point(18, 40);
            WeekdayParsingLabel.Name = "WeekdayParsingLabel";
            WeekdayParsingLabel.Size = new Size(125, 15);
            WeekdayParsingLabel.TabIndex = 2;
            WeekdayParsingLabel.Text = "Type value for parsing:";
            // 
            // WeekdayParsingButton
            // 
            WeekdayParsingButton.Location = new Point(301, 57);
            WeekdayParsingButton.Name = "WeekdayParsingButton";
            WeekdayParsingButton.Size = new Size(75, 23);
            WeekdayParsingButton.TabIndex = 1;
            WeekdayParsingButton.Text = "Parse";
            WeekdayParsingButton.UseVisualStyleBackColor = true;
            WeekdayParsingButton.Click += ParseWeekday;
            // 
            // WeekdayParsingTextBox
            // 
            WeekdayParsingTextBox.Location = new Point(18, 58);
            WeekdayParsingTextBox.Name = "WeekdayParsingTextBox";
            WeekdayParsingTextBox.Size = new Size(277, 23);
            WeekdayParsingTextBox.TabIndex = 0;
            WeekdayParsingTextBox.Text = "Tuesday";
            // 
            // EnumElementsGroupBox
            // 
            EnumElementsGroupBox.BackColor = SystemColors.Control;
            EnumElementsGroupBox.Controls.Add(IntValueLabel);
            EnumElementsGroupBox.Controls.Add(EnumsListBox);
            EnumElementsGroupBox.Controls.Add(ValuesListBoxLabel);
            EnumElementsGroupBox.Controls.Add(EnumsListBoxLabel);
            EnumElementsGroupBox.Controls.Add(IntValueTextBox);
            EnumElementsGroupBox.Controls.Add(ValuesListBox);
            EnumElementsGroupBox.Dock = DockStyle.Top;
            EnumElementsGroupBox.Location = new Point(7, 3);
            EnumElementsGroupBox.Margin = new Padding(5);
            EnumElementsGroupBox.Name = "EnumElementsGroupBox";
            EnumElementsGroupBox.Size = new Size(962, 377);
            EnumElementsGroupBox.TabIndex = 4;
            EnumElementsGroupBox.TabStop = false;
            EnumElementsGroupBox.Text = "Enumerations";
            // 
            // IntValueLabel
            // 
            IntValueLabel.AutoSize = true;
            IntValueLabel.Location = new Point(464, 55);
            IntValueLabel.Name = "IntValueLabel";
            IntValueLabel.Size = new Size(55, 15);
            IntValueLabel.TabIndex = 6;
            IntValueLabel.Text = "Int value:";
            // 
            // EnumsListBox
            // 
            EnumsListBox.FormattingEnabled = true;
            EnumsListBox.ItemHeight = 15;
            EnumsListBox.Location = new Point(6, 73);
            EnumsListBox.Name = "EnumsListBox";
            EnumsListBox.ScrollAlwaysVisible = true;
            EnumsListBox.Size = new Size(214, 274);
            EnumsListBox.TabIndex = 1;
            EnumsListBox.SelectedIndexChanged += ShowEnumValues;
            // 
            // ValuesListBoxLabel
            // 
            ValuesListBoxLabel.AutoSize = true;
            ValuesListBoxLabel.Location = new Point(246, 55);
            ValuesListBoxLabel.Name = "ValuesListBoxLabel";
            ValuesListBoxLabel.Size = new Size(81, 15);
            ValuesListBoxLabel.TabIndex = 5;
            ValuesListBoxLabel.Text = "Choose value:";
            // 
            // EnumsListBoxLabel
            // 
            EnumsListBoxLabel.AutoSize = true;
            EnumsListBoxLabel.Location = new Point(6, 55);
            EnumsListBoxLabel.Name = "EnumsListBoxLabel";
            EnumsListBoxLabel.Size = new Size(121, 15);
            EnumsListBoxLabel.TabIndex = 4;
            EnumsListBoxLabel.Text = "Choose enumeration:";
            // 
            // IntValueTextBox
            // 
            IntValueTextBox.Location = new Point(464, 73);
            IntValueTextBox.Name = "IntValueTextBox";
            IntValueTextBox.ReadOnly = true;
            IntValueTextBox.Size = new Size(100, 23);
            IntValueTextBox.TabIndex = 3;
            // 
            // ValuesListBox
            // 
            ValuesListBox.FormattingEnabled = true;
            ValuesListBox.ItemHeight = 15;
            ValuesListBox.Location = new Point(246, 73);
            ValuesListBox.Name = "ValuesListBox";
            ValuesListBox.ScrollAlwaysVisible = true;
            ValuesListBox.Size = new Size(191, 274);
            ValuesListBox.TabIndex = 2;
            ValuesListBox.SelectedIndexChanged += ShowIntValue;
            // 
            // ThemeFixGroupBox
            // 
            ThemeFixGroupBox.BackColor = SystemColors.Control;
            ThemeFixGroupBox.Location = new Point(400, 380);
            ThemeFixGroupBox.Name = "ThemeFixGroupBox";
            ThemeFixGroupBox.Size = new Size(164, 171);
            ThemeFixGroupBox.TabIndex = 7;
            ThemeFixGroupBox.TabStop = false;
            // 
            // ClassesPage
            // 
            ClassesPage.BackColor = SystemColors.Control;
            ClassesPage.Controls.Add(FilmsGroupBox);
            ClassesPage.Controls.Add(RectanglesGroupBox);
            ClassesPage.Location = new Point(4, 24);
            ClassesPage.Name = "ClassesPage";
            ClassesPage.Padding = new Padding(7, 3, 7, 7);
            ClassesPage.Size = new Size(976, 558);
            ClassesPage.TabIndex = 1;
            ClassesPage.Text = "Classes";
            // 
            // FilmsGroupBox
            // 
            FilmsGroupBox.Controls.Add(filmRateLabel);
            FilmsGroupBox.Controls.Add(filmRateTextBox);
            FilmsGroupBox.Controls.Add(findFilmButton);
            FilmsGroupBox.Controls.Add(filmReleaseYearLabel);
            FilmsGroupBox.Controls.Add(filmDurationLabel);
            FilmsGroupBox.Controls.Add(filmTitleLabel);
            FilmsGroupBox.Controls.Add(filmReleaseYearTextBox);
            FilmsGroupBox.Controls.Add(filmDurationTextBox);
            FilmsGroupBox.Controls.Add(filmTitleTextBox);
            FilmsGroupBox.Controls.Add(FilmsListBox);
            FilmsGroupBox.Location = new Point(496, 13);
            FilmsGroupBox.Margin = new Padding(3, 2, 3, 2);
            FilmsGroupBox.Name = "FilmsGroupBox";
            FilmsGroupBox.Padding = new Padding(3, 2, 3, 2);
            FilmsGroupBox.Size = new Size(470, 320);
            FilmsGroupBox.TabIndex = 1;
            FilmsGroupBox.TabStop = false;
            FilmsGroupBox.Text = "Films";
            // 
            // filmRateLabel
            // 
            filmRateLabel.AutoSize = true;
            filmRateLabel.Location = new Point(200, 169);
            filmRateLabel.Name = "filmRateLabel";
            filmRateLabel.Size = new Size(50, 15);
            filmRateLabel.TabIndex = 9;
            filmRateLabel.Text = "Rate/10:";
            // 
            // filmRateTextBox
            // 
            filmRateTextBox.Location = new Point(200, 186);
            filmRateTextBox.Margin = new Padding(3, 2, 3, 2);
            filmRateTextBox.Name = "filmRateTextBox";
            filmRateTextBox.Size = new Size(180, 23);
            filmRateTextBox.TabIndex = 8;
            filmRateTextBox.Text = "8.0";
            filmRateTextBox.TextChanged += ChangeCurrentFilmRate;
            // 
            // findFilmButton
            // 
            findFilmButton.Location = new Point(220, 226);
            findFilmButton.Margin = new Padding(3, 2, 3, 2);
            findFilmButton.Name = "findFilmButton";
            findFilmButton.Size = new Size(140, 22);
            findFilmButton.TabIndex = 7;
            findFilmButton.Text = "Find";
            findFilmButton.UseVisualStyleBackColor = true;
            findFilmButton.Click += FindFilmMaxRate;
            // 
            // filmReleaseYearLabel
            // 
            filmReleaseYearLabel.AutoSize = true;
            filmReleaseYearLabel.Location = new Point(200, 119);
            filmReleaseYearLabel.Name = "filmReleaseYearLabel";
            filmReleaseYearLabel.Size = new Size(74, 15);
            filmReleaseYearLabel.TabIndex = 6;
            filmReleaseYearLabel.Text = "Release year:";
            // 
            // filmDurationLabel
            // 
            filmDurationLabel.AutoSize = true;
            filmDurationLabel.Location = new Point(200, 69);
            filmDurationLabel.Name = "filmDurationLabel";
            filmDurationLabel.Size = new Size(56, 15);
            filmDurationLabel.TabIndex = 5;
            filmDurationLabel.Text = "Duration:";
            // 
            // filmTitleLabel
            // 
            filmTitleLabel.AutoSize = true;
            filmTitleLabel.Location = new Point(200, 18);
            filmTitleLabel.Name = "filmTitleLabel";
            filmTitleLabel.Size = new Size(32, 15);
            filmTitleLabel.TabIndex = 4;
            filmTitleLabel.Text = "Title:";
            // 
            // filmReleaseYearTextBox
            // 
            filmReleaseYearTextBox.Location = new Point(200, 136);
            filmReleaseYearTextBox.Margin = new Padding(3, 2, 3, 2);
            filmReleaseYearTextBox.Name = "filmReleaseYearTextBox";
            filmReleaseYearTextBox.Size = new Size(180, 23);
            filmReleaseYearTextBox.TabIndex = 3;
            filmReleaseYearTextBox.Text = "2013";
            filmReleaseYearTextBox.TextChanged += ChangeCurrentFilmReleaseYear;
            // 
            // filmDurationTextBox
            // 
            filmDurationTextBox.Location = new Point(200, 86);
            filmDurationTextBox.Margin = new Padding(3, 2, 3, 2);
            filmDurationTextBox.Name = "filmDurationTextBox";
            filmDurationTextBox.Size = new Size(180, 23);
            filmDurationTextBox.TabIndex = 2;
            filmDurationTextBox.Text = "7249";
            filmDurationTextBox.TextChanged += ChangeCurrentFilmDuration;
            // 
            // filmTitleTextBox
            // 
            filmTitleTextBox.Location = new Point(200, 35);
            filmTitleTextBox.Margin = new Padding(3, 2, 3, 2);
            filmTitleTextBox.Name = "filmTitleTextBox";
            filmTitleTextBox.Size = new Size(180, 23);
            filmTitleTextBox.TabIndex = 1;
            filmTitleTextBox.Text = "The Wolf of Wall Street";
            filmTitleTextBox.TextChanged += ChangeCurrentFilmTitle;
            // 
            // FilmsListBox
            // 
            FilmsListBox.FormattingEnabled = true;
            FilmsListBox.ItemHeight = 15;
            FilmsListBox.Location = new Point(6, 20);
            FilmsListBox.Margin = new Padding(3, 2, 3, 2);
            FilmsListBox.Name = "FilmsListBox";
            FilmsListBox.Size = new Size(172, 229);
            FilmsListBox.TabIndex = 0;
            FilmsListBox.SelectedIndexChanged += SelectFilm;
            // 
            // RectanglesGroupBox
            // 
            RectanglesGroupBox.Controls.Add(RectIDLabel);
            RectanglesGroupBox.Controls.Add(RectIDTextBox);
            RectanglesGroupBox.Controls.Add(RectCenterLabel);
            RectanglesGroupBox.Controls.Add(RectCenterTextBox);
            RectanglesGroupBox.Controls.Add(FindRectButton);
            RectanglesGroupBox.Controls.Add(RectColorLabel);
            RectanglesGroupBox.Controls.Add(RectHeightTextBox);
            RectanglesGroupBox.Controls.Add(RectWidthTextBox);
            RectanglesGroupBox.Controls.Add(RectListBox);
            RectanglesGroupBox.Controls.Add(RectColorTextBox);
            RectanglesGroupBox.Controls.Add(RectWidthLabel);
            RectanglesGroupBox.Controls.Add(RectHeightLabel);
            RectanglesGroupBox.Location = new Point(10, 13);
            RectanglesGroupBox.Margin = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Name = "RectanglesGroupBox";
            RectanglesGroupBox.Padding = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Size = new Size(480, 320);
            RectanglesGroupBox.TabIndex = 0;
            RectanglesGroupBox.TabStop = false;
            RectanglesGroupBox.Text = "Rectangles";
            // 
            // RectCenterLabel
            // 
            RectCenterLabel.AutoSize = true;
            RectCenterLabel.Location = new Point(204, 167);
            RectCenterLabel.Name = "RectCenterLabel";
            RectCenterLabel.Size = new Size(45, 15);
            RectCenterLabel.TabIndex = 9;
            RectCenterLabel.Text = "Center:";
            // 
            // RectCenterTextBox
            // 
            RectCenterTextBox.Location = new Point(204, 184);
            RectCenterTextBox.Name = "RectCenterTextBox";
            RectCenterTextBox.ReadOnly = true;
            RectCenterTextBox.Size = new Size(180, 23);
            RectCenterTextBox.TabIndex = 8;
            RectCenterTextBox.Text = "12,5; 5";
            // 
            // FindRectButton
            // 
            FindRectButton.Location = new Point(224, 274);
            FindRectButton.Margin = new Padding(3, 2, 3, 2);
            FindRectButton.Name = "FindRectButton";
            FindRectButton.Size = new Size(140, 22);
            FindRectButton.TabIndex = 7;
            FindRectButton.Text = "Find";
            FindRectButton.UseVisualStyleBackColor = true;
            FindRectButton.Click += SelectRectWithMaxWidth;
            // 
            // RectColorLabel
            // 
            RectColorLabel.AutoSize = true;
            RectColorLabel.Location = new Point(204, 217);
            RectColorLabel.Name = "RectColorLabel";
            RectColorLabel.Size = new Size(39, 15);
            RectColorLabel.TabIndex = 6;
            RectColorLabel.Text = "Color:";
            // 
            // RectHeightTextBox
            // 
            RectHeightTextBox.Location = new Point(204, 133);
            RectHeightTextBox.Margin = new Padding(3, 2, 3, 2);
            RectHeightTextBox.Name = "RectHeightTextBox";
            RectHeightTextBox.Size = new Size(180, 23);
            RectHeightTextBox.TabIndex = 1;
            RectHeightTextBox.Text = "10";
            RectHeightTextBox.TextChanged += ChangeCurrentRectLength;
            // 
            // RectWidthTextBox
            // 
            RectWidthTextBox.Location = new Point(204, 85);
            RectWidthTextBox.Margin = new Padding(3, 2, 3, 2);
            RectWidthTextBox.Name = "RectWidthTextBox";
            RectWidthTextBox.Size = new Size(180, 23);
            RectWidthTextBox.TabIndex = 2;
            RectWidthTextBox.Text = "25";
            RectWidthTextBox.TextChanged += ChangeCurrentRectWidth;
            // 
            // RectListBox
            // 
            RectListBox.FormattingEnabled = true;
            RectListBox.ItemHeight = 15;
            RectListBox.Location = new Point(6, 20);
            RectListBox.Margin = new Padding(3, 2, 3, 2);
            RectListBox.Name = "RectListBox";
            RectListBox.Size = new Size(172, 229);
            RectListBox.TabIndex = 0;
            RectListBox.SelectedIndexChanged += SelectRectangle;
            // 
            // RectColorTextBox
            // 
            RectColorTextBox.Location = new Point(204, 234);
            RectColorTextBox.Margin = new Padding(3, 2, 3, 2);
            RectColorTextBox.Name = "RectColorTextBox";
            RectColorTextBox.Size = new Size(180, 23);
            RectColorTextBox.TabIndex = 3;
            RectColorTextBox.Text = "Orange";
            RectColorTextBox.TextChanged += ChangeCurrentRectColor;
            // 
            // RectWidthLabel
            // 
            RectWidthLabel.AutoSize = true;
            RectWidthLabel.Location = new Point(204, 68);
            RectWidthLabel.Name = "RectWidthLabel";
            RectWidthLabel.Size = new Size(42, 15);
            RectWidthLabel.TabIndex = 5;
            RectWidthLabel.Text = "Width:";
            // 
            // RectHeightLabel
            // 
            RectHeightLabel.AutoSize = true;
            RectHeightLabel.Location = new Point(204, 116);
            RectHeightLabel.Name = "RectHeightLabel";
            RectHeightLabel.Size = new Size(46, 15);
            RectHeightLabel.TabIndex = 4;
            RectHeightLabel.Text = "Height:";
            // 
            // RectIDTextBox
            // 
            RectIDTextBox.Location = new Point(204, 35);
            RectIDTextBox.Name = "RectIDTextBox";
            RectIDTextBox.ReadOnly = true;
            RectIDTextBox.Size = new Size(180, 23);
            RectIDTextBox.TabIndex = 10;
            RectIDTextBox.Text = "0";
            // 
            // RectIDLabel
            // 
            RectIDLabel.AutoSize = true;
            RectIDLabel.Location = new Point(204, 17);
            RectIDLabel.Name = "RectIDLabel";
            RectIDLabel.Size = new Size(21, 15);
            RectIDLabel.TabIndex = 11;
            RectIDLabel.Text = "ID:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(984, 586);
            Controls.Add(TabControl);
            Font = new Font("Segoe UI", 9F);
            Name = "MainForm";
            Text = "Programming";
            TabControl.ResumeLayout(false);
            EnumsPage.ResumeLayout(false);
            SeasonHandleGroupBox.ResumeLayout(false);
            SeasonHandleGroupBox.PerformLayout();
            WeeklyParsingGroupBox.ResumeLayout(false);
            WeeklyParsingGroupBox.PerformLayout();
            EnumElementsGroupBox.ResumeLayout(false);
            EnumElementsGroupBox.PerformLayout();
            ClassesPage.ResumeLayout(false);
            FilmsGroupBox.ResumeLayout(false);
            FilmsGroupBox.PerformLayout();
            RectanglesGroupBox.ResumeLayout(false);
            RectanglesGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl TabControl;
        private TabPage EnumsPage;
        private TextBox IntValueTextBox;
        private ListBox ValuesListBox;
        private ListBox EnumsListBox;
        private GroupBox EnumElementsGroupBox;
        private Label IntValueLabel;
        private Label ValuesListBoxLabel;
        private Label EnumsListBoxLabel;
        private GroupBox WeeklyParsingGroupBox;
        private GroupBox SeasonHandleGroupBox;
        private TextBox WeekdayParsingTextBox;
        private Label WeekdayParsingResultLabel;
        private Label WeekdayParsingLabel;
        private Button WeekdayParsingButton;
        private Button SeasonHandleButton;
        private Label SeasonHandleLabel;
        private ComboBox SeasonHandleComboBox;
        private GroupBox ThemeFixGroupBox;
        private TabPage ClassesPage;
        private GroupBox RectanglesGroupBox;
        private ListBox RectListBox;
        private Label RectColorLabel;
        private Label RectWidthLabel;
        private Label RectHeightLabel;
        private TextBox RectColorTextBox;
        private TextBox RectWidthTextBox;
        private TextBox RectHeightTextBox;
        private Button FindRectButton;
        private GroupBox FilmsGroupBox;
        private Button findFilmButton;
        private Label filmReleaseYearLabel;
        private Label filmDurationLabel;
        private Label filmTitleLabel;
        private TextBox filmReleaseYearTextBox;
        private TextBox filmDurationTextBox;
        private TextBox filmTitleTextBox;
        private ListBox FilmsListBox;
        private Label filmRateLabel;
        private TextBox filmRateTextBox;
        private Label RectCenterLabel;
        private TextBox RectCenterTextBox;
        private Label RectIDLabel;
        private TextBox RectIDTextBox;
    }
}
