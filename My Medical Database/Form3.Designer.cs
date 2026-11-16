namespace My_Medical_Database
{
    partial class Form3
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
            bloodTypeComboBox = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            ClrBtn = new Button();
            birthDatePicker = new DateTimePicker();
            label6 = new Label();
            genderComboBox = new ComboBox();
            label5 = new Label();
            lastNameBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            firstNameBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label11 = new Label();
            label12 = new Label();
            heightBox = new TextBox();
            feetBox = new TextBox();
            inchBox = new TextBox();
            label13 = new Label();
            SuspendLayout();
            // 
            // bloodTypeComboBox
            // 
            bloodTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            bloodTypeComboBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bloodTypeComboBox.FormattingEnabled = true;
            bloodTypeComboBox.Items.AddRange(new object[] { "O Positive", "O Negative", "A Positive", "A Negative", "B Positive", "B Negative", "AB Positive", "AB Negative", "..." });
            bloodTypeComboBox.Location = new Point(110, 311);
            bloodTypeComboBox.Name = "bloodTypeComboBox";
            bloodTypeComboBox.Size = new Size(168, 25);
            bloodTypeComboBox.TabIndex = 5;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(18, 316);
            label10.Name = "label10";
            label10.Size = new Size(77, 17);
            label10.TabIndex = 35;
            label10.Text = "Blood Type";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(257, 275);
            label9.Name = "label9";
            label9.Size = new Size(47, 17);
            label9.TabIndex = 34;
            label9.Text = "Inches";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(155, 275);
            label8.Name = "label8";
            label8.Size = new Size(34, 17);
            label8.TabIndex = 32;
            label8.Text = "Feet";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(18, 277);
            label7.Name = "label7";
            label7.Size = new Size(50, 17);
            label7.TabIndex = 30;
            label7.Text = "Height";
            // 
            // ClrBtn
            // 
            ClrBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ClrBtn.ForeColor = Color.Red;
            ClrBtn.Location = new Point(358, 235);
            ClrBtn.Name = "ClrBtn";
            ClrBtn.Size = new Size(49, 24);
            ClrBtn.TabIndex = 29;
            ClrBtn.Text = "Clear";
            ClrBtn.UseVisualStyleBackColor = true;
            ClrBtn.Click += ClrBtn_Click;
            // 
            // birthDatePicker
            // 
            birthDatePicker.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            birthDatePicker.Location = new Point(110, 234);
            birthDatePicker.Name = "birthDatePicker";
            birthDatePicker.Size = new Size(243, 25);
            birthDatePicker.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(18, 238);
            label6.Name = "label6";
            label6.Size = new Size(71, 17);
            label6.TabIndex = 27;
            label6.Text = "Birth Date";
            // 
            // genderComboBox
            // 
            genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genderComboBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            genderComboBox.FormattingEnabled = true;
            genderComboBox.Items.AddRange(new object[] { "Male", "Female", "..." });
            genderComboBox.Location = new Point(110, 195);
            genderComboBox.Name = "genderComboBox";
            genderComboBox.Size = new Size(121, 25);
            genderComboBox.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(16, 199);
            label5.Name = "label5";
            label5.Size = new Size(52, 17);
            label5.TabIndex = 25;
            label5.Text = "Gender";
            // 
            // lastNameBox
            // 
            lastNameBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lastNameBox.Location = new Point(110, 153);
            lastNameBox.Name = "lastNameBox";
            lastNameBox.Size = new Size(470, 29);
            lastNameBox.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(91, 160);
            label3.Name = "label3";
            label3.Size = new Size(13, 17);
            label3.TabIndex = 23;
            label3.Text = "*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(16, 159);
            label4.Name = "label4";
            label4.Size = new Size(73, 17);
            label4.TabIndex = 22;
            label4.Text = "Last Name";
            // 
            // firstNameBox
            // 
            firstNameBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstNameBox.Location = new Point(110, 113);
            firstNameBox.Name = "firstNameBox";
            firstNameBox.Size = new Size(470, 29);
            firstNameBox.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(91, 119);
            label2.Name = "label2";
            label2.Size = new Size(13, 17);
            label2.TabIndex = 20;
            label2.Text = "*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 119);
            label1.Name = "label1";
            label1.Size = new Size(75, 17);
            label1.TabIndex = 18;
            label1.Text = "First Name";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Green;
            label11.Location = new Point(21, 33);
            label11.Name = "label11";
            label11.Size = new Size(113, 25);
            label11.TabIndex = 37;
            label11.Text = "Add Profile";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(435, 274);
            label12.Name = "label12";
            label12.Size = new Size(24, 15);
            label12.TabIndex = 38;
            label12.Text = "cm";
            // 
            // heightBox
            // 
            heightBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            heightBox.Location = new Point(334, 272);
            heightBox.MaxLength = 3;
            heightBox.Name = "heightBox";
            heightBox.Size = new Size(100, 25);
            heightBox.TabIndex = 4;
            heightBox.Text = "0";
            heightBox.WordWrap = false;
            heightBox.TextChanged += HeightBox_TextChanged;
            heightBox.MouseDown += HeightBox_MouseDown;
            // 
            // feetBox
            // 
            feetBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            feetBox.Location = new Point(110, 272);
            feetBox.MaxLength = 1;
            feetBox.Name = "feetBox";
            feetBox.Size = new Size(41, 25);
            feetBox.TabIndex = 43;
            feetBox.Text = "0";
            feetBox.WordWrap = false;
            feetBox.TextChanged += FeetBox_TextChanged;
            feetBox.MouseDown += FeetBox_MouseDown;
            // 
            // inchBox
            // 
            inchBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inchBox.Location = new Point(204, 272);
            inchBox.MaxLength = 2;
            inchBox.Name = "inchBox";
            inchBox.Size = new Size(49, 25);
            inchBox.TabIndex = 44;
            inchBox.Text = "0";
            inchBox.WordWrap = false;
            inchBox.TextChanged += InchBox_TextChanged;
            inchBox.MouseDown += InchBox_MouseDown;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(527, 291);
            label13.Name = "label13";
            label13.Size = new Size(44, 15);
            label13.TabIndex = 45;
            label13.Text = "label13";
            label13.Visible = false;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.DarkGray;
            ClientSize = new Size(821, 464);
            ControlBox = false;
            Controls.Add(label13);
            Controls.Add(inchBox);
            Controls.Add(feetBox);
            Controls.Add(heightBox);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(bloodTypeComboBox);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(ClrBtn);
            Controls.Add(birthDatePicker);
            Controls.Add(label6);
            Controls.Add(genderComboBox);
            Controls.Add(label5);
            Controls.Add(lastNameBox);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(firstNameBox);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form3";
            StartPosition = FormStartPosition.Manual;
            Text = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        public DateTimePicker birthDatePicker;
        private TextBox textBox1;
        private NumericUpDown numericUpDown1;
        public ComboBox bloodTypeComboBox;
        public Label label10;
        public Label label9;
        public Label label8;
        public Label label7;
        public Button ClrBtn;
        public Label label6;
        public ComboBox genderComboBox;
        public Label label5;
        public TextBox lastNameBox;
        public Label label3;
        public Label label4;
        public TextBox firstNameBox;
        public Label label2;
        public Label label1;
        public Label label12;
        public TextBox heightBox;
        public TextBox feetBox;
        public TextBox inchBox;
        public Label label11;
        public Label label13;
    }
}