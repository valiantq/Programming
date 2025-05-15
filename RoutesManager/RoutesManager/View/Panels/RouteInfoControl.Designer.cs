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
            RouteTypeComboBox = new ComboBox();
            TakeOffDatePicker = new DateTimePicker();
            RouteTypeLabel = new Label();
            FlightTimeLabel = new Label();
            TakeOffTimeLabel = new Label();
            ToLabel = new Label();
            FromLabel = new Label();
            FlightTimeTextBox = new TextBox();
            ToTextBox = new TextBox();
            FromTextBox = new TextBox();
            TakeOffTimePicker = new DateTimePicker();
            SuspendLayout();
            // 
            // RouteTypeComboBox
            // 
            RouteTypeComboBox.FormattingEnabled = true;
            RouteTypeComboBox.Location = new Point(95, 161);
            RouteTypeComboBox.Name = "RouteTypeComboBox";
            RouteTypeComboBox.Size = new Size(216, 23);
            RouteTypeComboBox.TabIndex = 21;
            // 
            // TakeOffDatePicker
            // 
            TakeOffDatePicker.Location = new Point(95, 95);
            TakeOffDatePicker.MaxDate = new DateTime(3000, 12, 31, 0, 0, 0, 0);
            TakeOffDatePicker.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            TakeOffDatePicker.Name = "TakeOffDatePicker";
            TakeOffDatePicker.Size = new Size(141, 23);
            TakeOffDatePicker.TabIndex = 20;
            // 
            // RouteTypeLabel
            // 
            RouteTypeLabel.AutoSize = true;
            RouteTypeLabel.Location = new Point(55, 164);
            RouteTypeLabel.Name = "RouteTypeLabel";
            RouteTypeLabel.Size = new Size(34, 15);
            RouteTypeLabel.TabIndex = 19;
            RouteTypeLabel.Text = "Type:";
            // 
            // FlightTimeLabel
            // 
            FlightTimeLabel.AutoSize = true;
            FlightTimeLabel.Location = new Point(22, 130);
            FlightTimeLabel.Name = "FlightTimeLabel";
            FlightTimeLabel.Size = new Size(67, 15);
            FlightTimeLabel.TabIndex = 18;
            FlightTimeLabel.Text = "Flight time:";
            // 
            // TakeOffTimeLabel
            // 
            TakeOffTimeLabel.AutoSize = true;
            TakeOffTimeLabel.Location = new Point(38, 101);
            TakeOffTimeLabel.Name = "TakeOffTimeLabel";
            TakeOffTimeLabel.Size = new Size(51, 15);
            TakeOffTimeLabel.TabIndex = 17;
            TakeOffTimeLabel.Text = "Take off:";
            // 
            // ToLabel
            // 
            ToLabel.AutoSize = true;
            ToLabel.Location = new Point(67, 65);
            ToLabel.Name = "ToLabel";
            ToLabel.Size = new Size(22, 15);
            ToLabel.TabIndex = 16;
            ToLabel.Text = "To:";
            // 
            // FromLabel
            // 
            FromLabel.AutoSize = true;
            FromLabel.Location = new Point(51, 31);
            FromLabel.Name = "FromLabel";
            FromLabel.Size = new Size(38, 15);
            FromLabel.TabIndex = 15;
            FromLabel.Text = "From:";
            // 
            // FlightTimeTextBox
            // 
            FlightTimeTextBox.Location = new Point(95, 127);
            FlightTimeTextBox.Margin = new Padding(3, 2, 3, 2);
            FlightTimeTextBox.Name = "FlightTimeTextBox";
            FlightTimeTextBox.Size = new Size(216, 23);
            FlightTimeTextBox.TabIndex = 14;
            // 
            // ToTextBox
            // 
            ToTextBox.Location = new Point(95, 62);
            ToTextBox.Margin = new Padding(3, 2, 3, 2);
            ToTextBox.Name = "ToTextBox";
            ToTextBox.Size = new Size(216, 23);
            ToTextBox.TabIndex = 13;
            ToTextBox.Text = "Vladivostok";
            ToTextBox.TextChanged += ToTextBox_TextChanged;
            // 
            // FromTextBox
            // 
            FromTextBox.Location = new Point(95, 28);
            FromTextBox.Margin = new Padding(3, 2, 3, 2);
            FromTextBox.Name = "FromTextBox";
            FromTextBox.Size = new Size(216, 23);
            FromTextBox.TabIndex = 12;
            FromTextBox.Text = "Moscow";
            FromTextBox.TextChanged += FromTextBox_TextChanged;
            // 
            // TakeOffTimePicker
            // 
            TakeOffTimePicker.Format = DateTimePickerFormat.Time;
            TakeOffTimePicker.Location = new Point(242, 95);
            TakeOffTimePicker.MaxDate = new DateTime(3000, 12, 31, 0, 0, 0, 0);
            TakeOffTimePicker.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            TakeOffTimePicker.Name = "TakeOffTimePicker";
            TakeOffTimePicker.Size = new Size(69, 23);
            TakeOffTimePicker.TabIndex = 22;
            // 
            // RouteInfoControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(TakeOffTimePicker);
            Controls.Add(RouteTypeComboBox);
            Controls.Add(TakeOffDatePicker);
            Controls.Add(RouteTypeLabel);
            Controls.Add(FlightTimeLabel);
            Controls.Add(TakeOffTimeLabel);
            Controls.Add(ToLabel);
            Controls.Add(FromLabel);
            Controls.Add(FlightTimeTextBox);
            Controls.Add(ToTextBox);
            Controls.Add(FromTextBox);
            Name = "RouteInfoControl";
            Size = new Size(484, 230);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox RouteTypeComboBox;
        private DateTimePicker TakeOffDatePicker;
        private Label RouteTypeLabel;
        private Label FlightTimeLabel;
        private Label TakeOffTimeLabel;
        private Label ToLabel;
        private Label FromLabel;
        private TextBox FlightTimeTextBox;
        private TextBox ToTextBox;
        private TextBox FromTextBox;
        private DateTimePicker TakeOffTimePicker;
    }
}
