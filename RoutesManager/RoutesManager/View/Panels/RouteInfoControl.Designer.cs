namespace RoutesManager.View.Panels
{
    partial class RouteInfoControl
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
            ToTextBox = new TextBox();
            FromTextBox = new TextBox();
            AcceptButton = new Button();
            CancelButton = new Button();
            EditRouteButton = new Button();
            ArrowLabel = new Label();
            dateTimePickerControl1 = new DateTimePickerControl();
            dateTimePickerControl2 = new DateTimePickerControl();
            FlightTimeTextBox = new TextBox();
            FlightTimeLabel = new Label();
            SuspendLayout();
            // 
            // ToTextBox
            // 
            ToTextBox.Font = new Font("Segoe UI", 10F);
            ToTextBox.Location = new Point(316, 12);
            ToTextBox.Margin = new Padding(3, 2, 3, 2);
            ToTextBox.Name = "ToTextBox";
            ToTextBox.Size = new Size(151, 25);
            ToTextBox.TabIndex = 13;
            ToTextBox.Text = "Vladivostok";
            // 
            // FromTextBox
            // 
            FromTextBox.Font = new Font("Segoe UI", 10F);
            FromTextBox.Location = new Point(13, 12);
            FromTextBox.Margin = new Padding(3, 2, 3, 2);
            FromTextBox.Name = "FromTextBox";
            FromTextBox.Size = new Size(151, 25);
            FromTextBox.TabIndex = 12;
            FromTextBox.Text = "Moscow";
            // 
            // AcceptButton
            // 
            AcceptButton.Location = new Point(142, 134);
            AcceptButton.Name = "AcceptButton";
            AcceptButton.Size = new Size(121, 23);
            AcceptButton.TabIndex = 23;
            AcceptButton.Text = "Accept Changes";
            AcceptButton.UseVisualStyleBackColor = true;
            AcceptButton.Click += AcceptButton_Click;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(269, 134);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(67, 23);
            CancelButton.TabIndex = 24;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // EditRouteButton
            // 
            EditRouteButton.Location = new Point(223, 134);
            EditRouteButton.Name = "EditRouteButton";
            EditRouteButton.Size = new Size(75, 23);
            EditRouteButton.TabIndex = 25;
            EditRouteButton.Text = "Edit";
            EditRouteButton.UseVisualStyleBackColor = true;
            // 
            // ArrowLabel
            // 
            ArrowLabel.AutoSize = true;
            ArrowLabel.Font = new Font("Segoe UI", 14F);
            ArrowLabel.Location = new Point(223, 12);
            ArrowLabel.Name = "ArrowLabel";
            ArrowLabel.Size = new Size(33, 25);
            ArrowLabel.TabIndex = 27;
            ArrowLabel.Text = "->";
            // 
            // dateTimePickerControl1
            // 
            dateTimePickerControl1.Location = new Point(13, 42);
            dateTimePickerControl1.Name = "dateTimePickerControl1";
            dateTimePickerControl1.Size = new Size(151, 64);
            dateTimePickerControl1.TabIndex = 29;
            dateTimePickerControl1.Value = new DateTime(2025, 5, 23, 18, 16, 40, 7);
            // 
            // dateTimePickerControl2
            // 
            dateTimePickerControl2.Location = new Point(316, 42);
            dateTimePickerControl2.Name = "dateTimePickerControl2";
            dateTimePickerControl2.Size = new Size(151, 64);
            dateTimePickerControl2.TabIndex = 30;
            dateTimePickerControl2.Value = new DateTime(2025, 5, 23, 18, 16, 40, 7);
            // 
            // FlightTimeTextBox
            // 
            FlightTimeTextBox.Font = new Font("Segoe UI", 11F);
            FlightTimeTextBox.Location = new Point(234, 69);
            FlightTimeTextBox.Name = "FlightTimeTextBox";
            FlightTimeTextBox.ReadOnly = true;
            FlightTimeTextBox.Size = new Size(47, 27);
            FlightTimeTextBox.TabIndex = 31;
            FlightTimeTextBox.Text = "6:30";
            // 
            // FlightTimeLabel
            // 
            FlightTimeLabel.AutoSize = true;
            FlightTimeLabel.Location = new Point(177, 76);
            FlightTimeLabel.Name = "FlightTimeLabel";
            FlightTimeLabel.Size = new Size(51, 15);
            FlightTimeLabel.TabIndex = 32;
            FlightTimeLabel.Text = "In flight:";
            // 
            // RouteInfoControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(FlightTimeLabel);
            Controls.Add(FlightTimeTextBox);
            Controls.Add(dateTimePickerControl2);
            Controls.Add(dateTimePickerControl1);
            Controls.Add(ArrowLabel);
            Controls.Add(EditRouteButton);
            Controls.Add(CancelButton);
            Controls.Add(AcceptButton);
            Controls.Add(ToTextBox);
            Controls.Add(FromTextBox);
            Name = "RouteInfoControl";
            Size = new Size(485, 167);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox ToTextBox;
        private TextBox FromTextBox;
        private Button AcceptButton;
        private Button CancelButton;
        private Button EditRouteButton;
        private Label ArrowLabel;
        private DateTimePickerControl dateTimePickerControl1;
        private DateTimePickerControl dateTimePickerControl2;
        private TextBox FlightTimeTextBox;
        private Label FlightTimeLabel;
    }
}
