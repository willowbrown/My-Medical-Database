namespace My_Medical_Database
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label11 = new Label();
            allergyNameBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            practitionerComboBox = new ComboBox();
            typeComboBox = new ComboBox();
            severityComboBox = new ComboBox();
            label6 = new Label();
            dateStartedTimePicker = new DateTimePicker();
            label7 = new Label();
            dateEndedTimePicker = new DateTimePicker();
            label8 = new Label();
            noteBox = new TextBox();
            SuspendLayout();
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.Highlight;
            label11.Location = new Point(3, 23);
            label11.Name = "label11";
            label11.Size = new Size(100, 21);
            label11.TabIndex = 0;
            label11.Text = "Add Allergy";
            // 
            // allergyNameBox
            // 
            allergyNameBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            allergyNameBox.Location = new Point(158, 92);
            allergyNameBox.Name = "allergyNameBox";
            allergyNameBox.Size = new Size(343, 29);
            allergyNameBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 95);
            label1.Name = "label1";
            label1.Size = new Size(52, 17);
            label1.TabIndex = 2;
            label1.Text = "Allergy";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(73, 96);
            label2.Name = "label2";
            label2.Size = new Size(14, 17);
            label2.TabIndex = 3;
            label2.Text = "*";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(23, 129);
            label3.Name = "label3";
            label3.Size = new Size(37, 17);
            label3.TabIndex = 4;
            label3.Text = "Type";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(23, 165);
            label4.Name = "label4";
            label4.Size = new Size(57, 17);
            label4.TabIndex = 6;
            label4.Text = "Severity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(23, 200);
            label5.Name = "label5";
            label5.Size = new Size(80, 17);
            label5.TabIndex = 8;
            label5.Text = "Practitioner";
            // 
            // practitionerComboBox
            // 
            practitionerComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            practitionerComboBox.FormattingEnabled = true;
            practitionerComboBox.Location = new Point(158, 194);
            practitionerComboBox.Name = "practitionerComboBox";
            practitionerComboBox.Size = new Size(343, 29);
            practitionerComboBox.TabIndex = 9;
            // 
            // typeComboBox
            // 
            typeComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Items.AddRange(new object[] { "Airbourne", "Skin", "Medication", "Food", "Other" });
            typeComboBox.Location = new Point(158, 126);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(343, 29);
            typeComboBox.TabIndex = 10;
            // 
            // severityComboBox
            // 
            severityComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            severityComboBox.FormattingEnabled = true;
            severityComboBox.Items.AddRange(new object[] { "Mild", "Moderate", "Severe" });
            severityComboBox.Location = new Point(158, 160);
            severityComboBox.Name = "severityComboBox";
            severityComboBox.Size = new Size(343, 29);
            severityComboBox.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(24, 235);
            label6.Name = "label6";
            label6.Size = new Size(85, 17);
            label6.TabIndex = 12;
            label6.Text = "Date Started";
            // 
            // dateStartedTimePicker
            // 
            dateStartedTimePicker.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dateStartedTimePicker.Location = new Point(158, 228);
            dateStartedTimePicker.Name = "dateStartedTimePicker";
            dateStartedTimePicker.Size = new Size(343, 29);
            dateStartedTimePicker.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(24, 269);
            label7.Name = "label7";
            label7.Size = new Size(79, 17);
            label7.TabIndex = 14;
            label7.Text = "Date Ended";
            // 
            // dateEndedTimePicker
            // 
            dateEndedTimePicker.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dateEndedTimePicker.Location = new Point(158, 262);
            dateEndedTimePicker.Name = "dateEndedTimePicker";
            dateEndedTimePicker.Size = new Size(343, 29);
            dateEndedTimePicker.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(26, 305);
            label8.Name = "label8";
            label8.Size = new Size(95, 17);
            label8.TabIndex = 16;
            label8.Text = "Details / Note";
            // 
            // noteBox
            // 
            noteBox.Location = new Point(158, 298);
            noteBox.Multiline = true;
            noteBox.Name = "noteBox";
            noteBox.Size = new Size(343, 78);
            noteBox.TabIndex = 17;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(636, 465);
            ControlBox = false;
            Controls.Add(noteBox);
            Controls.Add(label8);
            Controls.Add(dateEndedTimePicker);
            Controls.Add(label7);
            Controls.Add(dateStartedTimePicker);
            Controls.Add(label6);
            Controls.Add(severityComboBox);
            Controls.Add(typeComboBox);
            Controls.Add(practitionerComboBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(allergyNameBox);
            Controls.Add(label11);
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(636, 465);
            MinimumSize = new Size(636, 465);
            Name = "Form5";
            ShowIcon = false;
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.Manual;
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private ComboBox SeverityBox;
        private Label label4;
        private Label label5;
        public Label label11;
        private Label label6;
        private Label label7;
        private Label label8;
        public TextBox allergyNameBox;
        public ComboBox practitionerComboBox;
        public ComboBox typeComboBox;
        public ComboBox severityComboBox;
        public DateTimePicker dateStartedTimePicker;
        public DateTimePicker dateEndedTimePicker;
        public TextBox noteBox;
    }
}