namespace Programming.View.Panels
{
    partial class FilmsControl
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
            SuspendLayout();
            // 
            // FilmRateLabel
            // 
            FilmRateLabel.AutoSize = true;
            FilmRateLabel.Location = new Point(230, 192);
            FilmRateLabel.Name = "FilmRateLabel";
            FilmRateLabel.Size = new Size(50, 15);
            FilmRateLabel.TabIndex = 19;
            FilmRateLabel.Text = "Rate/10:";
            // 
            // FilmRateTextBox
            // 
            FilmRateTextBox.Location = new Point(230, 209);
            FilmRateTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmRateTextBox.Name = "FilmRateTextBox";
            FilmRateTextBox.Size = new Size(180, 23);
            FilmRateTextBox.TabIndex = 18;
            FilmRateTextBox.Text = "8.0";
            FilmRateTextBox.TextChanged += ChangeCurrentFilmRate;
            // 
            // FindFilmButton
            // 
            FindFilmButton.Location = new Point(250, 249);
            FindFilmButton.Margin = new Padding(3, 2, 3, 2);
            FindFilmButton.Name = "FindFilmButton";
            FindFilmButton.Size = new Size(140, 22);
            FindFilmButton.TabIndex = 17;
            FindFilmButton.Text = "Find";
            FindFilmButton.UseVisualStyleBackColor = true;
            FindFilmButton.Click += FindFilmMaxRate;
            // 
            // FilmReleaseYearLabel
            // 
            FilmReleaseYearLabel.AutoSize = true;
            FilmReleaseYearLabel.Location = new Point(230, 142);
            FilmReleaseYearLabel.Name = "FilmReleaseYearLabel";
            FilmReleaseYearLabel.Size = new Size(74, 15);
            FilmReleaseYearLabel.TabIndex = 16;
            FilmReleaseYearLabel.Text = "Release year:";
            // 
            // FilmDurationLabel
            // 
            FilmDurationLabel.AutoSize = true;
            FilmDurationLabel.Location = new Point(230, 92);
            FilmDurationLabel.Name = "FilmDurationLabel";
            FilmDurationLabel.Size = new Size(56, 15);
            FilmDurationLabel.TabIndex = 15;
            FilmDurationLabel.Text = "Duration:";
            // 
            // FilmTitleLabel
            // 
            FilmTitleLabel.AutoSize = true;
            FilmTitleLabel.Location = new Point(230, 41);
            FilmTitleLabel.Name = "FilmTitleLabel";
            FilmTitleLabel.Size = new Size(32, 15);
            FilmTitleLabel.TabIndex = 14;
            FilmTitleLabel.Text = "Title:";
            // 
            // FilmReleaseYearTextBox
            // 
            FilmReleaseYearTextBox.Location = new Point(230, 159);
            FilmReleaseYearTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmReleaseYearTextBox.Name = "FilmReleaseYearTextBox";
            FilmReleaseYearTextBox.Size = new Size(180, 23);
            FilmReleaseYearTextBox.TabIndex = 13;
            FilmReleaseYearTextBox.Text = "2013";
            FilmReleaseYearTextBox.TextChanged += ChangeCurrentFilmReleaseYear;
            // 
            // FilmDurationTextBox
            // 
            FilmDurationTextBox.Location = new Point(230, 109);
            FilmDurationTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmDurationTextBox.Name = "FilmDurationTextBox";
            FilmDurationTextBox.Size = new Size(180, 23);
            FilmDurationTextBox.TabIndex = 12;
            FilmDurationTextBox.Text = "7249";
            FilmDurationTextBox.TextChanged += ChangeCurrentFilmDuration;
            // 
            // FilmTitleTextBox
            // 
            FilmTitleTextBox.Location = new Point(230, 58);
            FilmTitleTextBox.Margin = new Padding(3, 2, 3, 2);
            FilmTitleTextBox.Name = "FilmTitleTextBox";
            FilmTitleTextBox.Size = new Size(180, 23);
            FilmTitleTextBox.TabIndex = 11;
            FilmTitleTextBox.Text = "The Wolf of Wall Street";
            FilmTitleTextBox.TextChanged += ChangeCurrentFilmTitle;
            // 
            // FilmsListBox
            // 
            FilmsListBox.FormattingEnabled = true;
            FilmsListBox.ItemHeight = 15;
            FilmsListBox.Location = new Point(36, 43);
            FilmsListBox.Margin = new Padding(3, 2, 3, 2);
            FilmsListBox.Name = "FilmsListBox";
            FilmsListBox.Size = new Size(172, 229);
            FilmsListBox.TabIndex = 10;
            FilmsListBox.SelectedIndexChanged += SelectFilm;
            // 
            // FilmsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(FilmRateLabel);
            Controls.Add(FilmRateTextBox);
            Controls.Add(FindFilmButton);
            Controls.Add(FilmReleaseYearLabel);
            Controls.Add(FilmDurationLabel);
            Controls.Add(FilmTitleLabel);
            Controls.Add(FilmReleaseYearTextBox);
            Controls.Add(FilmDurationTextBox);
            Controls.Add(FilmTitleTextBox);
            Controls.Add(FilmsListBox);
            Name = "FilmsControl";
            Size = new Size(464, 323);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
    }
}
