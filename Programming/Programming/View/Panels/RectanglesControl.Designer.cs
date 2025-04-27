namespace Programming.View.Panels
{
    partial class RectanglesControl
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
            RectIDLabel = new Label();
            RectIDTextBox = new TextBox();
            RectCenterLabel = new Label();
            RectCenterTextBox = new TextBox();
            FindButton = new Button();
            RectColorLabel = new Label();
            RectHeightTextBox = new TextBox();
            RectWidthTextBox = new TextBox();
            RectsListBox = new ListBox();
            RectColorTextBox = new TextBox();
            RectWidthLabel = new Label();
            RectHeightLabel = new Label();
            SuspendLayout();
            // 
            // RectIDLabel
            // 
            RectIDLabel.AutoSize = true;
            RectIDLabel.Location = new Point(233, 19);
            RectIDLabel.Name = "RectIDLabel";
            RectIDLabel.Size = new Size(21, 15);
            RectIDLabel.TabIndex = 23;
            RectIDLabel.Text = "ID:";
            // 
            // RectIDTextBox
            // 
            RectIDTextBox.Location = new Point(233, 37);
            RectIDTextBox.Name = "RectIDTextBox";
            RectIDTextBox.ReadOnly = true;
            RectIDTextBox.Size = new Size(180, 23);
            RectIDTextBox.TabIndex = 22;
            RectIDTextBox.Text = "0";
            // 
            // RectCenterLabel
            // 
            RectCenterLabel.AutoSize = true;
            RectCenterLabel.Location = new Point(233, 169);
            RectCenterLabel.Name = "RectCenterLabel";
            RectCenterLabel.Size = new Size(45, 15);
            RectCenterLabel.TabIndex = 21;
            RectCenterLabel.Text = "Center:";
            // 
            // RectCenterTextBox
            // 
            RectCenterTextBox.Location = new Point(233, 186);
            RectCenterTextBox.Name = "RectCenterTextBox";
            RectCenterTextBox.ReadOnly = true;
            RectCenterTextBox.Size = new Size(180, 23);
            RectCenterTextBox.TabIndex = 20;
            RectCenterTextBox.Text = "12,5; 5";
            // 
            // FindButton
            // 
            FindButton.Location = new Point(253, 276);
            FindButton.Margin = new Padding(3, 2, 3, 2);
            FindButton.Name = "FindButton";
            FindButton.Size = new Size(140, 22);
            FindButton.TabIndex = 19;
            FindButton.Text = "Find";
            FindButton.UseVisualStyleBackColor = true;
            FindButton.Click += SelectRectWithMaxWidth;
            // 
            // RectColorLabel
            // 
            RectColorLabel.AutoSize = true;
            RectColorLabel.Location = new Point(233, 219);
            RectColorLabel.Name = "RectColorLabel";
            RectColorLabel.Size = new Size(39, 15);
            RectColorLabel.TabIndex = 18;
            RectColorLabel.Text = "Color:";
            // 
            // RectHeightTextBox
            // 
            RectHeightTextBox.Location = new Point(233, 135);
            RectHeightTextBox.Margin = new Padding(3, 2, 3, 2);
            RectHeightTextBox.Name = "RectHeightTextBox";
            RectHeightTextBox.Size = new Size(180, 23);
            RectHeightTextBox.TabIndex = 13;
            RectHeightTextBox.Text = "10";
            RectHeightTextBox.TextChanged += ChangeCurrentRectLength;
            // 
            // RectWidthTextBox
            // 
            RectWidthTextBox.Location = new Point(233, 87);
            RectWidthTextBox.Margin = new Padding(3, 2, 3, 2);
            RectWidthTextBox.Name = "RectWidthTextBox";
            RectWidthTextBox.Size = new Size(180, 23);
            RectWidthTextBox.TabIndex = 14;
            RectWidthTextBox.Text = "25";
            RectWidthTextBox.TextChanged += ChangeCurrentRectWidth;
            // 
            // RectsListBox
            // 
            RectsListBox.FormattingEnabled = true;
            RectsListBox.ItemHeight = 15;
            RectsListBox.Location = new Point(34, 30);
            RectsListBox.Margin = new Padding(3, 2, 3, 2);
            RectsListBox.Name = "RectsListBox";
            RectsListBox.Size = new Size(172, 229);
            RectsListBox.TabIndex = 12;
            RectsListBox.SelectedIndexChanged += SelectRectangle;
            // 
            // RectColorTextBox
            // 
            RectColorTextBox.Location = new Point(233, 236);
            RectColorTextBox.Margin = new Padding(3, 2, 3, 2);
            RectColorTextBox.Name = "RectColorTextBox";
            RectColorTextBox.Size = new Size(180, 23);
            RectColorTextBox.TabIndex = 15;
            RectColorTextBox.Text = "Orange";
            RectColorTextBox.TextChanged += ChangeCurrentRectColor;
            // 
            // RectWidthLabel
            // 
            RectWidthLabel.AutoSize = true;
            RectWidthLabel.Location = new Point(233, 70);
            RectWidthLabel.Name = "RectWidthLabel";
            RectWidthLabel.Size = new Size(42, 15);
            RectWidthLabel.TabIndex = 17;
            RectWidthLabel.Text = "Width:";
            // 
            // RectHeightLabel
            // 
            RectHeightLabel.AutoSize = true;
            RectHeightLabel.Location = new Point(233, 118);
            RectHeightLabel.Name = "RectHeightLabel";
            RectHeightLabel.Size = new Size(46, 15);
            RectHeightLabel.TabIndex = 16;
            RectHeightLabel.Text = "Height:";
            // 
            // RectanglesControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(RectIDLabel);
            Controls.Add(RectIDTextBox);
            Controls.Add(RectCenterLabel);
            Controls.Add(RectCenterTextBox);
            Controls.Add(FindButton);
            Controls.Add(RectColorLabel);
            Controls.Add(RectHeightTextBox);
            Controls.Add(RectWidthTextBox);
            Controls.Add(RectsListBox);
            Controls.Add(RectColorTextBox);
            Controls.Add(RectWidthLabel);
            Controls.Add(RectHeightLabel);
            Margin = new Padding(3, 2, 3, 2);
            Name = "RectanglesControl";
            Size = new Size(474, 321);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label RectIDLabel;
        private TextBox RectIDTextBox;
        private Label RectCenterLabel;
        private TextBox RectCenterTextBox;
        private Button FindButton;
        private Label RectColorLabel;
        private TextBox RectHeightTextBox;
        private TextBox RectWidthTextBox;
        private ListBox RectsListBox;
        private TextBox RectColorTextBox;
        private Label RectWidthLabel;
        private Label RectHeightLabel;
    }
}
