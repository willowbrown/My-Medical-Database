namespace My_Medical_Database
{
    partial class Form6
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
            noteBox = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            typeComboBox = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            practitionerNameBox = new TextBox();
            label11 = new Label();
            faxBox = new TextBox();
            webLinkBox = new TextBox();
            phoneNumberBox = new TextBox();
            label9 = new Label();
            locationBox = new TextBox();
            label10 = new Label();
            label12 = new Label();
            emailBox = new TextBox();
            practAddrBox = new TextBox();
            SuspendLayout();
            // 
            // noteBox
            // 
            noteBox.Location = new Point(166, 368);
            noteBox.Multiline = true;
            noteBox.Name = "noteBox";
            noteBox.Size = new Size(343, 78);
            noteBox.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(36, 378);
            label8.Name = "label8";
            label8.Size = new Size(42, 17);
            label8.TabIndex = 32;
            label8.Text = " Note";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(36, 310);
            label7.Name = "label7";
            label7.Size = new Size(109, 17);
            label7.TabIndex = 30;
            label7.Text = "Website / Portal";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(36, 241);
            label6.Name = "label6";
            label6.Size = new Size(29, 17);
            label6.TabIndex = 28;
            label6.Text = "Fax";
            // 
            // typeComboBox
            // 
            typeComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Items.AddRange(new object[] { "Addiction", "Allergy", "Anesthesiologist", "Behavioral Therapist", "Birth Coach", "Cardiologist", "Chiropractor", "Colon && Rectal", "Counselor", "Critical Care Specialist", "Dentist", "Dermatologist", "Emergency Medicine", "Endocrinologist", "Family Medicine", "Gastroenterologist", "Genetric Medicine", "Health Coach", "Home Care Nurse", "Hospice Specialist", "Infectous Desease Specialist", "Internal Medicine", "Lactation Specialist", "Licsnsed Practical Nurse (LPN)", "Massage Therapist", "Neurologist", "Nuclear Medicine", "Nurse Practitioner (NP)", "Nutritionist", "Obstetrician && Gynecologist (OB/GYN)", "Oncologist", "Ophthalmologist", "Orthodontist", "Orthopedic Surgeon", "Osteopath", "Other Doctor", "Other Nurse", "Otolaryngologist (ENT)", "Pathologist", "Pediatrician", "Periodontist", "Physical Medicine && Rehabilitation", "Physical Therapist", "Plastic Surgeon", "Podiatrist", "Preventive Medicine", "Psychiatric Nurse Practitioner", "Psychiatric PA", "Psychiatrist", "Psychologist", "Radiologist", "Registered Nurse (RN)", "Rheumatologist", "Sleep Specialist", "Speech Therapist", "Sports Medicine Specialist", "Surgeon", "Surgical Assistent Registered Nurse", "Therapist (LCSW, LPC, LMFT)", "Urologist" });
            typeComboBox.Location = new Point(166, 127);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(343, 29);
            typeComboBox.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(36, 207);
            label4.Name = "label4";
            label4.Size = new Size(47, 17);
            label4.TabIndex = 23;
            label4.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(36, 132);
            label3.Name = "label3";
            label3.Size = new Size(63, 17);
            label3.TabIndex = 22;
            label3.Text = "Specialty";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(111, 95);
            label2.Name = "label2";
            label2.Size = new Size(14, 17);
            label2.TabIndex = 21;
            label2.Text = "*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(36, 95);
            label1.Name = "label1";
            label1.Size = new Size(80, 17);
            label1.TabIndex = 20;
            label1.Text = "Practitioner";
            // 
            // practitionerNameBox
            // 
            practitionerNameBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            practitionerNameBox.Location = new Point(166, 93);
            practitionerNameBox.Name = "practitionerNameBox";
            practitionerNameBox.Size = new Size(343, 29);
            practitionerNameBox.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.Highlight;
            label11.Location = new Point(26, 32);
            label11.Name = "label11";
            label11.Size = new Size(135, 21);
            label11.TabIndex = 18;
            label11.Text = "Add Practitioner";
            // 
            // faxBox
            // 
            faxBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            faxBox.Location = new Point(166, 236);
            faxBox.Name = "faxBox";
            faxBox.Size = new Size(343, 29);
            faxBox.TabIndex = 35;
            // 
            // webLinkBox
            // 
            webLinkBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            webLinkBox.Location = new Point(166, 308);
            webLinkBox.Name = "webLinkBox";
            webLinkBox.Size = new Size(343, 23);
            webLinkBox.TabIndex = 37;
            webLinkBox.Text = "https://";
            webLinkBox.WordWrap = false;
            // 
            // phoneNumberBox
            // 
            phoneNumberBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            phoneNumberBox.Location = new Point(166, 200);
            phoneNumberBox.Name = "phoneNumberBox";
            phoneNumberBox.Size = new Size(343, 29);
            phoneNumberBox.TabIndex = 38;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(36, 342);
            label9.Name = "label9";
            label9.Size = new Size(61, 17);
            label9.TabIndex = 39;
            label9.Text = "Location";
            // 
            // locationBox
            // 
            locationBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            locationBox.Location = new Point(166, 338);
            locationBox.Name = "locationBox";
            locationBox.Size = new Size(343, 23);
            locationBox.TabIndex = 40;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(36, 171);
            label10.Name = "label10";
            label10.Size = new Size(57, 17);
            label10.TabIndex = 41;
            label10.Text = "Address";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(36, 276);
            label12.Name = "label12";
            label12.Size = new Size(42, 17);
            label12.TabIndex = 43;
            label12.Text = "Email";
            // 
            // emailBox
            // 
            emailBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            emailBox.Location = new Point(166, 272);
            emailBox.Name = "emailBox";
            emailBox.Size = new Size(343, 29);
            emailBox.TabIndex = 44;
            // 
            // practAddrBox
            // 
            practAddrBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            practAddrBox.Location = new Point(166, 163);
            practAddrBox.Name = "practAddrBox";
            practAddrBox.Size = new Size(343, 29);
            practAddrBox.TabIndex = 45;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(620, 507);
            ControlBox = false;
            Controls.Add(practAddrBox);
            Controls.Add(emailBox);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(locationBox);
            Controls.Add(label9);
            Controls.Add(phoneNumberBox);
            Controls.Add(webLinkBox);
            Controls.Add(faxBox);
            Controls.Add(noteBox);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(typeComboBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(practitionerNameBox);
            Controls.Add(label11);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form6";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.Manual;
            Text = "Form6";
            Load += Form6_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public TextBox noteBox;
        private Label label8;
        private Label label7;
        private Label label6;
        public ComboBox typeComboBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        public TextBox practitionerNameBox;
        public Label label11;
        private TextBox textBox1;
        private TextBox FaxBox;
        private Label label9;
        public TextBox faxBox;
        public TextBox webLinkBox;
        public TextBox phoneNumberBox;
        public TextBox locationBox;
        private Label label10;
        private TextBox textBox2;
        private Label label12;
        public TextBox emailBox;
        public TextBox practAddrBox;
    }
}