namespace Programming.View
{
    partial class RectanglesCollisionControl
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
            RectanglesPageLayoutPanel = new TableLayoutPanel();
            CanvasPanel = new Panel();
            RectsListBox = new ListBox();
            RectListLabel = new Label();
            SelectedRectLayoutPanel = new TableLayoutPanel();
            SelectedRectPanel = new Panel();
            DeleteRectButton = new Button();
            AddRectButton = new Button();
            RectWidthLabel = new Label();
            RectHeightTextBox = new TextBox();
            RectXLabel = new Label();
            RectIDTextBox = new TextBox();
            RectYTextBox = new TextBox();
            RectWidthTextBox = new TextBox();
            SelectedRectLabel = new Label();
            RectXTextBox = new TextBox();
            RectHeightLabel = new Label();
            RectIDLabel = new Label();
            RectYLabel = new Label();
            RectanglesPageLayoutPanel.SuspendLayout();
            SelectedRectLayoutPanel.SuspendLayout();
            SelectedRectPanel.SuspendLayout();
            SuspendLayout();
            // 
            // RectanglesPageLayoutPanel
            // 
            RectanglesPageLayoutPanel.ColumnCount = 2;
            RectanglesPageLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            RectanglesPageLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            RectanglesPageLayoutPanel.Controls.Add(CanvasPanel, 1, 0);
            RectanglesPageLayoutPanel.Controls.Add(RectsListBox, 0, 1);
            RectanglesPageLayoutPanel.Controls.Add(RectListLabel, 0, 0);
            RectanglesPageLayoutPanel.Controls.Add(SelectedRectLayoutPanel, 0, 2);
            RectanglesPageLayoutPanel.Dock = DockStyle.Fill;
            RectanglesPageLayoutPanel.Location = new Point(0, 0);
            RectanglesPageLayoutPanel.Name = "RectanglesPageLayoutPanel";
            RectanglesPageLayoutPanel.RowCount = 3;
            RectanglesPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            RectanglesPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            RectanglesPageLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            RectanglesPageLayoutPanel.Size = new Size(976, 533);
            RectanglesPageLayoutPanel.TabIndex = 1;
            // 
            // CanvasPanel
            // 
            CanvasPanel.BorderStyle = BorderStyle.FixedSingle;
            CanvasPanel.Dock = DockStyle.Fill;
            CanvasPanel.Location = new Point(395, 5);
            CanvasPanel.Margin = new Padding(5);
            CanvasPanel.Name = "CanvasPanel";
            RectanglesPageLayoutPanel.SetRowSpan(CanvasPanel, 3);
            CanvasPanel.Size = new Size(576, 523);
            CanvasPanel.TabIndex = 0;
            // 
            // RectsListBox
            // 
            RectsListBox.Dock = DockStyle.Fill;
            RectsListBox.FormattingEnabled = true;
            RectsListBox.ItemHeight = 15;
            RectsListBox.Location = new Point(3, 33);
            RectsListBox.Name = "RectsListBox";
            RectsListBox.Size = new Size(384, 245);
            RectsListBox.TabIndex = 3;
            RectsListBox.SelectedIndexChanged += SelectRectangle;
            // 
            // RectListLabel
            // 
            RectListLabel.AutoSize = true;
            RectListLabel.Dock = DockStyle.Bottom;
            RectListLabel.Location = new Point(3, 15);
            RectListLabel.Name = "RectListLabel";
            RectListLabel.Size = new Size(384, 15);
            RectListLabel.TabIndex = 4;
            RectListLabel.Text = "Rectangles:";
            // 
            // SelectedRectLayoutPanel
            // 
            SelectedRectLayoutPanel.ColumnCount = 2;
            SelectedRectLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SelectedRectLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            SelectedRectLayoutPanel.Controls.Add(SelectedRectPanel, 1, 0);
            SelectedRectLayoutPanel.Dock = DockStyle.Fill;
            SelectedRectLayoutPanel.Location = new Point(0, 281);
            SelectedRectLayoutPanel.Margin = new Padding(0);
            SelectedRectLayoutPanel.Name = "SelectedRectLayoutPanel";
            SelectedRectLayoutPanel.RowCount = 2;
            SelectedRectLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            SelectedRectLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            SelectedRectLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            SelectedRectLayoutPanel.Size = new Size(390, 252);
            SelectedRectLayoutPanel.TabIndex = 5;
            // 
            // SelectedRectPanel
            // 
            SelectedRectPanel.BorderStyle = BorderStyle.FixedSingle;
            SelectedRectPanel.Controls.Add(DeleteRectButton);
            SelectedRectPanel.Controls.Add(AddRectButton);
            SelectedRectPanel.Controls.Add(RectWidthLabel);
            SelectedRectPanel.Controls.Add(RectHeightTextBox);
            SelectedRectPanel.Controls.Add(RectXLabel);
            SelectedRectPanel.Controls.Add(RectIDTextBox);
            SelectedRectPanel.Controls.Add(RectYTextBox);
            SelectedRectPanel.Controls.Add(RectWidthTextBox);
            SelectedRectPanel.Controls.Add(SelectedRectLabel);
            SelectedRectPanel.Controls.Add(RectXTextBox);
            SelectedRectPanel.Controls.Add(RectHeightLabel);
            SelectedRectPanel.Controls.Add(RectIDLabel);
            SelectedRectPanel.Controls.Add(RectYLabel);
            SelectedRectPanel.Dock = DockStyle.Fill;
            SelectedRectPanel.Location = new Point(143, 3);
            SelectedRectPanel.Name = "SelectedRectPanel";
            SelectedRectPanel.Size = new Size(244, 244);
            SelectedRectPanel.TabIndex = 0;
            // 
            // DeleteRectButton
            // 
            DeleteRectButton.FlatStyle = FlatStyle.Flat;
            DeleteRectButton.Location = new Point(143, 14);
            DeleteRectButton.Name = "DeleteRectButton";
            DeleteRectButton.Size = new Size(87, 23);
            DeleteRectButton.TabIndex = 1;
            DeleteRectButton.Text = "Delete";
            DeleteRectButton.UseVisualStyleBackColor = true;
            DeleteRectButton.Click += RemoveSelectedRectangle;
            // 
            // AddRectButton
            // 
            AddRectButton.FlatStyle = FlatStyle.Flat;
            AddRectButton.Location = new Point(34, 14);
            AddRectButton.Name = "AddRectButton";
            AddRectButton.Size = new Size(87, 23);
            AddRectButton.TabIndex = 0;
            AddRectButton.Text = "Add";
            AddRectButton.UseVisualStyleBackColor = true;
            AddRectButton.Click += AddRandomRectangle;
            // 
            // RectWidthLabel
            // 
            RectWidthLabel.AutoSize = true;
            RectWidthLabel.Location = new Point(13, 177);
            RectWidthLabel.Name = "RectWidthLabel";
            RectWidthLabel.Size = new Size(42, 15);
            RectWidthLabel.TabIndex = 8;
            RectWidthLabel.Text = "Width:";
            // 
            // RectHeightTextBox
            // 
            RectHeightTextBox.Location = new Point(61, 203);
            RectHeightTextBox.Name = "RectHeightTextBox";
            RectHeightTextBox.Size = new Size(170, 23);
            RectHeightTextBox.TabIndex = 6;
            RectHeightTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // RectXLabel
            // 
            RectXLabel.AutoSize = true;
            RectXLabel.Location = new Point(38, 119);
            RectXLabel.Name = "RectXLabel";
            RectXLabel.Size = new Size(17, 15);
            RectXLabel.TabIndex = 6;
            RectXLabel.Text = "X:";
            // 
            // RectIDTextBox
            // 
            RectIDTextBox.Location = new Point(61, 87);
            RectIDTextBox.Name = "RectIDTextBox";
            RectIDTextBox.ReadOnly = true;
            RectIDTextBox.Size = new Size(170, 23);
            RectIDTextBox.TabIndex = 2;
            // 
            // RectYTextBox
            // 
            RectYTextBox.Location = new Point(61, 145);
            RectYTextBox.Name = "RectYTextBox";
            RectYTextBox.Size = new Size(170, 23);
            RectYTextBox.TabIndex = 4;
            RectYTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // RectWidthTextBox
            // 
            RectWidthTextBox.Location = new Point(61, 174);
            RectWidthTextBox.Name = "RectWidthTextBox";
            RectWidthTextBox.Size = new Size(170, 23);
            RectWidthTextBox.TabIndex = 5;
            RectWidthTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // SelectedRectLabel
            // 
            SelectedRectLabel.AutoSize = true;
            SelectedRectLabel.Location = new Point(9, 59);
            SelectedRectLabel.Name = "SelectedRectLabel";
            SelectedRectLabel.Size = new Size(109, 15);
            SelectedRectLabel.TabIndex = 10;
            SelectedRectLabel.Text = "Selected Rectangle:";
            // 
            // RectXTextBox
            // 
            RectXTextBox.Location = new Point(61, 116);
            RectXTextBox.Name = "RectXTextBox";
            RectXTextBox.Size = new Size(170, 23);
            RectXTextBox.TabIndex = 3;
            RectXTextBox.Leave += ChangeCurrentRectProperty;
            // 
            // RectHeightLabel
            // 
            RectHeightLabel.AutoSize = true;
            RectHeightLabel.Location = new Point(9, 206);
            RectHeightLabel.Name = "RectHeightLabel";
            RectHeightLabel.Size = new Size(46, 15);
            RectHeightLabel.TabIndex = 9;
            RectHeightLabel.Text = "Height:";
            // 
            // RectIDLabel
            // 
            RectIDLabel.AutoSize = true;
            RectIDLabel.Location = new Point(34, 90);
            RectIDLabel.Name = "RectIDLabel";
            RectIDLabel.Size = new Size(21, 15);
            RectIDLabel.TabIndex = 5;
            RectIDLabel.Text = "ID:";
            // 
            // RectYLabel
            // 
            RectYLabel.AutoSize = true;
            RectYLabel.Location = new Point(38, 148);
            RectYLabel.Name = "RectYLabel";
            RectYLabel.Size = new Size(17, 15);
            RectYLabel.TabIndex = 7;
            RectYLabel.Text = "Y:";
            // 
            // RectanglesCollisionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(RectanglesPageLayoutPanel);
            Name = "RectanglesCollisionControl";
            Size = new Size(976, 533);
            RectanglesPageLayoutPanel.ResumeLayout(false);
            RectanglesPageLayoutPanel.PerformLayout();
            SelectedRectLayoutPanel.ResumeLayout(false);
            SelectedRectPanel.ResumeLayout(false);
            SelectedRectPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel RectanglesPageLayoutPanel;
        private Panel CanvasPanel;
        private ListBox RectsListBox;
        private Label RectListLabel;
        private TableLayoutPanel SelectedRectLayoutPanel;
        private Panel SelectedRectPanel;
        private Button DeleteRectButton;
        private Button AddRectButton;
        private Label RectWidthLabel;
        private TextBox RectHeightTextBox;
        private Label RectXLabel;
        private TextBox RectIDTextBox;
        private TextBox RectYTextBox;
        private TextBox RectWidthTextBox;
        private Label SelectedRectLabel;
        private TextBox RectXTextBox;
        private Label RectHeightLabel;
        private Label RectIDLabel;
        private Label RectYLabel;
    }
}
