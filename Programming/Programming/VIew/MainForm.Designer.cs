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
            groupBox1 = new GroupBox();
            TabControl.SuspendLayout();
            EnumsPage.SuspendLayout();
            SeasonHandleGroupBox.SuspendLayout();
            WeeklyParsingGroupBox.SuspendLayout();
            EnumElementsGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // TabControl
            // 
            TabControl.Controls.Add(EnumsPage);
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
            EnumsPage.BackColor = Color.Transparent;
            EnumsPage.Controls.Add(SeasonHandleGroupBox);
            EnumsPage.Controls.Add(WeeklyParsingGroupBox);
            EnumsPage.Controls.Add(EnumElementsGroupBox);
            EnumsPage.Controls.Add(groupBox1);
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
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Location = new Point(400, 380);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(164, 171);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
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
        private GroupBox groupBox1;
    }
}
