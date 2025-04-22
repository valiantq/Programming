namespace Programming.View.Panels
{
    partial class SeasonHandleControl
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
            SeasonHandleButton = new Button();
            SeasonHandleLabel = new Label();
            SeasonHandleComboBox = new ComboBox();
            SuspendLayout();
            // 
            // SeasonHandleButton
            // 
            SeasonHandleButton.Location = new Point(287, 54);
            SeasonHandleButton.Name = "SeasonHandleButton";
            SeasonHandleButton.Size = new Size(75, 23);
            SeasonHandleButton.TabIndex = 5;
            SeasonHandleButton.Text = "Go!";
            SeasonHandleButton.UseVisualStyleBackColor = true;
            SeasonHandleButton.Click += ChangeSeason;
            // 
            // SeasonHandleLabel
            // 
            SeasonHandleLabel.AutoSize = true;
            SeasonHandleLabel.Location = new Point(78, 36);
            SeasonHandleLabel.Name = "SeasonHandleLabel";
            SeasonHandleLabel.Size = new Size(89, 15);
            SeasonHandleLabel.TabIndex = 4;
            SeasonHandleLabel.Text = "Choose season:";
            // 
            // SeasonHandleComboBox
            // 
            SeasonHandleComboBox.FormattingEnabled = true;
            SeasonHandleComboBox.Location = new Point(78, 54);
            SeasonHandleComboBox.Name = "SeasonHandleComboBox";
            SeasonHandleComboBox.Size = new Size(203, 23);
            SeasonHandleComboBox.TabIndex = 3;
            SeasonHandleComboBox.Text = "Spring";
            // 
            // SeasonHandleControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SeasonHandleButton);
            Controls.Add(SeasonHandleLabel);
            Controls.Add(SeasonHandleComboBox);
            Name = "SeasonHandleControl";
            Size = new Size(468, 129);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button SeasonHandleButton;
        private Label SeasonHandleLabel;
        private ComboBox SeasonHandleComboBox;
    }
}
