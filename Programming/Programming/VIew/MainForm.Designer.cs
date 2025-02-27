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
            RectanglesGroupBox = new GroupBox();
            FindRectButton = new Button();
            RectColorLabel = new Label();
            RectWidthLabel = new Label();
            RectLengthLabel = new Label();
            RectColorTextBox = new TextBox();
            RectWidthTextBox = new TextBox();
            RectLengthTextBox = new TextBox();
            RectListBox = new ListBox();
            TabControl.SuspendLayout();
            EnumsPage.SuspendLayout();
            SeasonHandleGroupBox.SuspendLayout();
            WeeklyParsingGroupBox.SuspendLayout();
            EnumElementsGroupBox.SuspendLayout();
            ClassesPage.SuspendLayout();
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
            RectanglesGroupBox.Controls.Add(FindRectButton);
            RectanglesGroupBox.Controls.Add(RectColorLabel);
            RectanglesGroupBox.Controls.Add(RectWidthLabel);
            RectanglesGroupBox.Controls.Add(RectLengthLabel);
            RectanglesGroupBox.Controls.Add(RectColorTextBox);
            RectanglesGroupBox.Controls.Add(RectWidthTextBox);
            RectanglesGroupBox.Controls.Add(RectLengthTextBox);
            RectanglesGroupBox.Controls.Add(RectListBox);
            RectanglesGroupBox.Location = new Point(23, 23);
            RectanglesGroupBox.Margin = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Name = "RectanglesGroupBox";
            RectanglesGroupBox.Padding = new Padding(3, 2, 3, 2);
            RectanglesGroupBox.Size = new Size(416, 225);
            RectanglesGroupBox.TabIndex = 0;
            RectanglesGroupBox.TabStop = false;
            RectanglesGroupBox.Text = "Rectangles";
            // 
            // FindRectButton
            // 
            FindRectButton.Location = new Point(199, 181);
            FindRectButton.Margin = new Padding(3, 2, 3, 2);
            FindRectButton.Name = "FindRectButton";
            FindRectButton.Size = new Size(122, 22);
            FindRectButton.TabIndex = 7;
            FindRectButton.Text = "Find";
            FindRectButton.UseVisualStyleBackColor = true;
            FindRectButton.Click += SelectRectWithMaxWidth;
            // 
            // RectColorLabel
            // 
            RectColorLabel.AutoSize = true;
            RectColorLabel.Location = new Point(199, 119);
            RectColorLabel.Name = "RectColorLabel";
            RectColorLabel.Size = new Size(39, 15);
            RectColorLabel.TabIndex = 6;
            RectColorLabel.Text = "Color:";
            // 
            // RectWidthLabel
            // 
            RectWidthLabel.AutoSize = true;
            RectWidthLabel.Location = new Point(199, 68);
            RectWidthLabel.Name = "RectWidthLabel";
            RectWidthLabel.Size = new Size(42, 15);
            RectWidthLabel.TabIndex = 5;
            RectWidthLabel.Text = "Width:";
            // 
            // RectLengthLabel
            // 
            RectLengthLabel.AutoSize = true;
            RectLengthLabel.Location = new Point(199, 18);
            RectLengthLabel.Name = "RectLengthLabel";
            RectLengthLabel.Size = new Size(47, 15);
            RectLengthLabel.TabIndex = 4;
            RectLengthLabel.Text = "Length:";
            // 
            // RectColorTextBox
            // 
            RectColorTextBox.Location = new Point(199, 136);
            RectColorTextBox.Margin = new Padding(3, 2, 3, 2);
            RectColorTextBox.Name = "RectColorTextBox";
            RectColorTextBox.Size = new Size(123, 23);
            RectColorTextBox.TabIndex = 3;
            RectColorTextBox.Text = "Orange";
            RectColorTextBox.TextChanged += ChangeCurrentRectColor;
            // 
            // RectWidthTextBox
            // 
            RectWidthTextBox.Location = new Point(199, 86);
            RectWidthTextBox.Margin = new Padding(3, 2, 3, 2);
            RectWidthTextBox.Name = "RectWidthTextBox";
            RectWidthTextBox.Size = new Size(123, 23);
            RectWidthTextBox.TabIndex = 2;
            RectWidthTextBox.Text = "25";
            RectWidthTextBox.TextChanged += ChangeCurrentRectWidth;
            // 
            // RectLengthTextBox
            // 
            RectLengthTextBox.Location = new Point(199, 35);
            RectLengthTextBox.Margin = new Padding(3, 2, 3, 2);
            RectLengthTextBox.Name = "RectLengthTextBox";
            RectLengthTextBox.Size = new Size(123, 23);
            RectLengthTextBox.TabIndex = 1;
            RectLengthTextBox.Text = "10";
            RectLengthTextBox.TextChanged += ChangeCurrentRectLength;
            // 
            // RectListBox
            // 
            RectListBox.FormattingEnabled = true;
            RectListBox.ItemHeight = 15;
            RectListBox.Location = new Point(5, 20);
            RectListBox.Margin = new Padding(3, 2, 3, 2);
            RectListBox.Name = "RectListBox";
            RectListBox.Size = new Size(169, 184);
            RectListBox.TabIndex = 0;
            RectListBox.SelectedIndexChanged += SelectRectangle;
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
        private Label RectLengthLabel;
        private TextBox RectColorTextBox;
        private TextBox RectWidthTextBox;
        private TextBox RectLengthTextBox;
        private Button FindRectButton;
    }
}
