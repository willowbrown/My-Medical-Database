namespace My_Medical_Database
{
    partial class Form4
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label12 = new Label();
            label13 = new Label();
            medNameBox = new TextBox();
            quantityOnHandBox = new TextBox();
            doseUnitNameBox = new ComboBox();
            doseFormBox = new ComboBox();
            freqCountBox = new FractionUpDown();
            label14 = new Label();
            freqDailyBox = new NumericUpDown();
            refillBox = new DateTimePicker();
            startDateBox = new DateTimePicker();
            endDateBox = new DateTimePicker();
            doseReasonBox = new TextBox();
            button1 = new Button();
            documentsBox = new ComboBox();
            addBtn = new Button();
            textBox4 = new TextBox();
            frequencyBox = new ComboBox();
            DosageBox = new TextBox();
            freqTimeBox = new ComboBox();
            practitionerBox = new ComboBox();
            pharmacyBox = new ComboBox();
            removeBtn = new Button();
            openDocBtn = new Button();
            daysBtn = new Button();
            lastUpdatedBox = new DateTimePicker();
            label15 = new Label();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)freqCountBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)freqDailyBox).BeginInit();
            SuspendLayout();
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.Highlight;
            label11.Location = new Point(3, 23);
            label11.Name = "label11";
            label11.Size = new Size(196, 20);
            label11.TabIndex = 38;
            label11.Text = "Add Medication Record";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 67);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 39;
            label1.Text = "Medication";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Red;
            label2.Location = new Point(84, 66);
            label2.Name = "label2";
            label2.Size = new Size(12, 15);
            label2.TabIndex = 40;
            label2.Text = "*";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 94);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 41;
            label3.Text = "Dosage";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 121);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 42;
            label4.Text = "Frequency";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 148);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 43;
            label5.Text = "Prescriber";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 175);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 44;
            label6.Text = "Pharmacy";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 203);
            label7.Name = "label7";
            label7.Size = new Size(104, 15);
            label7.TabIndex = 45;
            label7.Text = "Quantity On Hand";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 230);
            label8.Name = "label8";
            label8.Size = new Size(60, 15);
            label8.TabIndex = 46;
            label8.Text = "Refill Date";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(18, 259);
            label9.Name = "label9";
            label9.Size = new Size(58, 15);
            label9.TabIndex = 47;
            label9.Text = "Start Date";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(18, 284);
            label10.Name = "label10";
            label10.Size = new Size(54, 15);
            label10.TabIndex = 48;
            label10.Text = "End Date";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(18, 340);
            label12.Name = "label12";
            label12.Size = new Size(79, 15);
            label12.TabIndex = 49;
            label12.Text = "Reason /Note";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(18, 368);
            label13.Name = "label13";
            label13.Size = new Size(117, 15);
            label13.TabIndex = 50;
            label13.Text = "Documents / Images";
            // 
            // medNameBox
            // 
            medNameBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            medNameBox.Location = new Point(153, 65);
            medNameBox.Name = "medNameBox";
            medNameBox.Size = new Size(389, 22);
            medNameBox.TabIndex = 1;
            // 
            // quantityOnHandBox
            // 
            quantityOnHandBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            quantityOnHandBox.Location = new Point(153, 199);
            quantityOnHandBox.Name = "quantityOnHandBox";
            quantityOnHandBox.Size = new Size(93, 22);
            quantityOnHandBox.TabIndex = 11;
            // 
            // doseUnitNameBox
            // 
            doseUnitNameBox.AccessibleDescription = "";
            doseUnitNameBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            doseUnitNameBox.FormattingEnabled = true;
            doseUnitNameBox.Items.AddRange(new object[] { "mg", "mcg", "mg/ml", "l/min", "g", "ml", "lU", "CFU", "%", "mcg/ml", "mEq", "---" });
            doseUnitNameBox.Location = new Point(294, 89);
            doseUnitNameBox.Name = "doseUnitNameBox";
            doseUnitNameBox.Size = new Size(121, 24);
            doseUnitNameBox.TabIndex = 3;
            doseUnitNameBox.Text = "mg";
            // 
            // doseFormBox
            // 
            doseFormBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            doseFormBox.FormattingEnabled = true;
            doseFormBox.Items.AddRange(new object[] { "Tablet", "Capsule", "Drops", "Liquid", "Gummy", "Softgel", "Lotion", "Injection", "Ointment", "Spray", "Gel", "Suppository", "Powder", "Patch", "Dose", "---" });
            doseFormBox.Location = new Point(421, 89);
            doseFormBox.Name = "doseFormBox";
            doseFormBox.Size = new Size(121, 24);
            doseFormBox.TabIndex = 4;
            doseFormBox.Text = "Tablet";
            // 
            // freqCountBox
            // 
            freqCountBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            freqCountBox.DecimalPlaces = 2;
            freqCountBox.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            freqCountBox.Location = new Point(281, 117);
            freqCountBox.Minimum = new decimal(new int[] { 25, 0, 0, 131072 });
            freqCountBox.Name = "freqCountBox";
            freqCountBox.Size = new Size(58, 22);
            freqCountBox.TabIndex = 6;
            freqCountBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            label14.Location = new Point(343, 121);
            label14.Name = "label14";
            label14.Size = new Size(63, 16);
            label14.TabIndex = 57;
            label14.Text = "Per Day";
            // 
            // freqDailyBox
            // 
            freqDailyBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            freqDailyBox.Location = new Point(403, 117);
            freqDailyBox.Name = "freqDailyBox";
            freqDailyBox.Size = new Size(47, 22);
            freqDailyBox.TabIndex = 7;
            freqDailyBox.Visible = false;
            // 
            // refillBox
            // 
            refillBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            refillBox.Format = DateTimePickerFormat.Custom;
            refillBox.Location = new Point(152, 225);
            refillBox.Name = "refillBox";
            refillBox.Size = new Size(390, 22);
            refillBox.TabIndex = 13;
            // 
            // startDateBox
            // 
            startDateBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            startDateBox.Format = DateTimePickerFormat.Custom;
            startDateBox.Location = new Point(288, 252);
            startDateBox.Name = "startDateBox";
            startDateBox.Size = new Size(19, 22);
            startDateBox.TabIndex = 14;
            startDateBox.ValueChanged += startDateBox_ValueChanged;
            // 
            // endDateBox
            // 
            endDateBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            endDateBox.Format = DateTimePickerFormat.Custom;
            endDateBox.Location = new Point(153, 280);
            endDateBox.Name = "endDateBox";
            endDateBox.Size = new Size(389, 22);
            endDateBox.TabIndex = 15;
            // 
            // doseReasonBox
            // 
            doseReasonBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            doseReasonBox.Location = new Point(154, 336);
            doseReasonBox.Name = "doseReasonBox";
            doseReasonBox.Size = new Size(352, 22);
            doseReasonBox.TabIndex = 16;
            // 
            // button1
            // 
            button1.BackgroundImage = Resources.getpage;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            button1.Location = new Point(512, 335);
            button1.Name = "button1";
            button1.Size = new Size(30, 23);
            button1.TabIndex = 66;
            button1.UseVisualStyleBackColor = true;
            button1.Click += NoteBtn_Click;
            // 
            // documentsBox
            // 
            documentsBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            documentsBox.DropDownStyle = ComboBoxStyle.DropDownList;
            documentsBox.FormattingEnabled = true;
            documentsBox.Location = new Point(153, 363);
            documentsBox.Name = "documentsBox";
            documentsBox.Size = new Size(170, 24);
            documentsBox.TabIndex = 17;
            documentsBox.SelectedIndexChanged += DocumentsBox_SelectedIndexChanged;
            //
            // openDocBtn
            //
            openDocBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            openDocBtn.Location = new Point(329, 364);
            openDocBtn.Name = "openDocBtn";
            openDocBtn.Size = new Size(58, 23);
            openDocBtn.TabIndex = 76;
            openDocBtn.Text = "Open";
            openDocBtn.UseVisualStyleBackColor = true;
            openDocBtn.Click += OpenDocBtn_Click;
            //
            // addBtn
            //
            addBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            addBtn.Location = new Point(488, 364);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(55, 23);
            addBtn.TabIndex = 69;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += AddDocBtn_Click;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            textBox4.Location = new Point(154, 394);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(388, 22);
            textBox4.TabIndex = 18;
            // 
            // frequencyBox
            // 
            frequencyBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            frequencyBox.FormattingEnabled = true;
            frequencyBox.Items.AddRange(new object[] { "Daily", "Hourly", "Monthly", "Weekly", "Days of Week", "Every", "As Needed" });
            frequencyBox.Location = new Point(152, 117);
            frequencyBox.Name = "frequencyBox";
            frequencyBox.Size = new Size(123, 24);
            frequencyBox.TabIndex = 5;
            frequencyBox.Text = "Daily";
            frequencyBox.SelectedIndexChanged += frequencyBox_TextChanged;
            // 
            // DosageBox
            // 
            DosageBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            DosageBox.Location = new Point(153, 91);
            DosageBox.Name = "DosageBox";
            DosageBox.Size = new Size(135, 22);
            DosageBox.TabIndex = 2;
            // 
            // freqTimeBox
            // 
            freqTimeBox.AccessibleDescription = "";
            freqTimeBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            freqTimeBox.FormattingEnabled = true;
            freqTimeBox.Items.AddRange(new object[] { "Days", "Hours", "..." });
            freqTimeBox.Location = new Point(456, 116);
            freqTimeBox.Name = "freqTimeBox";
            freqTimeBox.Size = new Size(86, 24);
            freqTimeBox.TabIndex = 8;
            freqTimeBox.Text = " ";
            freqTimeBox.Visible = false;
            // 
            // practitionerBox
            // 
            practitionerBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            practitionerBox.FormattingEnabled = true;
            practitionerBox.Location = new Point(153, 143);
            practitionerBox.Name = "practitionerBox";
            practitionerBox.Size = new Size(389, 24);
            practitionerBox.TabIndex = 9;
            // 
            // pharmacyBox
            // 
            pharmacyBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            pharmacyBox.FormattingEnabled = true;
            pharmacyBox.Location = new Point(153, 170);
            pharmacyBox.Name = "pharmacyBox";
            pharmacyBox.Size = new Size(389, 24);
            pharmacyBox.TabIndex = 10;
            // 
            // removeBtn
            // 
            removeBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            removeBtn.Location = new Point(393, 364);
            removeBtn.Name = "removeBtn";
            removeBtn.Size = new Size(85, 23);
            removeBtn.TabIndex = 77;
            removeBtn.Text = "Remove";
            removeBtn.UseVisualStyleBackColor = true;
            removeBtn.Click += RemoveDocBtn_Click;
            //
            // daysBtn
            //
            daysBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            daysBtn.Location = new Point(372, 116);
            daysBtn.Name = "daysBtn";
            daysBtn.Size = new Size(170, 24);
            daysBtn.TabIndex = 9;
            daysBtn.Text = "Choose days ▾";
            daysBtn.TextAlign = ContentAlignment.MiddleLeft;
            daysBtn.UseVisualStyleBackColor = true;
            daysBtn.Visible = false;
            daysBtn.Click += DaysBtn_Click;
            // 
            // lastUpdatedBox
            // 
            lastUpdatedBox.CalendarFont = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lastUpdatedBox.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lastUpdatedBox.Format = DateTimePickerFormat.Custom;
            lastUpdatedBox.Location = new Point(153, 308);
            lastUpdatedBox.Name = "lastUpdatedBox";
            lastUpdatedBox.Size = new Size(389, 22);
            lastUpdatedBox.TabIndex = 78;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(20, 312);
            label15.Name = "label15";
            label15.Size = new Size(76, 15);
            label15.TabIndex = 79;
            label15.Text = "Last Updated";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(153, 252);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(135, 25);
            textBox1.TabIndex = 81;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(636, 465);
            Controls.Add(textBox1);
            Controls.Add(label15);
            Controls.Add(lastUpdatedBox);
            Controls.Add(daysBtn);
            Controls.Add(openDocBtn);
            Controls.Add(removeBtn);
            Controls.Add(pharmacyBox);
            Controls.Add(practitionerBox);
            Controls.Add(freqTimeBox);
            Controls.Add(DosageBox);
            Controls.Add(frequencyBox);
            Controls.Add(textBox4);
            Controls.Add(addBtn);
            Controls.Add(documentsBox);
            Controls.Add(button1);
            Controls.Add(doseReasonBox);
            Controls.Add(endDateBox);
            Controls.Add(startDateBox);
            Controls.Add(refillBox);
            Controls.Add(freqDailyBox);
            Controls.Add(label14);
            Controls.Add(freqCountBox);
            Controls.Add(doseFormBox);
            Controls.Add(doseUnitNameBox);
            Controls.Add(quantityOnHandBox);
            Controls.Add(medNameBox);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label11);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MaximumSize = new Size(636, 465);
            MinimizeBox = false;
            MinimumSize = new Size(636, 465);
            Name = "Form4";
            ShowIcon = false;
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            FormClosed += Form4_FormClosed;
            Load += Form4_Load;
            ((System.ComponentModel.ISupportInitialize)freqCountBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)freqDailyBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label12;
        private Label label13;
        private ComboBox FreqTime;
        private ComboBox comboBox5;
        private ComboBox comboBox6;
        private Button button2;
        public TextBox medNameBox;
        public TextBox quantityOnHandBox;
        public ComboBox doseUnitNameBox;
        public ComboBox doseFormBox;
        public FractionUpDown freqCountBox;
        public Label label14;
        public NumericUpDown freqDailyBox;
        public DateTimePicker refillBox;
        public DateTimePicker startDateBox;
        public DateTimePicker endDateBox;
        public TextBox doseReasonBox;
        public Button button1;
        public ComboBox documentsBox;
        public Button addBtn;
        public TextBox textBox4;
        public ComboBox frequencyBox;
        public TextBox DosageBox;
        public ComboBox freqTimeBox;
        public ComboBox practitionerBox;
        public ComboBox pharmacyBox;
        public Button removeBtn;
        public Button openDocBtn;
        public Button daysBtn;
        public Label label11;
        private Label label15;
        public DateTimePicker lastUpdatedBox;
        private TextBox textBox1;
    }
}