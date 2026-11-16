namespace My_Medical_Database
{
    partial class Form7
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
            locationBox = new TextBox();
            label6 = new Label();
            faxBox = new TextBox();
            phoneBox = new TextBox();
            webBox = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pharmacyNameBox = new TextBox();
            label11 = new Label();
            SuspendLayout();
            // 
            // noteBox
            // 
            noteBox.Location = new Point(162, 233);
            noteBox.Multiline = true;
            noteBox.Name = "noteBox";
            noteBox.Size = new Size(343, 78);
            noteBox.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(38, 238);
            label8.Name = "label8";
            label8.Size = new Size(95, 17);
            label8.TabIndex = 32;
            label8.Text = "Details / Note";
            // 
            // locationBox
            // 
            locationBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            locationBox.Location = new Point(162, 198);
            locationBox.Name = "locationBox";
            locationBox.Size = new Size(343, 29);
            locationBox.TabIndex = 29;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(36, 203);
            label6.Name = "label6";
            label6.Size = new Size(61, 17);
            label6.TabIndex = 28;
            label6.Text = "Location";
            // 
            // faxBox
            // 
            faxBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            faxBox.Location = new Point(162, 130);
            faxBox.Name = "faxBox";
            faxBox.Size = new Size(343, 29);
            faxBox.TabIndex = 34;
            // 
            // phoneBox
            // 
            this.phoneBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.phoneBox.Location = new Point(162, 96);
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.Size = new Size(343, 29);
            this.phoneBox.TabIndex = 26;
            // 
            // webBox
            // 
            webBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            webBox.Location = new Point(162, 164);
            webBox.Name = "webBox";
            webBox.Size = new Size(343, 29);
            webBox.TabIndex = 25;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(35, 168);
            label5.Name = "label5";
            label5.Size = new Size(114, 17);
            label5.TabIndex = 24;
            label5.Text = "Web Site / Portal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(35, 133);
            label4.Name = "label4";
            label4.Size = new Size(29, 17);
            label4.TabIndex = 23;
            label4.Text = "Fax";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(35, 97);
            label3.Name = "label3";
            label3.Size = new Size(47, 17);
            label3.TabIndex = 22;
            label3.Text = "Phone";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(142, 66);
            label2.Name = "label2";
            label2.Size = new Size(14, 17);
            label2.TabIndex = 21;
            label2.Text = "*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 66);
            label1.Name = "label1";
            label1.Size = new Size(108, 17);
            label1.TabIndex = 20;
            label1.Text = "Pharmacy Name";
            // 
            // pharmacyNameBox
            // 
            pharmacyNameBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            pharmacyNameBox.Location = new Point(162, 62);
            pharmacyNameBox.Name = "pharmacyNameBox";
            pharmacyNameBox.Size = new Size(343, 29);
            pharmacyNameBox.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.Highlight;
            label11.Location = new Point(21, 10);
            label11.Name = "label11";
            label11.Size = new Size(121, 21);
            label11.TabIndex = 18;
            label11.Text = "Add Pharmacy";
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(569, 359);
            ControlBox = false;
            Controls.Add(noteBox);
            Controls.Add(label8);
            Controls.Add(locationBox);
            Controls.Add(label6);
            Controls.Add(faxBox);
            Controls.Add(phoneBox);
            Controls.Add(webBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pharmacyNameBox);
            Controls.Add(label11);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form7";
            StartPosition = FormStartPosition.Manual;
            Text = "Form7";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public TextBox noteBox;
        private Label label8;
        public TextBox locationBox;
        private Label label6;
        public TextBox faxBox;
        public TextBox phoneBox;
        public TextBox webBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        public TextBox pharmacyNameBox;
        public Label label11;
    }
}