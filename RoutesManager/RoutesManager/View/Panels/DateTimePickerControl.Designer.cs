namespace RoutesManager.View.Panels
{
    partial class DateTimePickerControl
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
            DatePicker = new DateTimePicker();
            TimePicker = new DateTimePicker();
            SuspendLayout();
            // 
            // DatePicker
            // 
            DatePicker.Dock = DockStyle.Top;
            DatePicker.Location = new Point(0, 0);
            DatePicker.MaxDate = new DateTime(3000, 12, 31, 0, 0, 0, 0);
            DatePicker.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            DatePicker.Name = "DatePicker";
            DatePicker.Size = new Size(151, 23);
            DatePicker.TabIndex = 0;
            DatePicker.ValueChanged += DateTimePicker_ValueChanged;
            // 
            // TimePicker
            // 
            TimePicker.Font = new Font("Segoe UI", 10F);
            TimePicker.Format = DateTimePickerFormat.Custom;
            TimePicker.Location = new Point(0, 29);
            TimePicker.Name = "TimePicker";
            TimePicker.ShowUpDown = true;
            TimePicker.Size = new Size(88, 25);
            TimePicker.TabIndex = 1;
            TimePicker.ValueChanged += DateTimePicker_ValueChanged;
            // 
            // DateTimePickerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TimePicker);
            Controls.Add(DatePicker);
            Name = "DateTimePickerControl";
            Size = new Size(151, 64);
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker DatePicker;
        private DateTimePicker TimePicker;
    }
}
