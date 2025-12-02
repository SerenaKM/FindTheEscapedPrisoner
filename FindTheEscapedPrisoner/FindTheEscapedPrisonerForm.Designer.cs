namespace FindTheEscapedPrisoner
{
    partial class FindTheEscapedPrisonerForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            _pictureBoxDisplay = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            _policeNameTextBox = new TextBox();
            label3 = new Label();
            _timerTrackBar = new TrackBar();
            label4 = new Label();
            _searchRadiusTrackBar = new TrackBar();
            _startButton = new Button();
            _timerTrackBarValue = new Label();
            _searchRadiusTrackBarValue = new Label();
            _extremeModeCheckBox = new CheckBox();
            _visiblePrisonerCheckBox = new CheckBox();
            label5 = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_pictureBoxDisplay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_timerTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_searchRadiusTrackBar).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.5F));
            tableLayoutPanel1.Controls.Add(_pictureBoxDisplay, 1, 1);
            tableLayoutPanel1.Controls.Add(label1, 3, 1);
            tableLayoutPanel1.Controls.Add(label2, 3, 3);
            tableLayoutPanel1.Controls.Add(_policeNameTextBox, 3, 4);
            tableLayoutPanel1.Controls.Add(label3, 3, 6);
            tableLayoutPanel1.Controls.Add(_timerTrackBar, 3, 7);
            tableLayoutPanel1.Controls.Add(label4, 3, 9);
            tableLayoutPanel1.Controls.Add(_searchRadiusTrackBar, 3, 10);
            tableLayoutPanel1.Controls.Add(_startButton, 3, 17);
            tableLayoutPanel1.Controls.Add(_timerTrackBarValue, 4, 6);
            tableLayoutPanel1.Controls.Add(_searchRadiusTrackBarValue, 4, 9);
            tableLayoutPanel1.Controls.Add(_extremeModeCheckBox, 3, 14);
            tableLayoutPanel1.Controls.Add(_visiblePrisonerCheckBox, 3, 13);
            tableLayoutPanel1.Controls.Add(label5, 3, 12);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 19;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.65734673F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.3146925F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.66173983F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.3146925F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.65734625F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.65940642F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.314692F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.3146925F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.65734625F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.314692F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.3146925F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.65940642F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 4.63974953F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 4.63516331F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 4.63516331F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 4.637057F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 4.63516331F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.31960535F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.65734625F));
            tableLayoutPanel1.Size = new Size(1656, 834);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // _pictureBoxDisplay
            // 
            _pictureBoxDisplay.Dock = DockStyle.Fill;
            _pictureBoxDisplay.Location = new Point(44, 33);
            _pictureBoxDisplay.Name = "_pictureBoxDisplay";
            tableLayoutPanel1.SetRowSpan(_pictureBoxDisplay, 17);
            _pictureBoxDisplay.Size = new Size(1153, 761);
            _pictureBoxDisplay.TabIndex = 0;
            _pictureBoxDisplay.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(label1, 2);
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1285, 30);
            label1.Name = "label1";
            label1.Size = new Size(324, 61);
            label1.TabIndex = 1;
            label1.Text = "Find the Escaped Prisoner";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(label2, 2);
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(1285, 121);
            label2.Name = "label2";
            label2.Size = new Size(324, 61);
            label2.TabIndex = 2;
            label2.Text = "Please give your policeman a name:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _policeNameTextBox
            // 
            tableLayoutPanel1.SetColumnSpan(_policeNameTextBox, 2);
            _policeNameTextBox.Dock = DockStyle.Fill;
            _policeNameTextBox.Location = new Point(1285, 185);
            _policeNameTextBox.Name = "_policeNameTextBox";
            _policeNameTextBox.Size = new Size(324, 31);
            _policeNameTextBox.TabIndex = 3;
            _policeNameTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(1285, 242);
            label3.Name = "label3";
            label3.Size = new Size(159, 61);
            label3.TabIndex = 4;
            label3.Text = "Set the time limit:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _timerTrackBar
            // 
            tableLayoutPanel1.SetColumnSpan(_timerTrackBar, 2);
            _timerTrackBar.Dock = DockStyle.Fill;
            _timerTrackBar.Location = new Point(1285, 306);
            _timerTrackBar.Minimum = 1;
            _timerTrackBar.Name = "_timerTrackBar";
            _timerTrackBar.Size = new Size(324, 55);
            _timerTrackBar.TabIndex = 1;
            _timerTrackBar.Value = 1;
            _timerTrackBar.Scroll += _timerTrackBar_Scroll;
            _timerTrackBar.ValueChanged += _timerTrackBar_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(1285, 394);
            label4.Name = "label4";
            label4.Size = new Size(159, 61);
            label4.TabIndex = 1;
            label4.Text = "Set the police's search radius:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _searchRadiusTrackBar
            // 
            tableLayoutPanel1.SetColumnSpan(_searchRadiusTrackBar, 2);
            _searchRadiusTrackBar.Dock = DockStyle.Fill;
            _searchRadiusTrackBar.Location = new Point(1285, 458);
            _searchRadiusTrackBar.Minimum = 1;
            _searchRadiusTrackBar.Name = "_searchRadiusTrackBar";
            _searchRadiusTrackBar.Size = new Size(324, 55);
            _searchRadiusTrackBar.TabIndex = 5;
            _searchRadiusTrackBar.Value = 1;
            _searchRadiusTrackBar.Scroll += _searchRadiusTrackBar_Scroll;
            _searchRadiusTrackBar.ValueChanged += _searchRadiusTrackBar_ValueChanged;
            // 
            // _startButton
            // 
            tableLayoutPanel1.SetColumnSpan(_startButton, 2);
            _startButton.Dock = DockStyle.Fill;
            _startButton.Location = new Point(1285, 739);
            _startButton.Name = "_startButton";
            _startButton.Size = new Size(324, 55);
            _startButton.TabIndex = 6;
            _startButton.Text = "Start";
            _startButton.UseVisualStyleBackColor = true;
            _startButton.Click += _startButton_Click;
            // 
            // _timerTrackBarValue
            // 
            _timerTrackBarValue.AutoSize = true;
            _timerTrackBarValue.Dock = DockStyle.Fill;
            _timerTrackBarValue.Location = new Point(1450, 242);
            _timerTrackBarValue.Name = "_timerTrackBarValue";
            _timerTrackBarValue.Size = new Size(159, 61);
            _timerTrackBarValue.TabIndex = 14;
            _timerTrackBarValue.Text = "0";
            _timerTrackBarValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _searchRadiusTrackBarValue
            // 
            _searchRadiusTrackBarValue.AutoSize = true;
            _searchRadiusTrackBarValue.Dock = DockStyle.Fill;
            _searchRadiusTrackBarValue.Location = new Point(1450, 394);
            _searchRadiusTrackBarValue.Name = "_searchRadiusTrackBarValue";
            _searchRadiusTrackBarValue.Size = new Size(159, 61);
            _searchRadiusTrackBarValue.TabIndex = 15;
            _searchRadiusTrackBarValue.Text = "0";
            _searchRadiusTrackBarValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _extremeModeCheckBox
            // 
            _extremeModeCheckBox.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(_extremeModeCheckBox, 2);
            _extremeModeCheckBox.Dock = DockStyle.Fill;
            _extremeModeCheckBox.Location = new Point(1285, 625);
            _extremeModeCheckBox.Name = "_extremeModeCheckBox";
            tableLayoutPanel1.SetRowSpan(_extremeModeCheckBox, 2);
            _extremeModeCheckBox.Size = new Size(324, 70);
            _extremeModeCheckBox.TabIndex = 12;
            _extremeModeCheckBox.Text = "Extreme Mode - Prisoner keeps changing positions";
            _extremeModeCheckBox.UseVisualStyleBackColor = true;
            // 
            // _visiblePrisonerCheckBox
            // 
            _visiblePrisonerCheckBox.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(_visiblePrisonerCheckBox, 2);
            _visiblePrisonerCheckBox.Dock = DockStyle.Fill;
            _visiblePrisonerCheckBox.Location = new Point(1285, 587);
            _visiblePrisonerCheckBox.Name = "_visiblePrisonerCheckBox";
            _visiblePrisonerCheckBox.Size = new Size(324, 32);
            _visiblePrisonerCheckBox.TabIndex = 11;
            _visiblePrisonerCheckBox.Text = "Make Prisoner Visible";
            _visiblePrisonerCheckBox.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(label5, 2);
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(1285, 546);
            label5.Name = "label5";
            label5.Size = new Size(324, 38);
            label5.TabIndex = 16;
            label5.Text = "Additional Settings:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FindTheEscapedPrisonerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1656, 834);
            Controls.Add(tableLayoutPanel1);
            Name = "FindTheEscapedPrisonerForm";
            Text = "Find the Escaped Prisoner";
            KeyUp += FindTheEscapedPrisonerForm_KeyUp;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_pictureBoxDisplay).EndInit();
            ((System.ComponentModel.ISupportInitialize)_timerTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)_searchRadiusTrackBar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox _pictureBoxDisplay;
        private Label label1;
        private Label label2;
        private Label label4;
        private TrackBar _timerTrackBar;
        private TextBox _policeNameTextBox;
        private Label label3;
        private TrackBar _searchRadiusTrackBar;
        private Button _startButton;
        private CheckBox _visiblePrisonerCheckBox;
        private CheckBox _extremeModeCheckBox;
        private Label _timerTrackBarValue;
        private Label _searchRadiusTrackBarValue;
        private Label label5;
    }
}
