namespace Programming.View.Panels
{
    partial class EnumsListControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            IntValueLabel = new Label();
            EnumsListBox = new ListBox();
            ValuesListBoxLabel = new Label();
            EnumsListBoxLabel = new Label();
            IntValueTextBox = new TextBox();
            ValuesListBox = new ListBox();
            SuspendLayout();
            // 
            // IntValueLabel
            // 
            IntValueLabel.AutoSize = true;
            IntValueLabel.Location = new Point(494, 28);
            IntValueLabel.Name = "IntValueLabel";
            IntValueLabel.Size = new Size(55, 15);
            IntValueLabel.TabIndex = 12;
            IntValueLabel.Text = "Int value:";
            // 
            // EnumsListBox
            // 
            EnumsListBox.FormattingEnabled = true;
            EnumsListBox.ItemHeight = 15;
            EnumsListBox.Location = new Point(36, 46);
            EnumsListBox.Name = "EnumsListBox";
            EnumsListBox.ScrollAlwaysVisible = true;
            EnumsListBox.Size = new Size(214, 274);
            EnumsListBox.TabIndex = 7;
            EnumsListBox.SelectedIndexChanged += ShowEnumValues;
            // 
            // ValuesListBoxLabel
            // 
            ValuesListBoxLabel.AutoSize = true;
            ValuesListBoxLabel.Location = new Point(276, 28);
            ValuesListBoxLabel.Name = "ValuesListBoxLabel";
            ValuesListBoxLabel.Size = new Size(81, 15);
            ValuesListBoxLabel.TabIndex = 11;
            ValuesListBoxLabel.Text = "Choose value:";
            // 
            // EnumsListBoxLabel
            // 
            EnumsListBoxLabel.AutoSize = true;
            EnumsListBoxLabel.Location = new Point(36, 28);
            EnumsListBoxLabel.Name = "EnumsListBoxLabel";
            EnumsListBoxLabel.Size = new Size(121, 15);
            EnumsListBoxLabel.TabIndex = 10;
            EnumsListBoxLabel.Text = "Choose enumeration:";
            // 
            // IntValueTextBox
            // 
            IntValueTextBox.Location = new Point(494, 46);
            IntValueTextBox.Name = "IntValueTextBox";
            IntValueTextBox.ReadOnly = true;
            IntValueTextBox.Size = new Size(100, 23);
            IntValueTextBox.TabIndex = 9;
            // 
            // ValuesListBox
            // 
            ValuesListBox.FormattingEnabled = true;
            ValuesListBox.ItemHeight = 15;
            ValuesListBox.Location = new Point(276, 46);
            ValuesListBox.Name = "ValuesListBox";
            ValuesListBox.ScrollAlwaysVisible = true;
            ValuesListBox.Size = new Size(191, 274);
            ValuesListBox.TabIndex = 8;
            ValuesListBox.SelectedIndexChanged += ShowIntValue;
            // 
            // EnumsListControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(IntValueLabel);
            Controls.Add(EnumsListBox);
            Controls.Add(ValuesListBoxLabel);
            Controls.Add(EnumsListBoxLabel);
            Controls.Add(IntValueTextBox);
            Controls.Add(ValuesListBox);
            Name = "EnumsListControl";
            Size = new Size(956, 355);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IntValueLabel;
        private ListBox EnumsListBox;
        private Label ValuesListBoxLabel;
        private Label EnumsListBoxLabel;
        private TextBox IntValueTextBox;
        private ListBox ValuesListBox;
    }
}
