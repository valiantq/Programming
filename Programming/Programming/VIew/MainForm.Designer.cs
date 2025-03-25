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
            RectanglesPageLayoutPanel = new TableLayoutPanel();
            CanvasPanel = new Panel();
            RectsListBox = new ListBox();
            RectListLabel = new Label();
            SelectedRectLayoutPanel = new TableLayoutPanel();
            SelectedRectPanel = new Panel();
            DeleteRectButton = new Button();
            AddRectButton = new Button();
            RectWidthLabel = new Label();
            RectHeightTextBox = new TextBox();
            RectXLabel = new Label();
            RectIDTextBox = new TextBox();
            RectYTextBox = new TextBox();
            RectWidthTextBox = new TextBox();
            SelectedRectLabel = new Label();
            RectXTextBox = new TextBox();
            RectHeightLabel = new Label();
            RectIDLabel = new Label();
            RectYLabel = new Label();
            ClassesPage = new TabPage();
            FilmsGroupBox = new GroupBox();
            FilmRateLabel = new Label();
            FilmRateTextBox = new TextBox();
            FindFilmButton = new Button();
            FilmReleaseYearLabel = new Label();
            FilmDurationLabel = new Label();
            FilmTitleLabel = new Label();
            FilmReleaseYearTextBox = new TextBox();
            FilmDurationTextBox = new TextBox();
            FilmTitleTextBox = new TextBox();
            FilmsListBox = new ListBox();
            ClassesRectsGroupBox = new GroupBox();
            ClassesRectIDLabel = new Label();
            ClassesRectIDTextBox = new TextBox();
            ClassesRectCenterLabel = new Label();
            ClassesRectCenterTextBox = new TextBox();
            ClassesFindRectButton = new Button();
            ClassesRectColorLabel = new Label();
            ClassesRectHeightTextBox = new TextBox();
            ClassesRectWidthTextBox = new TextBox();
            ClassesRectsListBox = new ListBox();
            ClassesRectColorTextBox = new TextBox();
            ClassesRectWidthLabel = new Label();
            ClassesRectHeightLabel = new Label();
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
            TabControl = new TabControl();
            RectanglesPage.SuspendLayout();
            RectanglesPageLayoutPanel.SuspendLayout();
            SelectedRectLayoutPanel.SuspendLayout();
            SelectedRectPanel.SuspendLayout();
            ClassesPage.SuspendLayout();
            FilmsGroupBox.SuspendLayout();
            ClassesRectsGroupBox.SuspendLayout();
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
            RectanglesPage.Controls.Add(RectanglesPageLayoutPanel);
            RectanglesPage.Location = new Point(4, 24);
            RectanglesPage.Name = "RectanglesPage";
            RectanglesPage.Size = new Size(976, 533);
            RectanglesPage.TabIndex = 2;
            RectanglesPage.Text = "Rectangles";
            // 
            // RectanglesPageLayoutPanel
            // 
            RectanglesPageLayoutPanel.ColumnCount = 2;
            RectanglesPageLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            RectanglesPageLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            RectanglesPageLayoutPanel.Controls.Add(CanvasPanel, 1, 0);
            RectanglesPageLayoutPanel.Controls.Add(RectsListBox, 0, 1);
            RectanglesPageLayoutPanel.Controls.Add(RectListLabel, 0, 0);
            RectanglesPageLayoutPanel.Controls.Add(SelectedRectLayoutPanel, 0, 2);
            RectanglesPageLayoutPanel.Dock = DockStyle.Fill;
            RectanglesPageLayoutPanel.Location = new Point(0, 0);
            RectanglesPageLayoutPanel.Name = "RectanglesPageLayoutPanel";
            RectanglesPageLayoutPanel.RowCount = 3;
            RectanglesPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            RectanglesPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            RectanglesPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            RectanglesPageLayoutPanel.Size = new Size(976, 533);
            RectanglesPageLayoutPanel.TabIndex = 0;
            // 
            // CanvasPanel
            // 
            CanvasPanel.BorderStyle = BorderStyle.FixedSingle;
            CanvasPanel.Dock = DockStyle.Fill;
            CanvasPanel.Location = new Point(395, 5);
            CanvasPanel.Margin = new Padding(5);
            CanvasPanel.Name = "CanvasPanel";
            RectanglesPageLayoutPanel.SetRowSpan(CanvasPanel, 3);
            CanvasPanel.Size = new Size(576, 523);
            CanvasPanel.TabIndex = 0;
            // 
            // RectsListBox
            // 
            RectsListBox.Dock = DockStyle.Fill;
            RectsListBox.FormattingEnabled = true;
            RectsListBox.ItemHeight = 15;
            RectsListBox.Location = new Point(3, 33);
            RectsListBox.Name = "RectsListBox";
            RectsListBox.Size = new Size(384, 245);
            RectsListBox.TabIndex = 3;
            RectsListBox.SelectedIndexChanged += SelectRectangle;
            // 
            // RectListLabel
            // 
            RectListLabel.AutoSize = true;
            RectListLabel.Dock = DockStyle.Bottom;
            RectListLabel.Location = new Point(3, 15);
            RectListLabel.Name = "RectListLabel";
            RectListLabel.Size = new Size(384, 15);
            RectListLabel.TabIndex = 4;
            RectListLabel.Text = "Rectangles:";
            // 
            // SelectedRectLayoutPanel
            // 
            SelectedRectLayoutPanel.ColumnCount = 2;
            SelectedRectLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SelectedRectLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            SelectedRectLayoutPanel.Controls.Add(SelectedRectPanel, 1, 0);
            SelectedRectLayoutPanel.Dock = DockStyle.Fill;
            SelectedRectLayoutPanel.Location = new Point(0, 281);
            SelectedRectLayoutPanel.Margin = new Padding(0);
            SelectedRectLayoutPanel.Name = "SelectedRectLayoutPanel";
            SelectedRectLayoutPanel.RowCount = 2;
            SelectedRectLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            SelectedRectLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            SelectedRectLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            SelectedRectLayoutPanel.Size = new Size(390, 252);
            SelectedRectLayoutPanel.TabIndex = 5;
            // 
            // SelectedRectPanel
            // 
            SelectedRectPanel.BorderStyle = BorderStyle.FixedSingle;
            SelectedRectPanel.Controls.Add(DeleteRectButton);
            SelectedRectPanel.Controls.Add(AddRectButton);
            SelectedRectPanel.Controls.Add(RectWidthLabel);
            SelectedRectPanel.Controls.Add(RectHeightTextBox);
            SelectedRectPanel.Controls.Add(RectXLabel);
            SelectedRectPanel.Controls.Add(RectIDTextBox);
            SelectedRectPanel.Controls.Add(RectYTextBox);
            SelectedRectPanel.Controls.Add(RectWidthTextBox);
            SelectedRectPanel.Controls.Add(SelectedRectLabel);
            SelectedRectPanel.Controls.Add(RectXTextBox);
            SelectedRectPanel.Controls.Add(RectHeightLabel);
            SelectedRectPanel.Controls.Add(RectIDLabel);
            SelectedRectPanel.Controls.Add(RectYLabel);
            SelectedRectPanel.Dock = DockStyle.Fill;
            SelectedRectPanel.Location = new Point(143, 3);
            SelectedRectPanel.Name = "SelectedRectPanel";
            SelectedRectPanel.Size = new Size(244, 244);
            SelectedRectPanel.TabIndex = 0;
            // 
            // DeleteRectButton
            // 
            DeleteRectButton.FlatStyle = FlatStyle.Flat;
            DeleteRectButton.Location = new Point(143, 14);
            DeleteRectButton.Name = "DeleteRectButton";
            DeleteRectButton.Size = new Size(87, 23);
            DeleteRectButton.TabIndex = 1;
            DeleteRectButton.Text = "Delete";
            DeleteRectButton.UseVisualStyleBackColor = true;
            DeleteRectButton.Click += RemoveSelectedRectangle;
            // 
            // AddRectButton
            // 
            AddRectButton.FlatStyle = FlatStyle.Flat;
            AddRectButton.Location = new Point(34, 14);
            AddRectButton.Name = "AddRectButton";
            AddRectButton.Size = new Size(87, 23);
            AddRectButton.TabIndex = 0;
            AddRectButton.Text = "Add";
            AddRectButton.UseVisualStyleBackColor = true;
            AddRectButton.Click += AddRandomRectangle;
            // 
            // RectWidthLabel
            // 
            RectWidthLabel.AutoSize = true;
            RectWidthLabel.Location = new Point(13, 177);
            RectWidthLabel.Name = "RectWidthLabel";
            RectWidthLabel.Size = new Size(42, 15);
            RectWidthLabel.TabIndex = 8;
            RectWidthLabel.Text = "Width:";
            // 
            // RectHeightTextBox
            // 
            RectHeightTextBox.Location = new Point(61, 203);
            RectHeightTextBox.Name = "RectHeightTextBox";
            RectHeightTextBox.Size = new Size(170, 23);
            RectHeightTextBox.TabIndex = 6;
            RectHeightTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // RectXLabel
            // 
            RectXLabel.AutoSize = true;
            RectXLabel.Location = new Point(38, 119);
            RectXLabel.Name = "RectXLabel";
            RectXLabel.Size = new Size(17, 15);
            RectXLabel.TabIndex = 6;
            RectXLabel.Text = "X:";
            // 
            // RectIDTextBox
            // 
            RectIDTextBox.Location = new Point(61, 87);
            RectIDTextBox.Name = "RectIDTextBox";
            RectIDTextBox.ReadOnly = true;
            RectIDTextBox.Size = new Size(170, 23);
            RectIDTextBox.TabIndex = 2;
            // 
            // RectYTextBox
            // 
            RectYTextBox.Location = new Point(61, 145);
            RectYTextBox.Name = "RectYTextBox";
            RectYTextBox.Size = new Size(170, 23);
            RectYTextBox.TabIndex = 4;
            RectYTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // RectWidthTextBox
            // 
            RectWidthTextBox.Location = new Point(61, 174);
            RectWidthTextBox.Name = "RectWidthTextBox";
            RectWidthTextBox.Size = new Size(170, 23);
            RectWidthTextBox.TabIndex = 5;
            RectWidthTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // SelectedRectLabel
            // 
            SelectedRectLabel.AutoSize = true;
            SelectedRectLabel.Location = new Point(9, 59);
            SelectedRectLabel.Name = "SelectedRectLabel";
            SelectedRectLabel.Size = new Size(109, 15);
            SelectedRectLabel.TabIndex = 10;
            SelectedRectLabel.Text = "Selected Rectangle:";
            // 
            // RectXTextBox
            // 
            RectXTextBox.Location = new Point(61, 116);
            RectXTextBox.Name = "RectXTextBox";
            RectXTextBox.Size = new Size(170, 23);
            RectXTextBox.TabIndex = 3;
            RectXTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // RectHeightLabel
            // 
            RectHeightLabel.AutoSize = true;
            RectHeightLabel.Location = new Point(9, 206);
            RectHeightLabel.Name = "RectHeightLabel";
            RectHeightLabel.Size = new Size(46, 15);
            RectHeightLabel.TabIndex = 9;
            RectHeightLabel.Text = "Height:";
            // 
            // RectIDLabel
            // 
            RectIDLabel.AutoSize = true;
            RectIDLabel.Location = new Point(34, 90);
            RectIDLabel.Name = "RectIDLabel";
            RectIDLabel.Size = new Size(21, 15);
            RectIDLabel.TabIndex = 5;
            RectIDLabel.Text = "ID:";
            // 
            // RectYLabel
            // 
            RectYLabel.AutoSize = true;
            RectYLabel.Location = new Point(38, 148);
            RectYLabel.Name = "RectYLabel";
            RectYLabel.Size = new Size(17, 15);
            RectYLabel.TabIndex = 7;
            RectYLabel.Text = "Y:";
            // 
            // ClassesPage
            // 
            ClassesPage.BackColor = SystemColors.Control;
            ClassesPage.Controls.Add(FilmsGroupBox);
            ClassesPage.Controls.Add(ClassesRectsGroupBox);
            ClassesPage.Location = new Point(4, 24);
            ClassesPage.Name = "ClassesPage";
            ClassesPage.Padding = new Padding(7, 3, 7, 7);
            ClassesPage.Size = new Size(976, 533);
            ClassesPage.TabIndex = 1;
            ClassesPage.Text = "Classes";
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
            // FilmRateLabel
            // 
            FilmRateLabel.AutoSize = true;
            FilmRateLabel.Location = new Point(200, 169);
            FilmRateLabel.Name = "FilmRateLabel";
            FilmRateLabel.Size = new Size(50, 15);
            FilmRateLabel.TabIndex = 9;
            FilmRateLabel.Text = "Rate/10:";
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
            // FilmReleaseYearLabel
            // 
            FilmReleaseYearLabel.AutoSize = true;
            FilmReleaseYearLabel.Location = new Point(200, 119);
            FilmReleaseYearLabel.Name = "FilmReleaseYearLabel";
            FilmReleaseYearLabel.Size = new Size(74, 15);
            FilmReleaseYearLabel.TabIndex = 6;
            FilmReleaseYearLabel.Text = "Release year:";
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
            // FilmTitleLabel
            // 
            FilmTitleLabel.AutoSize = true;
            FilmTitleLabel.Location = new Point(200, 18);
            FilmTitleLabel.Name = "FilmTitleLabel";
            FilmTitleLabel.Size = new Size(32, 15);
            FilmTitleLabel.TabIndex = 4;
            FilmTitleLabel.Text = "Title:";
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
            // ClassesRectsGroupBox
            // 
            ClassesRectsGroupBox.Controls.Add(ClassesRectIDLabel);
            ClassesRectsGroupBox.Controls.Add(ClassesRectIDTextBox);
            ClassesRectsGroupBox.Controls.Add(ClassesRectCenterLabel);
            ClassesRectsGroupBox.Controls.Add(ClassesRectCenterTextBox);
            ClassesRectsGroupBox.Controls.Add(ClassesFindRectButton);
            ClassesRectsGroupBox.Controls.Add(ClassesRectColorLabel);
            ClassesRectsGroupBox.Controls.Add(ClassesRectHeightTextBox);
            ClassesRectsGroupBox.Controls.Add(ClassesRectWidthTextBox);
            ClassesRectsGroupBox.Controls.Add(ClassesRectsListBox);
            ClassesRectsGroupBox.Controls.Add(ClassesRectColorTextBox);
            ClassesRectsGroupBox.Controls.Add(ClassesRectWidthLabel);
            ClassesRectsGroupBox.Controls.Add(ClassesRectHeightLabel);
            ClassesRectsGroupBox.Location = new Point(10, 13);
            ClassesRectsGroupBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectsGroupBox.Name = "ClassesRectsGroupBox";
            ClassesRectsGroupBox.Padding = new Padding(3, 2, 3, 2);
            ClassesRectsGroupBox.Size = new Size(480, 320);
            ClassesRectsGroupBox.TabIndex = 0;
            ClassesRectsGroupBox.TabStop = false;
            ClassesRectsGroupBox.Text = "Rectangles";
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
            // ClassesRectIDTextBox
            // 
            ClassesRectIDTextBox.Location = new Point(204, 35);
            ClassesRectIDTextBox.Name = "ClassesRectIDTextBox";
            ClassesRectIDTextBox.ReadOnly = true;
            ClassesRectIDTextBox.Size = new Size(180, 23);
            ClassesRectIDTextBox.TabIndex = 10;
            ClassesRectIDTextBox.Text = "0";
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
            // ClassesRectCenterTextBox
            // 
            ClassesRectCenterTextBox.Location = new Point(204, 184);
            ClassesRectCenterTextBox.Name = "ClassesRectCenterTextBox";
            ClassesRectCenterTextBox.ReadOnly = true;
            ClassesRectCenterTextBox.Size = new Size(180, 23);
            ClassesRectCenterTextBox.TabIndex = 8;
            ClassesRectCenterTextBox.Text = "12,5; 5";
            // 
            // ClassesFindRectButton
            // 
            ClassesFindRectButton.Location = new Point(224, 274);
            ClassesFindRectButton.Margin = new Padding(3, 2, 3, 2);
            ClassesFindRectButton.Name = "ClassesFindRectButton";
            ClassesFindRectButton.Size = new Size(140, 22);
            ClassesFindRectButton.TabIndex = 7;
            ClassesFindRectButton.Text = "Find";
            ClassesFindRectButton.UseVisualStyleBackColor = true;
            ClassesFindRectButton.Click += SelectRectWithMaxWidth;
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
            // ClassesRectHeightTextBox
            // 
            ClassesRectHeightTextBox.Location = new Point(204, 133);
            ClassesRectHeightTextBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectHeightTextBox.Name = "ClassesRectHeightTextBox";
            ClassesRectHeightTextBox.Size = new Size(180, 23);
            ClassesRectHeightTextBox.TabIndex = 1;
            ClassesRectHeightTextBox.Text = "10";
            ClassesRectHeightTextBox.TextChanged += ChangeCurrentRectLengthClassesPage;
            // 
            // ClassesRectWidthTextBox
            // 
            ClassesRectWidthTextBox.Location = new Point(204, 85);
            ClassesRectWidthTextBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectWidthTextBox.Name = "ClassesRectWidthTextBox";
            ClassesRectWidthTextBox.Size = new Size(180, 23);
            ClassesRectWidthTextBox.TabIndex = 2;
            ClassesRectWidthTextBox.Text = "25";
            ClassesRectWidthTextBox.TextChanged += ChangeCurrentRectWidthClassesPage;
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
            ClassesRectsListBox.SelectedIndexChanged += SelectRectangleClassesPage;
            // 
            // ClassesRectColorTextBox
            // 
            ClassesRectColorTextBox.Location = new Point(204, 234);
            ClassesRectColorTextBox.Margin = new Padding(3, 2, 3, 2);
            ClassesRectColorTextBox.Name = "ClassesRectColorTextBox";
            ClassesRectColorTextBox.Size = new Size(180, 23);
            ClassesRectColorTextBox.TabIndex = 3;
            ClassesRectColorTextBox.Text = "Orange";
            ClassesRectColorTextBox.TextChanged += ChangeCurrentRectColorClassesPage;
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
            // ClassesRectHeightLabel
            // 
            ClassesRectHeightLabel.AutoSize = true;
            ClassesRectHeightLabel.Location = new Point(204, 116);
            ClassesRectHeightLabel.Name = "ClassesRectHeightLabel";
            ClassesRectHeightLabel.Size = new Size(46, 15);
            ClassesRectHeightLabel.TabIndex = 4;
            ClassesRectHeightLabel.Text = "Height:";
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
            EnumsPage.Size = new Size(976, 533);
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
            SeasonHandleGroupBox.Size = new Size(504, 146);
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
            WeeklyParsingGroupBox.Size = new Size(448, 146);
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
            MinimumSize = new Size(645, 598);
            Name = "MainForm";
            Text = "Programming";
            RectanglesPage.ResumeLayout(false);
            RectanglesPageLayoutPanel.ResumeLayout(false);
            RectanglesPageLayoutPanel.PerformLayout();
            SelectedRectLayoutPanel.ResumeLayout(false);
            SelectedRectPanel.ResumeLayout(false);
            SelectedRectPanel.PerformLayout();
            ClassesPage.ResumeLayout(false);
            FilmsGroupBox.ResumeLayout(false);
            FilmsGroupBox.PerformLayout();
            ClassesRectsGroupBox.ResumeLayout(false);
            ClassesRectsGroupBox.PerformLayout();
            EnumsPage.ResumeLayout(false);
            SeasonHandleGroupBox.ResumeLayout(false);
            SeasonHandleGroupBox.PerformLayout();
            WeeklyParsingGroupBox.ResumeLayout(false);
            WeeklyParsingGroupBox.PerformLayout();
            EnumElementsGroupBox.ResumeLayout(false);
            EnumElementsGroupBox.PerformLayout();
            TabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage RectanglesPage;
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
        private GroupBox ClassesRectsGroupBox;
        private Label ClassesRectIDLabel;
        private TextBox ClassesRectIDTextBox;
        private Label ClassesRectCenterLabel;
        private TextBox ClassesRectCenterTextBox;
        private Button ClassesFindRectButton;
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
        private TableLayoutPanel RectanglesPageLayoutPanel;
        private Panel CanvasPanel;
        private Label SelectedRectLabel;
        private Label RectHeightLabel;
        private TextBox RectYTextBox;
        private TextBox RectIDTextBox;
        private Label RectIDLabel;
        private Label RectWidthLabel;
        private TextBox RectXTextBox;
        private TextBox RectWidthTextBox;
        private Label RectXLabel;
        private Label RectYLabel;
        private TextBox RectHeightTextBox;
        private Button DeleteRectButton;
        private Button AddRectButton;
        private ListBox RectsListBox;
        private Label RectListLabel;
        private TableLayoutPanel SelectedRectLayoutPanel;
        private Panel SelectedRectPanel;
    }
}
