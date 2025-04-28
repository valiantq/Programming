namespace RoutesManager.View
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
            RoutesListBox = new ListBox();
            AddRouteButton = new Button();
            ChangeRouteButton = new Button();
            RemoveRouteButton = new Button();
            SelectedRouteGroupBox = new GroupBox();
            RouteTypeLabel = new Label();
            FlightTimeLabel = new Label();
            TakeOffTimeLabel = new Label();
            this.ToLabel = new Label();
            FromLabel = new Label();
            FlightTimeTextBox = new TextBox();
            ToTextBox = new TextBox();
            FromTextBox = new TextBox();
            TakeOffDateTimePicker = new DateTimePicker();
            RouteTypeComboBox = new ComboBox();
            SelectedRouteGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // RoutesListBox
            // 
            RoutesListBox.FormattingEnabled = true;
            RoutesListBox.Location = new Point(10, 20);
            RoutesListBox.Margin = new Padding(3, 2, 3, 2);
            RoutesListBox.Name = "RoutesListBox";
            RoutesListBox.Size = new Size(279, 334);
            RoutesListBox.TabIndex = 0;
            // 
            // AddRouteButton
            // 
            AddRouteButton.Location = new Point(10, 374);
            AddRouteButton.Margin = new Padding(3, 2, 3, 2);
            AddRouteButton.Name = "AddRouteButton";
            AddRouteButton.Size = new Size(82, 22);
            AddRouteButton.TabIndex = 1;
            AddRouteButton.Text = "Add";
            AddRouteButton.UseVisualStyleBackColor = true;
            // 
            // ChangeRouteButton
            // 
            ChangeRouteButton.Location = new Point(109, 374);
            ChangeRouteButton.Margin = new Padding(3, 2, 3, 2);
            ChangeRouteButton.Name = "ChangeRouteButton";
            ChangeRouteButton.Size = new Size(82, 22);
            ChangeRouteButton.TabIndex = 2;
            ChangeRouteButton.Text = "Change";
            ChangeRouteButton.UseVisualStyleBackColor = true;
            // 
            // RemoveRouteButton
            // 
            RemoveRouteButton.Location = new Point(206, 374);
            RemoveRouteButton.Margin = new Padding(3, 2, 3, 2);
            RemoveRouteButton.Name = "RemoveRouteButton";
            RemoveRouteButton.Size = new Size(82, 22);
            RemoveRouteButton.TabIndex = 3;
            RemoveRouteButton.Text = "Remove";
            RemoveRouteButton.UseVisualStyleBackColor = true;
            // 
            // SelectedRouteGroupBox
            // 
            SelectedRouteGroupBox.Controls.Add(RouteTypeComboBox);
            SelectedRouteGroupBox.Controls.Add(TakeOffDateTimePicker);
            SelectedRouteGroupBox.Controls.Add(RouteTypeLabel);
            SelectedRouteGroupBox.Controls.Add(FlightTimeLabel);
            SelectedRouteGroupBox.Controls.Add(TakeOffTimeLabel);
            SelectedRouteGroupBox.Controls.Add(this.ToLabel);
            SelectedRouteGroupBox.Controls.Add(FromLabel);
            SelectedRouteGroupBox.Controls.Add(FlightTimeTextBox);
            SelectedRouteGroupBox.Controls.Add(ToTextBox);
            SelectedRouteGroupBox.Controls.Add(FromTextBox);
            SelectedRouteGroupBox.Location = new Point(312, 45);
            SelectedRouteGroupBox.Margin = new Padding(3, 2, 3, 2);
            SelectedRouteGroupBox.Name = "SelectedRouteGroupBox";
            SelectedRouteGroupBox.Padding = new Padding(3, 2, 3, 2);
            SelectedRouteGroupBox.Size = new Size(487, 220);
            SelectedRouteGroupBox.TabIndex = 4;
            SelectedRouteGroupBox.TabStop = false;
            SelectedRouteGroupBox.Text = "Selected Route";
            // 
            // RouteTypeLabel
            // 
            RouteTypeLabel.AutoSize = true;
            RouteTypeLabel.Location = new Point(103, 164);
            RouteTypeLabel.Name = "RouteTypeLabel";
            RouteTypeLabel.Size = new Size(34, 15);
            RouteTypeLabel.TabIndex = 9;
            RouteTypeLabel.Text = "Type:";
            // 
            // FlightTimeLabel
            // 
            FlightTimeLabel.AutoSize = true;
            FlightTimeLabel.Location = new Point(70, 130);
            FlightTimeLabel.Name = "FlightTimeLabel";
            FlightTimeLabel.Size = new Size(67, 15);
            FlightTimeLabel.TabIndex = 8;
            FlightTimeLabel.Text = "Flight time:";
            // 
            // TakeOffTimeLabel
            // 
            TakeOffTimeLabel.AutoSize = true;
            TakeOffTimeLabel.Location = new Point(86, 101);
            TakeOffTimeLabel.Name = "TakeOffTimeLabel";
            TakeOffTimeLabel.Size = new Size(51, 15);
            TakeOffTimeLabel.TabIndex = 7;
            TakeOffTimeLabel.Text = "Take off:";
            // 
            // ToLabel
            // 
            this.ToLabel.AutoSize = true;
            this.ToLabel.Location = new Point(115, 65);
            this.ToLabel.Name = "ToLabel";
            this.ToLabel.Size = new Size(22, 15);
            this.ToLabel.TabIndex = 6;
            this.ToLabel.Text = "To:";
            // 
            // FromLabel
            // 
            FromLabel.AutoSize = true;
            FromLabel.Location = new Point(99, 31);
            FromLabel.Name = "FromLabel";
            FromLabel.Size = new Size(38, 15);
            FromLabel.TabIndex = 5;
            FromLabel.Text = "From:";
            // 
            // FlightTimeTextBox
            // 
            FlightTimeTextBox.Location = new Point(143, 127);
            FlightTimeTextBox.Margin = new Padding(3, 2, 3, 2);
            FlightTimeTextBox.Name = "FlightTimeTextBox";
            FlightTimeTextBox.Size = new Size(182, 23);
            FlightTimeTextBox.TabIndex = 3;
            // 
            // ToTextBox
            // 
            ToTextBox.Location = new Point(143, 62);
            ToTextBox.Margin = new Padding(3, 2, 3, 2);
            ToTextBox.Name = "ToTextBox";
            ToTextBox.Size = new Size(182, 23);
            ToTextBox.TabIndex = 1;
            // 
            // FromTextBox
            // 
            FromTextBox.Location = new Point(143, 28);
            FromTextBox.Margin = new Padding(3, 2, 3, 2);
            FromTextBox.Name = "FromTextBox";
            FromTextBox.Size = new Size(182, 23);
            FromTextBox.TabIndex = 0;
            // 
            // TakeOffDateTimePicker
            // 
            TakeOffDateTimePicker.Location = new Point(143, 95);
            TakeOffDateTimePicker.Name = "TakeOffDateTimePicker";
            TakeOffDateTimePicker.Size = new Size(182, 23);
            TakeOffDateTimePicker.TabIndex = 10;
            // 
            // RouteTypeComboBox
            // 
            RouteTypeComboBox.FormattingEnabled = true;
            RouteTypeComboBox.Location = new Point(143, 161);
            RouteTypeComboBox.Name = "RouteTypeComboBox";
            RouteTypeComboBox.Size = new Size(182, 23);
            RouteTypeComboBox.TabIndex = 11;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 415);
            Controls.Add(SelectedRouteGroupBox);
            Controls.Add(RemoveRouteButton);
            Controls.Add(ChangeRouteButton);
            Controls.Add(AddRouteButton);
            Controls.Add(RoutesListBox);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Routes InfoSystem";
            SelectedRouteGroupBox.ResumeLayout(false);
            SelectedRouteGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListBox RoutesListBox;
        private Button AddRouteButton;
        private Button ChangeRouteButton;
        private Button RemoveRouteButton;
        private GroupBox SelectedRouteGroupBox;
        private TextBox textBox3;
        private TextBox ToTextBox;
        private TextBox FromTextBox;
        private Label RouteTypeLabel;
        private Label FlightTimeLabel;
        private Label TakeOffTimeLabel;
        private Label label2;
        private Label FromLabel;
        private TextBox textBox5;
        private TextBox FlightTimeTextBox;
        private ComboBox RouteTypeComboBox;
        private DateTimePicker TakeOffDateTimePicker;
    }
}
