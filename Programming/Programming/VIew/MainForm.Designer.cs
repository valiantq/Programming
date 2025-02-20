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
            EnumElementsGroupBox = new GroupBox();
            label3 = new Label();
            ValuesListBoxLabel = new Label();
            EnumsListBoxLabel = new Label();
            EnumsListBox = new ListBox();
            IntValueTextBox = new TextBox();
            ValuesListBox = new ListBox();
            WeeklyParsingGroupBox = new GroupBox();
            SeasonHandleGroupBox = new GroupBox();
            TabControl.SuspendLayout();
            EnumsPage.SuspendLayout();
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
            TabControl.Size = new Size(984, 661);
            TabControl.TabIndex = 0;
            // 
            // EnumsPage
            // 
            EnumsPage.Controls.Add(SeasonHandleGroupBox);
            EnumsPage.Controls.Add(WeeklyParsingGroupBox);
            EnumsPage.Controls.Add(EnumElementsGroupBox);
            EnumsPage.Location = new Point(4, 24);
            EnumsPage.Name = "EnumsPage";
            EnumsPage.Padding = new Padding(3);
            EnumsPage.Size = new Size(976, 633);
            EnumsPage.TabIndex = 0;
            EnumsPage.Text = "Enums";
            EnumsPage.UseVisualStyleBackColor = true;
            // 
            // EnumElementsGroupBox
            // 
            EnumElementsGroupBox.Controls.Add(label3);
            EnumElementsGroupBox.Controls.Add(ValuesListBoxLabel);
            EnumElementsGroupBox.Controls.Add(EnumsListBoxLabel);
            EnumElementsGroupBox.Controls.Add(EnumsListBox);
            EnumElementsGroupBox.Controls.Add(IntValueTextBox);
            EnumElementsGroupBox.Controls.Add(ValuesListBox);
            EnumElementsGroupBox.Dock = DockStyle.Top;
            EnumElementsGroupBox.Location = new Point(3, 3);
            EnumElementsGroupBox.Name = "EnumElementsGroupBox";
            EnumElementsGroupBox.Size = new Size(970, 403);
            EnumElementsGroupBox.TabIndex = 4;
            EnumElementsGroupBox.TabStop = false;
            EnumElementsGroupBox.Text = "Enumerations";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(385, 50);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 6;
            label3.Text = "Integer value";
            // 
            // ValuesListBoxLabel
            // 
            ValuesListBoxLabel.AutoSize = true;
            ValuesListBoxLabel.Location = new Point(209, 50);
            ValuesListBoxLabel.Name = "ValuesListBoxLabel";
            ValuesListBoxLabel.Size = new Size(40, 15);
            ValuesListBoxLabel.TabIndex = 5;
            ValuesListBoxLabel.Text = "Values";
            // 
            // EnumsListBoxLabel
            // 
            EnumsListBoxLabel.AutoSize = true;
            EnumsListBoxLabel.Location = new Point(36, 50);
            EnumsListBoxLabel.Name = "EnumsListBoxLabel";
            EnumsListBoxLabel.Size = new Size(43, 15);
            EnumsListBoxLabel.TabIndex = 4;
            EnumsListBoxLabel.Text = "Enums";
            // 
            // EnumsListBox
            // 
            EnumsListBox.FormattingEnabled = true;
            EnumsListBox.ItemHeight = 15;
            EnumsListBox.Location = new Point(36, 68);
            EnumsListBox.Name = "EnumsListBox";
            EnumsListBox.ScrollAlwaysVisible = true;
            EnumsListBox.Size = new Size(142, 259);
            EnumsListBox.TabIndex = 1;
            EnumsListBox.SelectedIndexChanged += ShowEnumValues;
            // 
            // IntValueTextBox
            // 
            IntValueTextBox.Location = new Point(385, 68);
            IntValueTextBox.Name = "IntValueTextBox";
            IntValueTextBox.ReadOnly = true;
            IntValueTextBox.Size = new Size(100, 23);
            IntValueTextBox.TabIndex = 3;
            // 
            // ValuesListBox
            // 
            ValuesListBox.FormattingEnabled = true;
            ValuesListBox.ItemHeight = 15;
            ValuesListBox.Location = new Point(209, 68);
            ValuesListBox.Name = "ValuesListBox";
            ValuesListBox.ScrollAlwaysVisible = true;
            ValuesListBox.Size = new Size(142, 259);
            ValuesListBox.TabIndex = 2;
            ValuesListBox.SelectedIndexChanged += ShowIntValue;
            // 
            // WeeklyParsingGroupBox
            // 
            WeeklyParsingGroupBox.Dock = DockStyle.Left;
            WeeklyParsingGroupBox.Location = new Point(3, 406);
            WeeklyParsingGroupBox.Name = "WeeklyParsingGroupBox";
            WeeklyParsingGroupBox.Size = new Size(460, 224);
            WeeklyParsingGroupBox.TabIndex = 5;
            WeeklyParsingGroupBox.TabStop = false;
            WeeklyParsingGroupBox.Text = "Weekly Parsing";
            // 
            // SeasonHandleGroupBox
            // 
            SeasonHandleGroupBox.Dock = DockStyle.Right;
            SeasonHandleGroupBox.Location = new Point(469, 406);
            SeasonHandleGroupBox.Name = "SeasonHandleGroupBox";
            SeasonHandleGroupBox.Size = new Size(504, 224);
            SeasonHandleGroupBox.TabIndex = 6;
            SeasonHandleGroupBox.TabStop = false;
            SeasonHandleGroupBox.Text = "Season Handle";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(TabControl);
            Font = new Font("Segoe UI", 9F);
            Name = "MainForm";
            Text = "MainForm";
            TabControl.ResumeLayout(false);
            EnumsPage.ResumeLayout(false);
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
        private Label label3;
        private Label ValuesListBoxLabel;
        private Label EnumsListBoxLabel;
        private GroupBox WeeklyParsingGroupBox;
        private GroupBox SeasonHandleGroupBox;
    }
}
