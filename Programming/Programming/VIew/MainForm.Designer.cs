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
            RectsListBox = new ListBox();
            RectsLabel = new Label();
            RectXLabel = new Label();
            RectsCanvasPanel = new Panel();
            RectXTextBox = new TextBox();
            RectYTextBox = new TextBox();
            RectWidthTextBox = new TextBox();
            RectHeightTextBox = new TextBox();
            RectIDTextBox = new TextBox();
            RectWidthLabel = new Label();
            CurrentRectLabel = new Label();
            RectYLabel = new Label();
            RectIDLabel = new Label();
            RectHeightLabel = new Label();
            AddRectButton = new Button();
            DeleteRectButton = new Button();
            ClassesPage = new TabPage();
            RectanglesGroupBox = new GroupBox();
            ClassesRectHeightLabel = new Label();
            ClassesRectWidthLabel = new Label();
            ClassesRectColorTextBox = new TextBox();
            ClassesRectsListBox = new ListBox();
            ClassesRectWidthTextBox = new TextBox();
            ClassesRectHeightTextBox = new TextBox();
            ClassesRectColorLabel = new Label();
            FindRectButton = new Button();
            ClassesRectCenterTextBox = new TextBox();
            ClassesRectCenterLabel = new Label();
            ClassesRectIDTextBox = new TextBox();
            ClassesRectIDLabel = new Label();
            FilmsGroupBox = new GroupBox();
            FilmsListBox = new ListBox();
            FilmTitleTextBox = new TextBox();
            FilmDurationTextBox = new TextBox();
            FilmReleaseYearTextBox = new TextBox();
            FilmTitleLabel = new Label();
            FilmDurationLabel = new Label();
            FilmReleaseYearLabel = new Label();
            FindFilmButton = new Button();
            FilmRateTextBox = new TextBox();
            FilmRateLabel = new Label();
            EnumsPage = new TabPage();
            ThemeFixGroupBox = new GroupBox();
            EnumElementsGroupBox = new GroupBox();
            ValuesListBox = new ListBox();
            IntValueTextBox = new TextBox();
            EnumsListBoxLabel = new Label();
            ValuesListBoxLabel = new Label();
            EnumsListBox = new ListBox();
            IntValueLabel = new Label();
            WeeklyParsingGroupBox = new GroupBox();
            WeekdayParsingTextBox = new TextBox();
            WeekdayParsingButton = new Button();
            WeekdayParsingLabel = new Label();
            WeekdayParsingResultLabel = new Label();
            SeasonHandleGroupBox = new GroupBox();
            SeasonHandleComboBox = new ComboBox();
            SeasonHandleLabel = new Label();
            SeasonHandleButton = new Button();
            TabControl = new TabControl();
            RectanglesPage.SuspendLayout();
            ClassesPage.SuspendLayout();
            RectanglesGroupBox.SuspendLayout();
            FilmsGroupBox.SuspendLayout();
            EnumsPage.SuspendLayout();
            EnumElementsGroupBox.SuspendLayout();
            WeeklyParsingGroupBox.SuspendLayout();
            SeasonHandleGroupBox.SuspendLayout();
            TabControl.SuspendLayout();
            SuspendLayout();
            // 
            // RectanglesPage
            // 
            RectanglesPage.BackColor = Color.White;
            RectanglesPage.Controls.Add(DeleteRectButton);
            RectanglesPage.Controls.Add(AddRectButton);
            RectanglesPage.Controls.Add(RectHeightLabel);
            RectanglesPage.Controls.Add(RectIDLabel);
            RectanglesPage.Controls.Add(RectYLabel);
            RectanglesPage.Controls.Add(CurrentRectLabel);
            RectanglesPage.Controls.Add(RectWidthLabel);
            RectanglesPage.Controls.Add(RectIDTextBox);
            RectanglesPage.Controls.Add(RectHeightTextBox);
            RectanglesPage.Controls.Add(RectWidthTextBox);
            RectanglesPage.Controls.Add(RectYTextBox);
            RectanglesPage.Controls.Add(RectXTextBox);
            RectanglesPage.Controls.Add(RectsCanvasPanel);
            RectanglesPage.Controls.Add(RectXLabel);
            RectanglesPage.Controls.Add(RectsLabel);
            RectanglesPage.Controls.Add(RectsListBox);
            RectanglesPage.Location = new Point(4, 24);
            RectanglesPage.Name = "RectanglesPage";
            RectanglesPage.Size = new Size(976, 558);
            RectanglesPage.TabIndex = 2;
            RectanglesPage.Text = "Rectangles";
            // 
            // RectsListBox
            // 
            RectsListBox.FormattingEnabled = true;
            RectsListBox.ItemHeight = 15;
            RectsListBox.Location = new Point(20, 59);
            RectsListBox.Name = "RectsListBox";
            RectsListBox.Size = new Size(387, 199);
            RectsListBox.TabIndex = 0;
            // 
            // RectsLabel
            // 
            RectsLabel.AutoSize = true;
            RectsLabel.Font = new Font("Segoe UI", 11F);
            RectsLabel.Location = new Point(20, 36);
            RectsLabel.Name = "RectsLabel";
            RectsLabel.Size = new Size(84, 20);
            RectsLabel.TabIndex = 1;
            RectsLabel.Text = "Rectangles:";
            // 
            // RectXLabel
            // 
            RectXLabel.AutoSize = true;
            RectXLabel.Location = new Point(88, 394);
            RectXLabel.Name = "RectXLabel";
            RectXLabel.Size = new Size(17, 15);
            RectXLabel.TabIndex = 2;
            RectXLabel.Text = "X:";
            // 
            // RectsCanvasPanel
            // 
            RectsCanvasPanel.BackColor = Color.White;
            RectsCanvasPanel.BorderStyle = BorderStyle.FixedSingle;
            RectsCanvasPanel.Location = new Point(435, 0);
            RectsCanvasPanel.Name = "RectsCanvasPanel";
            RectsCanvasPanel.Size = new Size(541, 558);
            RectsCanvasPanel.TabIndex = 3;
            // 
            // RectXTextBox
            // 
            RectXTextBox.Location = new Point(111, 391);
            RectXTextBox.Name = "RectXTextBox";
            RectXTextBox.Size = new Size(186, 23);
            RectXTextBox.TabIndex = 4;
            // 
            // RectYTextBox
            // 
            RectYTextBox.Location = new Point(111, 420);
            RectYTextBox.Name = "RectYTextBox";
            RectYTextBox.Size = new Size(186, 23);
            RectYTextBox.TabIndex = 5;
            // 
            // RectWidthTextBox
            // 
            RectWidthTextBox.Location = new Point(111, 449);
            RectWidthTextBox.Name = "RectWidthTextBox";
            RectWidthTextBox.Size = new Size(186, 23);
            RectWidthTextBox.TabIndex = 6;
            // 
            // RectHeightTextBox
            // 
            RectHeightTextBox.Location = new Point(111, 478);
            RectHeightTextBox.Name = "RectHeightTextBox";
            RectHeightTextBox.Size = new Size(186, 23);
            RectHeightTextBox.TabIndex = 7;
            // 
            // RectIDTextBox
            // 
            RectIDTextBox.Location = new Point(111, 362);
            RectIDTextBox.Name = "RectIDTextBox";
            RectIDTextBox.ReadOnly = true;
            RectIDTextBox.Size = new Size(186, 23);
            RectIDTextBox.TabIndex = 8;
            // 
            // RectWidthLabel
            // 
            RectWidthLabel.AutoSize = true;
            RectWidthLabel.Location = new Point(63, 452);
            RectWidthLabel.Name = "RectWidthLabel";
            RectWidthLabel.Size = new Size(42, 15);
            RectWidthLabel.TabIndex = 9;
            RectWidthLabel.Text = "Width:";
            // 
            // CurrentRectLabel
            // 
            CurrentRectLabel.AutoSize = true;
            CurrentRectLabel.Font = new Font("Segoe UI", 11F);
            CurrentRectLabel.Location = new Point(23, 324);
            CurrentRectLabel.Name = "CurrentRectLabel";
            CurrentRectLabel.Size = new Size(126, 20);
            CurrentRectLabel.TabIndex = 10;
            CurrentRectLabel.Text = "Current rectangle:";
            // 
            // RectYLabel
            // 
            RectYLabel.AutoSize = true;
            RectYLabel.Location = new Point(88, 423);
            RectYLabel.Name = "RectYLabel";
            RectYLabel.Size = new Size(17, 15);
            RectYLabel.TabIndex = 11;
            RectYLabel.Text = "Y:";
            // 
            // RectIDLabel
            // 
            RectIDLabel.AutoSize = true;
            RectIDLabel.Location = new Point(84, 365);
            RectIDLabel.Name = "RectIDLabel";
            RectIDLabel.Size = new Size(21, 15);
            RectIDLabel.TabIndex = 12;
            RectIDLabel.Text = "ID:";
            // 
            // RectHeightLabel
            // 
            RectHeightLabel.AutoSize = true;
            RectHeightLabel.Location = new Point(59, 481);
            RectHeightLabel.Name = "RectHeightLabel";
            RectHeightLabel.Size = new Size(46, 15);
            RectHeightLabel.TabIndex = 13;
            RectHeightLabel.Text = "Height:";
            // 
            // AddRectButton
            // 
            AddRectButton.Location = new Point(111, 285);
            AddRectButton.Name = "AddRectButton";
            AddRectButton.Size = new Size(75, 23);
            AddRectButton.TabIndex = 14;
            AddRectButton.Text = "Add";
            AddRectButton.UseVisualStyleBackColor = true;
            // 
            // DeleteRectButton
            // 
            DeleteRectButton.Location = new Point(222, 285);
            DeleteRectButton.Name = "DeleteRectButton";
            DeleteRectButton.Size = new Size(75, 23);
            DeleteRectButton.TabIndex = 15;
            DeleteRectButton.Text = "Delete";
            DeleteRectButton.UseVisualStyleBackColor = true;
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
            // RectanglesGroupBox
            // 
            RectanglesGroupBox.Controls.Add(ClassesRectIDLabel);
            RectanglesGroupBox.Controls.Add(ClassesRectIDTextBox);
            RectanglesGroupBox.Controls.Add(ClassesRectCenterLabel);
            RectanglesGroupBox.Controls.Add(ClassesRectCenterTextBox);
            RectanglesGroupBox.Controls.Add(FindRectButton);
            RectanglesGroupBox.Controls.Add(ClassesRectColorLabel);
            RectanglesGroupBox.Controls.Add(ClassesRectHeightTextBox);
            RectanglesGroupBox.Controls.Add(ClassesRectWidthTextBox);
            RectanglesGroupBox.Controls.Add(ClassesRectsListBox);
            RectanglesGroupBox.Controls.Add(ClassesRectColorTextBox);
            RectanglesGroupBox.Controls.Add(ClassesRectWidthLabel);
            RectanglesGroupBox.Controls.Add(ClassesRectHeightLabel);
            RectanglesGroupBox.Location = new Point(10, 13);
            RectanglesGroupBox.Margin = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Name = "RectanglesGroupBox";
            RectanglesGroupBox.Padding = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Size = new Size(480, 320);
            RectanglesGroupBox.TabIndex = 0;
            RectanglesGroupBox.TabStop = false;
            RectanglesGroupBox.Text = "Rectangles";
            // 
            // ClassesRectHeightLabel
            // 
            ClassesRectHeightLabel.AutoSize = true;
            ClassesRectHeightLabel.Location = new Point(204, 116);
            ClassesRectHeightLabel.Name = "ClassesRectHeightLabel";
            ClassesRectHeightLabel.Size = new Size(46, 15);
            ClassesRectHeightLabel.TabIndex = 4;
            ClassesRectHeightLabel.Text = "Height:";
            // 
            // ClassesRectWidthLabel
            // 
            ClassesRectWidthLabel.AutoSize = true;
            ClassesRectWidthLabel.Location = new Point(204, 68);
            ClassesRectWidthLabel.Name = "ClassesRectWidthLabel";
            ClassesRectWidthLabel.Size = new Size(42, 15);
            ClassesRectWidthLabel.TabIndex = 5;
            ClassesRectWidthLabel.Text = "Width:";
            // 
            // ClassesRectColorTextBox
            // 
            ClassesRectColorTextBox.Location = new Point(204, 234);
            ClassesRectColorTextBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectColorTextBox.Name = "ClassesRectColorTextBox";
            ClassesRectColorTextBox.Size = new Size(180, 23);
            ClassesRectColorTextBox.TabIndex = 3;
            ClassesRectColorTextBox.Text = "Orange";
            ClassesRectColorTextBox.TextChanged += ChangeCurrentRectColor;
            // 
            // ClassesRectsListBox
            // 
            ClassesRectsListBox.FormattingEnabled = true;
            ClassesRectsListBox.ItemHeight = 15;
            ClassesRectsListBox.Location = new Point(6, 20);
            ClassesRectsListBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectsListBox.Name = "ClassesRectsListBox";
            ClassesRectsListBox.Size = new Size(172, 229);
            ClassesRectsListBox.TabIndex = 0;
            ClassesRectsListBox.SelectedIndexChanged += SelectRectangle;
            // 
            // ClassesRectWidthTextBox
            // 
            ClassesRectWidthTextBox.Location = new Point(204, 85);
            ClassesRectWidthTextBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectWidthTextBox.Name = "ClassesRectWidthTextBox";
            ClassesRectWidthTextBox.Size = new Size(180, 23);
            ClassesRectWidthTextBox.TabIndex = 2;
            ClassesRectWidthTextBox.Text = "25";
            ClassesRectWidthTextBox.TextChanged += ChangeCurrentRectWidth;
            // 
            // ClassesRectHeightTextBox
            // 
            ClassesRectHeightTextBox.Location = new Point(204, 133);
            ClassesRectHeightTextBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectHeightTextBox.Name = "ClassesRectHeightTextBox";
            ClassesRectHeightTextBox.Size = new Size(180, 23);
            ClassesRectHeightTextBox.TabIndex = 1;
            ClassesRectHeightTextBox.Text = "10";
            ClassesRectHeightTextBox.TextChanged += ChangeCurrentRectLength;
            // 
            // ClassesRectColorLabel
            // 
            ClassesRectColorLabel.AutoSize = true;
            ClassesRectColorLabel.Location = new Point(204, 217);
            ClassesRectColorLabel.Name = "ClassesRectColorLabel";
            ClassesRectColorLabel.Size = new Size(39, 15);
            ClassesRectColorLabel.TabIndex = 6;
            ClassesRectColorLabel.Text = "Color:";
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
            // ClassesRectCenterTextBox
            // 
            ClassesRectCenterTextBox.Location = new Point(204, 184);
            ClassesRectCenterTextBox.Name = "ClassesRectCenterTextBox";
            ClassesRectCenterTextBox.ReadOnly = true;
            ClassesRectCenterTextBox.Size = new Size(180, 23);
            ClassesRectCenterTextBox.TabIndex = 8;
            ClassesRectCenterTextBox.Text = "12,5; 5";
            // 
            // ClassesRectCenterLabel
            // 
            ClassesRectCenterLabel.AutoSize = true;
            ClassesRectCenterLabel.Location = new Point(204, 167);
            ClassesRectCenterLabel.Name = "ClassesRectCenterLabel";
            ClassesRectCenterLabel.Size = new Size(45, 15);
            ClassesRectCenterLabel.TabIndex = 9;
            ClassesRectCenterLabel.Text = "Center:";
            // 
            // ClassesRectIDTextBox
            // 
            ClassesRectIDTextBox.Location = new Point(204, 35);
            ClassesRectIDTextBox.Name = "ClassesRectIDTextBox";
            ClassesRectIDTextBox.ReadOnly = true;
            ClassesRectIDTextBox.Size = new Size(180, 23);
            ClassesRectIDTextBox.TabIndex = 10;
            ClassesRectIDTextBox.Text = "0";
            // 
            // ClassesRectIDLabel
            // 
            ClassesRectIDLabel.AutoSize = true;
            ClassesRectIDLabel.Location = new Point(204, 17);
            ClassesRectIDLabel.Name = "ClassesRectIDLabel";
            ClassesRectIDLabel.Size = new Size(21, 15);
            ClassesRectIDLabel.TabIndex = 11;
            ClassesRectIDLabel.Text = "ID:";
            // 
            // FilmsGroupBox
            // 
            FilmsGroupBox.Controls.Add(FilmRateLabel);
            FilmsGroupBox.Controls.Add(FilmRateTextBox);
            FilmsGroupBox.Controls.Add(FindFilmButton);
            FilmsGroupBox.Controls.Add(FilmReleaseYearLabel);
            FilmsGroupBox.Controls.Add(FilmDurationLabel);
            FilmsGroupBox.Controls.Add(FilmTitleLabel);
            FilmsGroupBox.Controls.Add(FilmReleaseYearTextBox);
            FilmsGroupBox.Controls.Add(FilmDurationTextBox);
            FilmsGroupBox.Controls.Add(FilmTitleTextBox);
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
            // FilmTitleTextBox
            // 
            FilmTitleTextBox.Location = new Point(200, 35);
            FilmTitleTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmTitleTextBox.Name = "FilmTitleTextBox";
            FilmTitleTextBox.Size = new Size(180, 23);
            FilmTitleTextBox.TabIndex = 1;
            FilmTitleTextBox.Text = "The Wolf of Wall Street";
            FilmTitleTextBox.TextChanged += ChangeCurrentFilmTitle;
            // 
            // FilmDurationTextBox
            // 
            FilmDurationTextBox.Location = new Point(200, 86);
            FilmDurationTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmDurationTextBox.Name = "FilmDurationTextBox";
            FilmDurationTextBox.Size = new Size(180, 23);
            FilmDurationTextBox.TabIndex = 2;
            FilmDurationTextBox.Text = "7249";
            FilmDurationTextBox.TextChanged += ChangeCurrentFilmDuration;
            // 
            // FilmReleaseYearTextBox
            // 
            FilmReleaseYearTextBox.Location = new Point(200, 136);
            FilmReleaseYearTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmReleaseYearTextBox.Name = "FilmReleaseYearTextBox";
            FilmReleaseYearTextBox.Size = new Size(180, 23);
            FilmReleaseYearTextBox.TabIndex = 3;
            FilmReleaseYearTextBox.Text = "2013";
            FilmReleaseYearTextBox.TextChanged += ChangeCurrentFilmReleaseYear;
            // 
            // FilmTitleLabel
            // 
            FilmTitleLabel.AutoSize = true;
            FilmTitleLabel.Location = new Point(200, 18);
            FilmTitleLabel.Name = "FilmTitleLabel";
            FilmTitleLabel.Size = new Size(32, 15);
            FilmTitleLabel.TabIndex = 4;
            FilmTitleLabel.Text = "Title:";
            // 
            // FilmDurationLabel
            // 
            FilmDurationLabel.AutoSize = true;
            FilmDurationLabel.Location = new Point(200, 69);
            FilmDurationLabel.Name = "FilmDurationLabel";
            FilmDurationLabel.Size = new Size(56, 15);
            FilmDurationLabel.TabIndex = 5;
            FilmDurationLabel.Text = "Duration:";
            // 
            // FilmReleaseYearLabel
            // 
            FilmReleaseYearLabel.AutoSize = true;
            FilmReleaseYearLabel.Location = new Point(200, 119);
            FilmReleaseYearLabel.Name = "FilmReleaseYearLabel";
            FilmReleaseYearLabel.Size = new Size(74, 15);
            FilmReleaseYearLabel.TabIndex = 6;
            FilmReleaseYearLabel.Text = "Release year:";
            // 
            // FindFilmButton
            // 
            FindFilmButton.Location = new Point(220, 226);
            FindFilmButton.Margin = new Padding(3, 2, 3, 2);
            FindFilmButton.Name = "FindFilmButton";
            FindFilmButton.Size = new Size(140, 22);
            FindFilmButton.TabIndex = 7;
            FindFilmButton.Text = "Find";
            FindFilmButton.UseVisualStyleBackColor = true;
            FindFilmButton.Click += FindFilmMaxRate;
            // 
            // FilmRateTextBox
            // 
            FilmRateTextBox.Location = new Point(200, 186);
            FilmRateTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmRateTextBox.Name = "FilmRateTextBox";
            FilmRateTextBox.Size = new Size(180, 23);
            FilmRateTextBox.TabIndex = 8;
            FilmRateTextBox.Text = "8.0";
            FilmRateTextBox.TextChanged += ChangeCurrentFilmRate;
            // 
            // FilmRateLabel
            // 
            FilmRateLabel.AutoSize = true;
            FilmRateLabel.Location = new Point(200, 169);
            FilmRateLabel.Name = "FilmRateLabel";
            FilmRateLabel.Size = new Size(50, 15);
            FilmRateLabel.TabIndex = 9;
            FilmRateLabel.Text = "Rate/10:";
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
            // ThemeFixGroupBox
            // 
            ThemeFixGroupBox.BackColor = SystemColors.Control;
            ThemeFixGroupBox.Location = new Point(400, 380);
            ThemeFixGroupBox.Name = "ThemeFixGroupBox";
            ThemeFixGroupBox.Size = new Size(164, 171);
            ThemeFixGroupBox.TabIndex = 7;
            ThemeFixGroupBox.TabStop = false;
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
            // IntValueTextBox
            // 
            IntValueTextBox.Location = new Point(464, 73);
            IntValueTextBox.Name = "IntValueTextBox";
            IntValueTextBox.ReadOnly = true;
            IntValueTextBox.Size = new Size(100, 23);
            IntValueTextBox.TabIndex = 3;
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
            // ValuesListBoxLabel
            // 
            ValuesListBoxLabel.AutoSize = true;
            ValuesListBoxLabel.Location = new Point(246, 55);
            ValuesListBoxLabel.Name = "ValuesListBoxLabel";
            ValuesListBoxLabel.Size = new Size(81, 15);
            ValuesListBoxLabel.TabIndex = 5;
            ValuesListBoxLabel.Text = "Choose value:";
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
            // IntValueLabel
            // 
            IntValueLabel.AutoSize = true;
            IntValueLabel.Location = new Point(464, 55);
            IntValueLabel.Name = "IntValueLabel";
            IntValueLabel.Size = new Size(55, 15);
            IntValueLabel.TabIndex = 6;
            IntValueLabel.Text = "Int value:";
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
            // WeekdayParsingTextBox
            // 
            WeekdayParsingTextBox.Location = new Point(18, 58);
            WeekdayParsingTextBox.Name = "WeekdayParsingTextBox";
            WeekdayParsingTextBox.Size = new Size(277, 23);
            WeekdayParsingTextBox.TabIndex = 0;
            WeekdayParsingTextBox.Text = "Tuesday";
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
            // WeekdayParsingLabel
            // 
            WeekdayParsingLabel.AutoSize = true;
            WeekdayParsingLabel.Location = new Point(18, 40);
            WeekdayParsingLabel.Name = "WeekdayParsingLabel";
            WeekdayParsingLabel.Size = new Size(125, 15);
            WeekdayParsingLabel.TabIndex = 2;
            WeekdayParsingLabel.Text = "Type value for parsing:";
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
            // SeasonHandleComboBox
            // 
            SeasonHandleComboBox.FormattingEnabled = true;
            SeasonHandleComboBox.Location = new Point(30, 58);
            SeasonHandleComboBox.Name = "SeasonHandleComboBox";
            SeasonHandleComboBox.Size = new Size(203, 23);
            SeasonHandleComboBox.TabIndex = 0;
            SeasonHandleComboBox.Text = "Spring";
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
            TabControl.Size = new Size(984, 586);
            TabControl.TabIndex = 0;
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
            RectanglesPage.ResumeLayout(false);
            RectanglesPage.PerformLayout();
            ClassesPage.ResumeLayout(false);
            RectanglesGroupBox.ResumeLayout(false);
            RectanglesGroupBox.PerformLayout();
            FilmsGroupBox.ResumeLayout(false);
            FilmsGroupBox.PerformLayout();
            EnumsPage.ResumeLayout(false);
            EnumElementsGroupBox.ResumeLayout(false);
            EnumElementsGroupBox.PerformLayout();
            WeeklyParsingGroupBox.ResumeLayout(false);
            WeeklyParsingGroupBox.PerformLayout();
            SeasonHandleGroupBox.ResumeLayout(false);
            SeasonHandleGroupBox.PerformLayout();
            TabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage RectanglesPage;
        private Button DeleteRectButton;
        private Button AddRectButton;
        private Label RectHeightLabel;
        private Label RectIDLabel;
        private Label RectYLabel;
        private Label CurrentRectLabel;
        private Label RectWidthLabel;
        private TextBox RectIDTextBox;
        private TextBox RectHeightTextBox;
        private TextBox RectWidthTextBox;
        private TextBox RectYTextBox;
        private TextBox RectXTextBox;
        private Panel RectsCanvasPanel;
        private Label RectXLabel;
        private Label RectsLabel;
        private ListBox RectsListBox;
        private TabPage ClassesPage;
        private GroupBox FilmsGroupBox;
        private Label FilmRateLabel;
        private TextBox FilmRateTextBox;
        private Button FindFilmButton;
        private Label FilmReleaseYearLabel;
        private Label FilmDurationLabel;
        private Label FilmTitleLabel;
        private TextBox FilmReleaseYearTextBox;
        private TextBox FilmDurationTextBox;
        private TextBox FilmTitleTextBox;
        private ListBox FilmsListBox;
        private GroupBox RectanglesGroupBox;
        private Label ClassesRectIDLabel;
        private TextBox ClassesRectIDTextBox;
        private Label ClassesRectCenterLabel;
        private TextBox ClassesRectCenterTextBox;
        private Button FindRectButton;
        private Label ClassesRectColorLabel;
        private TextBox ClassesRectHeightTextBox;
        private TextBox ClassesRectWidthTextBox;
        private ListBox ClassesRectsListBox;
        private TextBox ClassesRectColorTextBox;
        private Label ClassesRectWidthLabel;
        private Label ClassesRectHeightLabel;
        private TabPage EnumsPage;
        private GroupBox SeasonHandleGroupBox;
        private Button SeasonHandleButton;
        private Label SeasonHandleLabel;
        private ComboBox SeasonHandleComboBox;
        private GroupBox WeeklyParsingGroupBox;
        private Label WeekdayParsingResultLabel;
        private Label WeekdayParsingLabel;
        private Button WeekdayParsingButton;
        private TextBox WeekdayParsingTextBox;
        private GroupBox EnumElementsGroupBox;
        private Label IntValueLabel;
        private ListBox EnumsListBox;
        private Label ValuesListBoxLabel;
        private Label EnumsListBoxLabel;
        private TextBox IntValueTextBox;
        private ListBox ValuesListBox;
        private GroupBox ThemeFixGroupBox;
        private TabControl TabControl;
    }
}
