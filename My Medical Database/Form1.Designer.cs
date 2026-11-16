namespace My_Medical_Database
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            MedicationsBtn = new Button();
            statusStrip1 = new StatusStrip();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            EditSelectedBtn = new Button();
            ConditionsBtn = new Button();
            ReadingsBtn = new Button();
            AllergiesBtn = new Button();
            NotesBtn = new Button();
            InsurancesBtn = new Button();
            DocumentsBtn = new Button();
            PractitionersBtn = new Button();
            ProfileBtn = new Button();
            contextMenuStrip2 = new ContextMenuStrip(components);
            addNewProfileBtn = new ToolStripMenuItem();
            editProfileBtn = new ToolStripMenuItem();
            deleteProfileToolStripMenuItem = new ToolStripMenuItem();
            exportKeyMenuItem = new ToolStripMenuItem();
            MedicalHistoryBtn = new Button();
            ContactsBtn = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            PharmacyBtn = new Button();
            databaseToolBox = new Panel();
            cancelBtn = new Button();
            SaveBtn = new Button();
            button3 = new Button();
            EditBtn = new Button();
            AddBtn = new Button();
            panel2 = new Panel();
            toDateBox = new Label();
            fromDateBox = new Label();
            label3 = new Label();
            label2 = new Label();
            profileBox = new ComboBox();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            databaseToolBox.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // MedicationsBtn
            // 
            MedicationsBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MedicationsBtn.Image = Resources.Medications;
            MedicationsBtn.ImageAlign = ContentAlignment.BottomCenter;
            MedicationsBtn.Location = new Point(3, 1);
            MedicationsBtn.Name = "MedicationsBtn";
            MedicationsBtn.Size = new Size(88, 126);
            MedicationsBtn.TabIndex = 0;
            MedicationsBtn.Text = "Medications";
            MedicationsBtn.TextAlign = ContentAlignment.BottomCenter;
            MedicationsBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            MedicationsBtn.UseVisualStyleBackColor = true;
            MedicationsBtn.Click += MedicationsBtn_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.AutoSize = false;
            statusStrip1.Location = new Point(0, 714);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1636, 32);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(panel1);
            groupBox1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.ControlDarkDark;
            groupBox1.Location = new Point(0, 197);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1636, 517);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Medications1";
            groupBox1.Visible = false;
            // 
            // panel1
            // 
            // label4..label13 were fixed medication headings ("Name of Medicine", "Dosage", ...) drawn above
            // the grid. They never changed, so every list looked like the medication list. The grid now
            // shows its own column headers, which each Show... method sets for its list.
            panel1.Controls.Add(dataGridView1);
            panel1.Dock = DockStyle.Fill;
            panel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.Location = new Point(3, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(1630, 483);
            panel1.TabIndex = 0;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(495, 24);
            label13.Name = "label13";
            label13.Size = new Size(88, 17);
            label13.TabIndex = 10;
            label13.Text = "Reason/Note";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(1073, 24);
            label12.Name = "label12";
            label12.Size = new Size(64, 17);
            label12.TabIndex = 9;
            label12.Text = "End Date";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(888, 24);
            label11.Name = "label11";
            label11.Size = new Size(70, 17);
            label11.TabIndex = 8;
            label11.Text = "Start Date";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(1517, 24);
            label10.Name = "label10";
            label10.Size = new Size(62, 17);
            label10.TabIndex = 7;
            label10.Text = "Refill On";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(1416, 23);
            label9.Name = "label9";
            label9.Size = new Size(63, 17);
            label9.TabIndex = 6;
            label9.Text = "On Hand";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(1260, 24);
            label8.Name = "label8";
            label8.Size = new Size(68, 17);
            label8.TabIndex = 5;
            label8.Text = "Pharmacy";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(737, 23);
            label7.Name = "label7";
            label7.Size = new Size(69, 17);
            label7.TabIndex = 4;
            label7.Text = "Prescriber";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(296, 23);
            label6.Name = "label6";
            label6.Size = new Size(71, 17);
            label6.TabIndex = 3;
            label6.Text = "Frequency";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(191, 24);
            label5.Name = "label5";
            label5.Size = new Size(54, 17);
            label5.TabIndex = 2;
            label5.Text = "Dosage";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 9.75F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(3, 24);
            label4.Name = "label4";
            label4.Size = new Size(124, 17);
            label4.TabIndex = 1;
            label4.Text = "Name of Medicine";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ColumnHeadersVisible = true;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 43);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ShowCellErrors = false;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.ShowRowErrors = false;
            dataGridView1.Size = new Size(1630, 440);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Image = Resources.Addbtn1;
            button1.Location = new Point(751, 0);
            button1.Name = "button1";
            button1.Size = new Size(42, 42);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = true;
            // 
            // EditSelectedBtn
            // 
            EditSelectedBtn.BackgroundImageLayout = ImageLayout.Center;
            EditSelectedBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditSelectedBtn.Image = Resources.editBtn;
            EditSelectedBtn.Location = new Point(798, 0);
            EditSelectedBtn.Name = "EditSelectedBtn";
            EditSelectedBtn.Size = new Size(42, 42);
            EditSelectedBtn.TabIndex = 3;
            EditSelectedBtn.UseVisualStyleBackColor = true;
            // 
            // ConditionsBtn
            // 
            ConditionsBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConditionsBtn.Image = Resources.Conditions;
            ConditionsBtn.ImageAlign = ContentAlignment.BottomCenter;
            ConditionsBtn.Location = new Point(264, 1);
            ConditionsBtn.Name = "ConditionsBtn";
            ConditionsBtn.Size = new Size(88, 126);
            ConditionsBtn.TabIndex = 5;
            ConditionsBtn.Text = "Conditions";
            ConditionsBtn.TextAlign = ContentAlignment.BottomCenter;
            ConditionsBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            ConditionsBtn.UseVisualStyleBackColor = true;
            ConditionsBtn.Click += ConditionsBtn_Click;
            // 
            // ReadingsBtn
            // 
            ReadingsBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReadingsBtn.Image = Resources.ReadingsBtn;
            ReadingsBtn.ImageAlign = ContentAlignment.BottomCenter;
            ReadingsBtn.Location = new Point(351, 1);
            ReadingsBtn.Name = "ReadingsBtn";
            ReadingsBtn.Size = new Size(88, 126);
            ReadingsBtn.TabIndex = 6;
            ReadingsBtn.Text = "Readings";
            ReadingsBtn.TextAlign = ContentAlignment.BottomCenter;
            ReadingsBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            ReadingsBtn.UseVisualStyleBackColor = true;
            ReadingsBtn.Click += ReadingsBtn_Click;
            // 
            // AllergiesBtn
            // 
            AllergiesBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AllergiesBtn.Image = Resources.Allergies1;
            AllergiesBtn.ImageAlign = ContentAlignment.BottomCenter;
            AllergiesBtn.Location = new Point(177, 1);
            AllergiesBtn.Name = "AllergiesBtn";
            AllergiesBtn.Size = new Size(88, 126);
            AllergiesBtn.TabIndex = 4;
            AllergiesBtn.Text = "Allergies";
            AllergiesBtn.TextAlign = ContentAlignment.BottomCenter;
            AllergiesBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            AllergiesBtn.UseVisualStyleBackColor = true;
            AllergiesBtn.Click += AllergiesBtn_Click;
            // 
            // NotesBtn
            // 
            NotesBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NotesBtn.Image = Resources.Notes;
            NotesBtn.ImageAlign = ContentAlignment.BottomCenter;
            NotesBtn.Location = new Point(438, 1);
            NotesBtn.Name = "NotesBtn";
            NotesBtn.Size = new Size(88, 126);
            NotesBtn.TabIndex = 7;
            NotesBtn.Text = "Notes";
            NotesBtn.TextAlign = ContentAlignment.BottomCenter;
            NotesBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            NotesBtn.UseVisualStyleBackColor = true;
            NotesBtn.Click += NotesBtn_Click;
            // 
            // InsurancesBtn
            // 
            InsurancesBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InsurancesBtn.Image = Resources.Insurances;
            InsurancesBtn.ImageAlign = ContentAlignment.BottomCenter;
            InsurancesBtn.Location = new Point(525, 1);
            InsurancesBtn.Name = "InsurancesBtn";
            InsurancesBtn.Size = new Size(88, 126);
            InsurancesBtn.TabIndex = 8;
            InsurancesBtn.Text = "Insurances";
            InsurancesBtn.TextAlign = ContentAlignment.BottomCenter;
            InsurancesBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            InsurancesBtn.UseVisualStyleBackColor = true;
            InsurancesBtn.Click += InsurancesBtn_Click;
            // 
            // DocumentsBtn
            // 
            DocumentsBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DocumentsBtn.Image = Resources.Documents;
            DocumentsBtn.ImageAlign = ContentAlignment.BottomCenter;
            DocumentsBtn.Location = new Point(612, 1);
            DocumentsBtn.Name = "DocumentsBtn";
            DocumentsBtn.Size = new Size(88, 126);
            DocumentsBtn.TabIndex = 9;
            DocumentsBtn.Text = "Documents";
            DocumentsBtn.TextAlign = ContentAlignment.BottomCenter;
            DocumentsBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            DocumentsBtn.UseVisualStyleBackColor = true;
            DocumentsBtn.Click += DocumentsBtn_Click;
            // 
            // PractitionersBtn
            // 
            PractitionersBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PractitionersBtn.Image = Resources.Practitioners;
            PractitionersBtn.ImageAlign = ContentAlignment.BottomCenter;
            PractitionersBtn.Location = new Point(699, 1);
            PractitionersBtn.Name = "PractitionersBtn";
            PractitionersBtn.Size = new Size(88, 126);
            PractitionersBtn.TabIndex = 10;
            PractitionersBtn.Text = "Practitioners";
            PractitionersBtn.TextAlign = ContentAlignment.BottomCenter;
            PractitionersBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            PractitionersBtn.UseVisualStyleBackColor = true;
            PractitionersBtn.Click += PractitionersBtn_Click;
            // 
            // ProfileBtn
            // 
            ProfileBtn.ContextMenuStrip = contextMenuStrip2;
            ProfileBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProfileBtn.Image = Resources.Profile;
            ProfileBtn.ImageAlign = ContentAlignment.BottomCenter;
            ProfileBtn.Location = new Point(786, 1);
            ProfileBtn.Name = "ProfileBtn";
            ProfileBtn.Size = new Size(88, 126);
            ProfileBtn.TabIndex = 11;
            ProfileBtn.Text = "Profile";
            ProfileBtn.TextAlign = ContentAlignment.BottomCenter;
            ProfileBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            ProfileBtn.UseVisualStyleBackColor = true;
            ProfileBtn.Click += ProfileBtn_Click;
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.Items.AddRange(new ToolStripItem[] { addNewProfileBtn, editProfileBtn, deleteProfileToolStripMenuItem, new ToolStripSeparator(), exportKeyMenuItem });
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(161, 70);
            // 
            // addNewProfileBtn
            // 
            addNewProfileBtn.Name = "addNewProfileBtn";
            addNewProfileBtn.Size = new Size(160, 22);
            addNewProfileBtn.Text = "Add New Profile";
            addNewProfileBtn.Click += AddNewProfileBtn_Click;
            // 
            // editProfileBtn
            // 
            editProfileBtn.Name = "editProfileBtn";
            editProfileBtn.Size = new Size(160, 22);
            editProfileBtn.Text = "Edit Profile";
            editProfileBtn.Click += EditProfileBtn_Click;
            // 
            // deleteProfileToolStripMenuItem
            // 
            deleteProfileToolStripMenuItem.Name = "deleteProfileToolStripMenuItem";
            deleteProfileToolStripMenuItem.Size = new Size(160, 22);
            deleteProfileToolStripMenuItem.Text = "Delete Profile";
            deleteProfileToolStripMenuItem.Click += DeleteProfileBtn_Click;
            //
            // exportKeyMenuItem
            //
            exportKeyMenuItem.Name = "exportKeyMenuItem";
            exportKeyMenuItem.Size = new Size(180, 22);
            exportKeyMenuItem.Text = "Export Backup Key...";
            exportKeyMenuItem.Click += (_, _) => KeyStore.ExportInteractive(this);
            // 
            // MedicalHistoryBtn
            // 
            MedicalHistoryBtn.ContextMenuStrip = contextMenuStrip2;
            MedicalHistoryBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MedicalHistoryBtn.Image = Resources.History;
            MedicalHistoryBtn.ImageAlign = ContentAlignment.BottomCenter;
            MedicalHistoryBtn.Location = new Point(873, 1);
            MedicalHistoryBtn.Name = "MedicalHistoryBtn";
            MedicalHistoryBtn.Size = new Size(88, 126);
            MedicalHistoryBtn.TabIndex = 12;
            MedicalHistoryBtn.Text = "History";
            MedicalHistoryBtn.TextAlign = ContentAlignment.BottomCenter;
            MedicalHistoryBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            MedicalHistoryBtn.UseVisualStyleBackColor = true;
            MedicalHistoryBtn.Click += MedicalHistoryBtn_Click;
            //
            // ContactsBtn
            //
            ContactsBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ContactsBtn.Image = Resources.Contacts;
            ContactsBtn.ImageAlign = ContentAlignment.BottomCenter;
            ContactsBtn.Location = new Point(960, 1);
            ContactsBtn.Name = "ContactsBtn";
            ContactsBtn.Size = new Size(88, 126);
            ContactsBtn.TabIndex = 27;
            ContactsBtn.Text = "Contacts";
            ContactsBtn.TextAlign = ContentAlignment.BottomCenter;
            ContactsBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            ContactsBtn.UseVisualStyleBackColor = true;
            ContactsBtn.Click += ContactsBtn_Click;
            //
            // pictureBox1
            // 
            pictureBox1.Image = Resources.MedicalSnake;
            pictureBox1.Location = new Point(12, 133);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(58, 58);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.BackColor = SystemColors.AppWorkspace;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.PeachPuff;
            label1.Location = new Point(76, 145);
            label1.Name = "label1";
            label1.Size = new Size(220, 30);
            label1.TabIndex = 14;
            label1.Text = "My Medical Manager";
            // 
            // PharmacyBtn
            // 
            PharmacyBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PharmacyBtn.Image = Resources.PharmacyListBtn;
            PharmacyBtn.ImageAlign = ContentAlignment.BottomCenter;
            PharmacyBtn.Location = new Point(90, 1);
            PharmacyBtn.Name = "PharmacyBtn";
            PharmacyBtn.Size = new Size(88, 126);
            PharmacyBtn.TabIndex = 16;
            PharmacyBtn.Text = "Pharmacy";
            PharmacyBtn.TextAlign = ContentAlignment.BottomCenter;
            PharmacyBtn.TextImageRelation = TextImageRelation.ImageAboveText;
            PharmacyBtn.UseVisualStyleBackColor = true;
            PharmacyBtn.Click += PharmacyBtn_Click;
            // 
            // databaseToolBox
            // 
            databaseToolBox.Controls.Add(cancelBtn);
            databaseToolBox.Controls.Add(SaveBtn);
            databaseToolBox.Controls.Add(button3);
            databaseToolBox.Controls.Add(EditBtn);
            databaseToolBox.Controls.Add(AddBtn);
            databaseToolBox.Location = new Point(1062, 31);
            databaseToolBox.Name = "databaseToolBox";
            databaseToolBox.Size = new Size(280, 72);
            databaseToolBox.TabIndex = 22;
            // 
            // cancelBtn
            // 
            cancelBtn.BackgroundImage = Resources.cancelBtn;
            cancelBtn.BackgroundImageLayout = ImageLayout.Zoom;
            cancelBtn.Location = new Point(166, 3);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(55, 65);
            cancelBtn.TabIndex = 4;
            cancelBtn.UseVisualStyleBackColor = true;
            cancelBtn.Visible = false;
            cancelBtn.Click += CancelBtn_Click;
            // 
            // SaveBtn
            // 
            SaveBtn.BackgroundImage = Resources.SaveBtn;
            SaveBtn.BackgroundImageLayout = ImageLayout.Zoom;
            SaveBtn.Location = new Point(222, 4);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(55, 65);
            SaveBtn.TabIndex = 3;
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Visible = false;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = Resources.Deletebtn;
            button3.BackgroundImageLayout = ImageLayout.Zoom;
            button3.Location = new Point(111, 3);
            button3.Name = "button3";
            button3.Size = new Size(55, 65);
            button3.TabIndex = 2;
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            button3.Click += DeleteBtn_Click;
            //
            // EditBtn
            // 
            EditBtn.BackgroundImage = Resources.editBtn;
            EditBtn.BackgroundImageLayout = ImageLayout.Zoom;
            EditBtn.Location = new Point(56, 3);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(55, 65);
            EditBtn.TabIndex = 1;
            EditBtn.UseVisualStyleBackColor = true;
            EditBtn.Visible = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // AddBtn
            // 
            AddBtn.BackgroundImage = Resources.Addbtn;
            AddBtn.BackgroundImageLayout = ImageLayout.Zoom;
            AddBtn.Location = new Point(1, 4);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(55, 65);
            AddBtn.TabIndex = 0;
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(toDateBox);
            panel2.Controls.Add(fromDateBox);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(327, 159);
            panel2.Name = "panel2";
            panel2.Size = new Size(581, 35);
            panel2.TabIndex = 24;
            panel2.Visible = false;
            // 
            // toDateBox
            // 
            toDateBox.BackColor = Color.White;
            toDateBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toDateBox.Location = new Point(354, 7);
            toDateBox.Name = "toDateBox";
            toDateBox.Size = new Size(221, 23);
            toDateBox.TabIndex = 26;
            toDateBox.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fromDateBox
            // 
            fromDateBox.BackColor = Color.White;
            fromDateBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fromDateBox.Location = new Point(72, 7);
            fromDateBox.Name = "fromDateBox";
            fromDateBox.Size = new Size(221, 23);
            fromDateBox.TabIndex = 25;
            fromDateBox.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(303, 11);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 23;
            label3.Text = "To Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 11);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 22;
            label2.Text = "From Date";
            // 
            // profileBox
            // 
            profileBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            profileBox.DropDownStyle = ComboBoxStyle.DropDownList;
            profileBox.FormattingEnabled = true;
            profileBox.Location = new Point(451, 129);
            profileBox.Name = "profileBox";
            profileBox.Size = new Size(358, 29);
            profileBox.TabIndex = 26;
            profileBox.SelectedIndexChanged += ProfileBox_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(1636, 746);
            Controls.Add(profileBox);
            Controls.Add(panel2);
            Controls.Add(databaseToolBox);
            Controls.Add(PharmacyBtn);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(ContactsBtn);
            Controls.Add(MedicalHistoryBtn);
            Controls.Add(ProfileBtn);
            Controls.Add(PractitionersBtn);
            Controls.Add(DocumentsBtn);
            Controls.Add(InsurancesBtn);
            Controls.Add(NotesBtn);
            Controls.Add(ReadingsBtn);
            Controls.Add(ConditionsBtn);
            Controls.Add(AllergiesBtn);
            Controls.Add(groupBox1);
            Controls.Add(statusStrip1);
            Controls.Add(MedicationsBtn);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimumSize = new Size(1313, 785);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Medical Manager";
            Load += Form1_Load;
            Shown += Form1_Shown;
            groupBox1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            databaseToolBox.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button MedicationsBtn;
        private Button ContactsBtn;
        private StatusStrip statusStrip1;
        private Button button1;
        private Button EditSelectedBtn;
        private Button ConditionsBtn;
        private Button ReadingsBtn;
        private Button AllergiesBtn;
        private Button NotesBtn;
        private Button InsurancesBtn;
        private Button DocumentsBtn;
        private Button PractitionersBtn;
        private Button ProfileBtn;
        private Button MedicalHistoryBtn;
        private ContextMenuStrip contextMenuStrip2;
        private ToolStripMenuItem deleteProfileToolStripMenuItem;
        private ToolStripMenuItem exportKeyMenuItem;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
        private Button PharmacyBtn;
        public GroupBox groupBox1;
        public Button AddBtn;
        public Button SaveBtn;
        public Panel databaseToolBox;
        public ToolStripMenuItem editProfileBtn;
        public ToolStripMenuItem addNewProfileBtn;
        private DataGridView dataGridView1;
        public Button EditBtn;
        private Panel panel2;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label fromDateBox;
        private Label toDateBox;
        private Label label6;
        public Button button3;
        public Button cancelBtn;
        private Label label7;
        private Label label8;
        private Label label10;
        private Label label9;
        private Label label13;
        private Label label12;
        private Label label11;
        private ComboBox profileBox;
    }
}
