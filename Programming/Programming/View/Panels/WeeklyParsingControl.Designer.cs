namespace Programming.View.Panels
{
    partial class WeeklyParsingControl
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
            WeekdayParsingResultLabel = new Label();
            WeekdayParsingLabel = new Label();
            WeekdayParsingButton = new Button();
            WeekdayParsingTextBox = new TextBox();
            SuspendLayout();
            // 
            // WeekdayParsingResultLabel
            // 
            WeekdayParsingResultLabel.AutoSize = true;
            WeekdayParsingResultLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            WeekdayParsingResultLabel.ForeColor = SystemColors.GrayText;
            WeekdayParsingResultLabel.Location = new Point(43, 90);
            WeekdayParsingResultLabel.Name = "WeekdayParsingResultLabel";
            WeekdayParsingResultLabel.Size = new Size(179, 15);
            WeekdayParsingResultLabel.TabIndex = 7;
            WeekdayParsingResultLabel.Text = "Это день недели (Tuesday = 1)";
            // 
            // WeekdayParsingLabel
            // 
            WeekdayParsingLabel.AutoSize = true;
            WeekdayParsingLabel.Location = new Point(43, 33);
            WeekdayParsingLabel.Name = "WeekdayParsingLabel";
            WeekdayParsingLabel.Size = new Size(125, 15);
            WeekdayParsingLabel.TabIndex = 6;
            WeekdayParsingLabel.Text = "Type value for parsing:";
            // 
            // WeekdayParsingButton
            // 
            WeekdayParsingButton.Location = new Point(326, 50);
            WeekdayParsingButton.Name = "WeekdayParsingButton";
            WeekdayParsingButton.Size = new Size(75, 23);
            WeekdayParsingButton.TabIndex = 5;
            WeekdayParsingButton.Text = "Parse";
            WeekdayParsingButton.UseVisualStyleBackColor = true;
            WeekdayParsingButton.Click += ParseWeekday;
            // 
            // WeekdayParsingTextBox
            // 
            WeekdayParsingTextBox.Location = new Point(43, 51);
            WeekdayParsingTextBox.Name = "WeekdayParsingTextBox";
            WeekdayParsingTextBox.Size = new Size(277, 23);
            WeekdayParsingTextBox.TabIndex = 4;
            WeekdayParsingTextBox.Text = "Tuesday";
            // 
            // WeeklyParsingControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(WeekdayParsingResultLabel);
            Controls.Add(WeekdayParsingLabel);
            Controls.Add(WeekdayParsingButton);
            Controls.Add(WeekdayParsingTextBox);
            Name = "WeeklyParsingControl";
            Size = new Size(442, 124);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label WeekdayParsingResultLabel;
        private Label WeekdayParsingLabel;
        private Button WeekdayParsingButton;
        private TextBox WeekdayParsingTextBox;
    }
}
