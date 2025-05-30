namespace RoutesManager.View.Panels
{
    partial class RouteEditor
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
            components = new System.ComponentModel.Container();
            ArrivalPointTextBox = new TextBox();
            DeparturePointTextBox = new TextBox();
            AcceptButton = new Button();
            CancelButton = new Button();
            EditButton = new Button();
            DepartureDateTimePicker = new DateTimePickerControl();
            FlightTimeTextBox = new TextBox();
            FlightTimeLabel = new Label();
            IsInternationalCheckBox = new CheckBox();
            MinutesLabel = new Label();
            DepartureLabel = new Label();
            ArrivalLabel = new Label();
            IdLabel = new Label();
            IdTextBox = new TextBox();
            RouteErrorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)RouteErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // ArrivalPointTextBox
            // 
            ArrivalPointTextBox.Font = new Font("Segoe UI", 10F);
            ArrivalPointTextBox.Location = new Point(260, 57);
            ArrivalPointTextBox.Margin = new Padding(3, 2, 3, 2);
            ArrivalPointTextBox.Name = "ArrivalPointTextBox";
            ArrivalPointTextBox.Size = new Size(151, 25);
            ArrivalPointTextBox.TabIndex = 13;
            ArrivalPointTextBox.Text = "Владивосток";
            ArrivalPointTextBox.TextChanged += ArrivalAirportChanged;
            // 
            // DeparturePointTextBox
            // 
            DeparturePointTextBox.Font = new Font("Segoe UI", 10F);
            DeparturePointTextBox.Location = new Point(47, 57);
            DeparturePointTextBox.Margin = new Padding(3, 2, 3, 2);
            DeparturePointTextBox.Name = "DeparturePointTextBox";
            DeparturePointTextBox.Size = new Size(151, 25);
            DeparturePointTextBox.TabIndex = 12;
            DeparturePointTextBox.Text = "Москва";
            DeparturePointTextBox.TextChanged += DepartureAirportChanged;
            // 
            // AcceptButton
            // 
            AcceptButton.Location = new Point(266, 228);
            AcceptButton.Name = "AcceptButton";
            AcceptButton.Size = new Size(121, 23);
            AcceptButton.TabIndex = 23;
            AcceptButton.Text = "Accept Changes";
            AcceptButton.UseVisualStyleBackColor = true;
            AcceptButton.Click += AcceptEditing;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(411, 228);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(67, 23);
            CancelButton.TabIndex = 24;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelEditing;
            // 
            // EditButton
            // 
            EditButton.Location = new Point(335, 224);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(87, 30);
            EditButton.TabIndex = 25;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = true;
            EditButton.Click += StartEditing;
            // 
            // DepartureDateTimePicker
            // 
            DepartureDateTimePicker.Location = new Point(46, 86);
            DepartureDateTimePicker.Name = "DepartureDateTimePicker";
            DepartureDateTimePicker.Size = new Size(151, 64);
            DepartureDateTimePicker.TabIndex = 29;
            DepartureDateTimePicker.Value = new DateTime(2025, 5, 23, 18, 16, 40, 7);
            // 
            // FlightTimeTextBox
            // 
            FlightTimeTextBox.BackColor = Color.White;
            FlightTimeTextBox.Font = new Font("Segoe UI", 10F);
            FlightTimeTextBox.Location = new Point(312, 90);
            FlightTimeTextBox.Name = "FlightTimeTextBox";
            FlightTimeTextBox.ReadOnly = true;
            FlightTimeTextBox.Size = new Size(60, 25);
            FlightTimeTextBox.TabIndex = 31;
            FlightTimeTextBox.Text = "2400";
            FlightTimeTextBox.TextAlign = HorizontalAlignment.Center;
            FlightTimeTextBox.TextChanged += FlightTimeTextBox_TextChanged;
            // 
            // FlightTimeLabel
            // 
            FlightTimeLabel.AutoSize = true;
            FlightTimeLabel.Location = new Point(260, 95);
            FlightTimeLabel.Name = "FlightTimeLabel";
            FlightTimeLabel.Size = new Size(45, 15);
            FlightTimeLabel.TabIndex = 32;
            FlightTimeLabel.Text = "В пути:";
            // 
            // IsInternationalCheckBox
            // 
            IsInternationalCheckBox.AutoSize = true;
            IsInternationalCheckBox.Location = new Point(260, 121);
            IsInternationalCheckBox.Name = "IsInternationalCheckBox";
            IsInternationalCheckBox.Size = new Size(120, 19);
            IsInternationalCheckBox.TabIndex = 33;
            IsInternationalCheckBox.Text = "Международный";
            IsInternationalCheckBox.UseVisualStyleBackColor = true;
            IsInternationalCheckBox.CheckedChanged += RouteTypeChanged;
            // 
            // MinutesLabel
            // 
            MinutesLabel.AutoSize = true;
            MinutesLabel.Location = new Point(381, 95);
            MinutesLabel.Name = "MinutesLabel";
            MinutesLabel.Size = new Size(30, 15);
            MinutesLabel.TabIndex = 36;
            MinutesLabel.Text = "мин";
            // 
            // DepartureLabel
            // 
            DepartureLabel.AutoSize = true;
            DepartureLabel.Location = new Point(46, 40);
            DepartureLabel.Name = "DepartureLabel";
            DepartureLabel.Size = new Size(83, 15);
            DepartureLabel.TabIndex = 37;
            DepartureLabel.Text = "Отправление:";
            // 
            // ArrivalLabel
            // 
            ArrivalLabel.AutoSize = true;
            ArrivalLabel.Location = new Point(260, 40);
            ArrivalLabel.Name = "ArrivalLabel";
            ArrivalLabel.Size = new Size(67, 15);
            ArrivalLabel.TabIndex = 38;
            ArrivalLabel.Text = "Прибытие:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(48, 18);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 39;
            IdLabel.Text = "ID:";
            // 
            // IdTextBox
            // 
            IdTextBox.BorderStyle = BorderStyle.None;
            IdTextBox.Location = new Point(74, 18);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(83, 16);
            IdTextBox.TabIndex = 40;
            IdTextBox.Text = "12";
            // 
            // RouteErrorProvider
            // 
            RouteErrorProvider.BlinkRate = 0;
            RouteErrorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            RouteErrorProvider.ContainerControl = this;
            // 
            // RouteEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(IdTextBox);
            Controls.Add(IdLabel);
            Controls.Add(ArrivalLabel);
            Controls.Add(DepartureLabel);
            Controls.Add(MinutesLabel);
            Controls.Add(IsInternationalCheckBox);
            Controls.Add(FlightTimeLabel);
            Controls.Add(FlightTimeTextBox);
            Controls.Add(DepartureDateTimePicker);
            Controls.Add(EditButton);
            Controls.Add(CancelButton);
            Controls.Add(AcceptButton);
            Controls.Add(ArrivalPointTextBox);
            Controls.Add(DeparturePointTextBox);
            Name = "RouteEditor";
            Size = new Size(535, 280);
            ((System.ComponentModel.ISupportInitialize)RouteErrorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox ArrivalPointTextBox;
        private TextBox DeparturePointTextBox;
        private Button AcceptButton;
        private Button CancelButton;
        private Button EditButton;
        private DateTimePickerControl DepartureDateTimePicker;
        private TextBox FlightTimeTextBox;
        private Label FlightTimeLabel;
        private CheckBox IsInternationalCheckBox;
        private Label MinutesLabel;
        private Label DepartureLabel;
        private Label ArrivalLabel;
        private Label IdLabel;
        private TextBox IdTextBox;
        private ErrorProvider RouteErrorProvider;
    }
}
