using My_Medical_Database.Properties;
using System.Collections;
using System.Data;
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;
using File = System.IO.File;

namespace My_Medical_Database
{

    public partial class Form1 : Form
    {
        public string? modding;
        private bool? isnewprofile;
        private string? currentform;
        private string? currentdatabase;
        private string? medname;
        private string? doseunitname;
        private string? doseformname;
        private string? freqintname;
        private string? note;
        private double? dosequantity;
        private string? strength;
        private int? numofintvs;
        private string? practid;
        private string? startdate;
        private string? enddate;
        private string? pharmid;
        private string? lastupd;
        private int? quantonhand;
        private string? refilldate;
        private static string? Password;
        private static string? fname;
        private static string? lname;
        private string? dob;
        private string? gender;
        private string? dosereason;
        private int? height;
        private static int? databaseid;
        /// <summary>
        /// The current profile's database file name. Always the saved CurrentDatabase setting, so it can
        /// never be left unset (it used to be a separate copy that was null on first run, which crashed
        /// any section opened before the first profile was saved).
        /// </summary>
        public static string? databasename
        {
            get => Settings.Default.CurrentDatabase;
            set { if (!string.IsNullOrEmpty(value)) Settings.Default.CurrentDatabase = value; }
        }
        private string? bloodtype;
        private static string? firstname;
        private static string? lastname;
        private bool data_Entry_OK;
        private string? allergyname;
        private string? allergytype;
        private string? allergyseverity;
        private string? allergystartdate;
        private string? allergyenddate;
        private string? allergynote;

        private string? practitionername;
        private string? practitionerspecialty;
        private string? practitionerPhone;
        private string? practitionerAddress;
        private string? practitionerFax;
        private string? practitionerEmail;
        private string? practitionerWebsite;
        private string? practitionerLocation;
        private string? practitionernote;
        private int? practitionerid;
        private bool isdone;
        private int? profileid;
        private string? pharmacyname;
        private string? strengthval;
        private string? pharmacyphone;
        private string? pharmacyfax;
        private string? pharmacyweb;
        private string? pharmacylocation;
        private string? pharmacynote;
        private static bool? allergystatus;
        private static object? formid;
        private static object? profileID;
        private static string? pw;
        private static string? maindatabasename = @"C:\Users\Public\Documents\mmd\MyMedicalDatabase.db";
        private static string? medsql = "SELECT m.ID, m.practitioner_id AS Medication_Name, p.Name AS Practitioner_Name FROM medication m JOIN practitioner p ON m.ID = p.ID;";
        private static string? strenghtval;
        private static readonly string? folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments) + @"\mmd\";





        public Form1()
        {
            InitializeComponent();
            CleanUpTempDocuments();
            FormClosed += (_, _) => CleanUpTempDocuments();
            dataGridView1.SizeChanged += (_, _) => AutoSizeGridColumns();

            modding = "";
            Directory.CreateDirectory(folderPath!);   // CreateFile fails if the mmd folder doesn't exist yet
            if (!File.Exists(maindatabasename)) CreateMainDatabase();

            // The last-used profile is kept in the main database, so every build of the app (Debug, x64, ...)
            // opens the same one. Visual Studio gives each build its own Settings file, which used to differ.
            string? lastUsed = GetAppState("current_database");
            if (!string.IsNullOrEmpty(lastUsed) && File.Exists(Path.Combine(folderPath!, lastUsed)))
                Settings.Default.CurrentDatabase = lastUsed;

            if (!CheckIfDataInMainDatabase())
            {
                // No profiles yet: make a database for the first one and ask for its details.
                if (string.IsNullOrEmpty(Settings.Default.CurrentDatabase) || !File.Exists(CurrentDbPath()))
                {
                    Settings.Default.CurrentDatabase = NewDatabaseName();
                    Settings.Default.Save();
                }
                CreateDatabase(CurrentDbPath());
                AddDataToDatabase(Settings.Default.CurrentDatabase!);
            }
            else
            {
                LoadProfiles();
                ShowMedList();
            }
        }

        // ---------- Profiles ----------
        // Each profile (person) has its own database file in the mmd folder, named with a random number.
        // The main database's "user" table lists them: database_name + encrypted first/last name.

        private sealed record ProfileItem(string DbName, string Display)
        {
            public override string ToString() => Display;
        }

        private bool loadingProfiles;
        private string? pendingNewProfileDb;      // set while "Add New Profile" is open
        private string? previousProfileDb;        // to switch back if that is cancelled
        private int? editingRecordId;             // row being edited in Form5/6/7

        private static string NewDatabaseName()
        {
            var rnd = new Random();
            string name;
            do { name = rnd.Next(1, 999999).ToString(); } while (File.Exists(Path.Combine(folderPath!, name)));
            return name;
        }

        private static string DecryptName(string? cipher, byte[] key, byte[] iv)
        {
            if (string.IsNullOrEmpty(cipher)) return "";
            try { return DecryptString(cipher, key, iv); }
            catch (FormatException) { return cipher; }               // older unencrypted value
            catch (CryptographicException) { return cipher; }
        }

        /// <summary>Fills the profile drop-down from the main database and selects the current profile.</summary>
        private void LoadProfiles()
        {
            byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
            byte[] iv = new byte[16];
            var items = new List<ProfileItem>();

            using (var conn = new SQLiteConnection($"Data Source={maindatabasename};Version=3;"))
            {
                conn.Open();
                using var cmd = new SQLiteCommand("SELECT database_name, first_name_encrypted, last_name_encrypted FROM user ORDER BY user_id", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    string db = r.Str(0);
                    if (db.Length == 0 || !File.Exists(Path.Combine(folderPath!, db))) continue;
                    string first = DecryptName(r.Str(1), key, iv), last = DecryptName(r.Str(2), key, iv);
                    items.Add(new ProfileItem(db, $"{last}, {first}"));
                }
            }

            loadingProfiles = true;
            try
            {
                profileBox.Items.Clear();
                foreach (var item in items.OrderBy(i => i.Display, StringComparer.CurrentCultureIgnoreCase))
                    profileBox.Items.Add(item);

                int idx = -1;
                for (int i = 0; i < profileBox.Items.Count; i++)
                    if (((ProfileItem)profileBox.Items[i]).DbName == Settings.Default.CurrentDatabase) { idx = i; break; }

                if (idx < 0 && profileBox.Items.Count > 0)
                {
                    idx = 0;   // saved setting is missing or stale: fall back to the first profile
                    UseProfileDatabase(((ProfileItem)profileBox.Items[0]).DbName);
                }
                else if (idx >= 0)
                {
                    UseProfileDatabase(Settings.Default.CurrentDatabase!);
                }
                profileBox.SelectedIndex = idx;
            }
            finally { loadingProfiles = false; }
        }

        /// <summary>Makes the given database file the current profile everywhere in the app.</summary>
        private void UseProfileDatabase(string dbName)
        {
            Settings.Default.CurrentDatabase = dbName;
            databasename = dbName;
            CreateDatabase(CurrentDbPath());   // CREATE TABLE IF NOT EXISTS: adds any tables an older file is missing
            profileID = null;
            Settings.Default.CurrentProfileID = GetProfileRowId() ?? 0;
            Settings.Default.Save();
            SetAppState("current_database", dbName);
        }

        // ---------- Small key/value store in the main database (shared by every build of the app) ----------

        private static SQLiteConnection OpenMain()
        {
            var conn = new SQLiteConnection($"Data Source={maindatabasename};Version=3;");
            conn.Open();
            using var create = new SQLiteCommand("CREATE TABLE IF NOT EXISTS app_state (key TEXT PRIMARY KEY, value TEXT)", conn);
            create.ExecuteNonQuery();
            return conn;
        }

        private static string? GetAppState(string key)
        {
            using var conn = OpenMain();
            using var cmd = new SQLiteCommand("SELECT value FROM app_state WHERE key = @k", conn);
            cmd.Parameters.AddWithValue("@k", key);
            return cmd.ExecuteScalar() as string;
        }

        private static void SetAppState(string key, string value)
        {
            using var conn = OpenMain();
            using var cmd = new SQLiteCommand("INSERT INTO app_state (key, value) VALUES (@k, @v) ON CONFLICT(key) DO UPDATE SET value = excluded.value", conn);
            cmd.Parameters.AddWithValue("@k", key);
            cmd.Parameters.AddWithValue("@v", value);
            cmd.ExecuteNonQuery();
        }

        private static int? GetProfileRowId()
        {
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand("SELECT ID FROM profile ORDER BY ID LIMIT 1", conn);
            var v = cmd.ExecuteScalar();
            return v is null or DBNull ? null : Convert.ToInt32(v);
        }

        private void ProfileBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (loadingProfiles || profileBox.SelectedItem is not ProfileItem p) return;
            if (p.DbName == Settings.Default.CurrentDatabase) return;

            if (MdiChildren.Length > 0)
            {
                MessageBox.Show("Please save or cancel the record you're working on before switching profiles.");
                loadingProfiles = true;
                for (int i = 0; i < profileBox.Items.Count; i++)
                    if (((ProfileItem)profileBox.Items[i]).DbName == Settings.Default.CurrentDatabase) profileBox.SelectedIndex = i;
                loadingProfiles = false;
                return;
            }

            UseProfileDatabase(p.DbName);
            RefreshCurrentView();
        }

        /// <summary>Re-shows whichever list is on screen (used after switching profiles).</summary>
        private void RefreshCurrentView()
        {
            var section = Sections.ForKey(groupBox1.Text);
            if (section != null) { RefreshSection(section); return; }
            switch (groupBox1.Text)
            {
                case "Allergies": AllergiesBtn.PerformClick(); break;
                case "Practitioner List": PractitionersBtn.PerformClick(); break;
                case "Pharmacy List": PharmacyBtn.PerformClick(); break;
                default: MedicationsBtn.PerformClick(); break;
            }
        }

        /// <summary>Saves the Add/Edit Profile form (Form3).</summary>
        private void SaveProfileFromForm(Form3 f3)
        {
            string first = f3.firstNameBox.Text.Trim(), last = f3.lastNameBox.Text.Trim();
            if (first.Length == 0 || last.Length == 0)
            {
                MessageBox.Show("Please enter both a first and last name.");
                return;
            }
            object height = double.TryParse(f3.heightBox.Text, out double h) ? h : DBNull.Value;

            byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
            byte[] iv = new byte[16];
            string encFirst = EncryptString(first, key, iv), encLast = EncryptString(last, key, iv);

            if (modding == "Inserting")
            {
                AddDataToMainDatabase(Settings.Default.CurrentDatabase!, first, last);
                using var conn = Db.OpenCurrent();
                const string sql = @"INSERT INTO profile (first_name, last_name, birth_date, gender, height_centimeters, database_id, blood_type)
                                     VALUES (@fname, @lname, @dob, @gender, @height, @databaseid, @bloodtype); SELECT last_insert_rowid();";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@fname", encFirst);
                cmd.Parameters.AddWithValue("@lname", encLast);
                cmd.Parameters.AddWithValue("@dob", f3.birthDatePicker.Value.ToLongDateString());
                cmd.Parameters.AddWithValue("@gender", f3.genderComboBox.Text);
                cmd.Parameters.AddWithValue("@height", height);
                cmd.Parameters.AddWithValue("@databaseid", Db.ParseInt(Settings.Default.CurrentMainDbId));
                cmd.Parameters.AddWithValue("@bloodtype", f3.bloodTypeComboBox.Text);
                Settings.Default.CurrentProfileID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            else if (modding == "Editing")
            {
                using (var conn = Db.OpenCurrent())
                {
                    const string sql = @"UPDATE profile SET first_name = @fname, last_name = @lname, birth_date = @dob, gender = @gender,
                                         height_centimeters = @height, blood_type = @bloodtype WHERE ID = @id";
                    using var cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@fname", encFirst);
                    cmd.Parameters.AddWithValue("@lname", encLast);
                    cmd.Parameters.AddWithValue("@dob", f3.birthDatePicker.Value.ToLongDateString());
                    cmd.Parameters.AddWithValue("@gender", f3.genderComboBox.Text);
                    cmd.Parameters.AddWithValue("@height", height);
                    cmd.Parameters.AddWithValue("@bloodtype", f3.bloodTypeComboBox.Text);
                    cmd.Parameters.AddWithValue("@id", f3._recordId);
                    cmd.ExecuteNonQuery();
                }
                // Keep the name in the main profile list in step.
                using var main = new SQLiteConnection($"Data Source={maindatabasename};Version=3;");
                main.Open();
                using var cmd2 = new SQLiteCommand("UPDATE user SET first_name_encrypted = @fn, last_name_encrypted = @ln WHERE database_name = @db", main);
                cmd2.Parameters.AddWithValue("@fn", encFirst);
                cmd2.Parameters.AddWithValue("@ln", encLast);
                cmd2.Parameters.AddWithValue("@db", Settings.Default.CurrentDatabase);
                cmd2.ExecuteNonQuery();
            }
            else return;

            Settings.Default.CurrentUser = last + ", " + first;
            Settings.Default.Save();
            pendingNewProfileDb = null;
            previousProfileDb = null;
            f3.Close();
            modding = "";
            SaveBtn.Visible = false;
            cancelBtn.Visible = false;
            AddBtn.Visible = true;
            MessageBox.Show("Changes Saved");
            LoadProfiles();
            MedicationsBtn.PerformClick();
        }





        static string EncryptString(string plainText, byte[] key, byte[] iv)
        {
            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plainText);
            }
            return Convert.ToBase64String(ms.ToArray());
        }


        static string DecryptString(string cipherText, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = key; aes.IV = iv;
            var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return Encoding.UTF8.GetString(decryptedBytes);
        }











        public class Practitioner
        {
            public int PractitionerID { get; set; }
            public string? Name { get; set; }
            public ICollection<Medication>? Medication { get; set; }
        }

        public class Medication
        {
            public int MedicationID { get; set; }
            public string? Name { get; set; }
            public int PractitionerID { get; set; }
            public ICollection<Practitioner>? Practitioner { get; set; }
        }










        private static void AddDataToMainDatabase(string? dbname, string? v1, string? v2)
        {
            byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
            byte[] iv = new byte[16];
            string sql = @"INSERT INTO USER (database_name, first_name_encrypted, last_name_encrypted) VALUES (@dbname, @fn, @ln);SELECT last_insert_rowid();";
            string? dbPath = Path.Combine(folderPath!, maindatabasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using var conn = new SQLiteConnection(cs);
            conn.Open();
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@dbname", dbname);
            cmd.Parameters.AddWithValue("@fn", EncryptString(v1!, key, iv));
            cmd.Parameters.AddWithValue("@ln", EncryptString(v2!, key, iv));
            var tempid = cmd.ExecuteScalar();
            Settings.Default.CurrentMainDbId = tempid.ToString();
            Settings.Default.Save();
        }






        private void AddDataToDatabase(string newdatabase)
        {
            modding = "Inserting";
            SaveBtn.Visible = true;
            cancelBtn.Visible = false;
            AddBtn.Visible = false;
            var f3 = new Form3(0, "Inserting", newdatabase!)
            {
                MdiParent = this
            };

            f3.Location = new Point(
                (f3.Parent!.ClientSize.Width - f3.Width) / 2 - 150,
                (f3.Parent!.ClientSize.Height - f3.Height) / 2 + 75
            );
            groupBox1.Visible = false;
            f3.firstNameBox.Focus();
            f3.Show();

        }



        private static bool CheckIfDataInMainDatabase()
        {
            string? sql = "SELECT database_name FROM user";

            string? cs = $"Data Source={maindatabasename};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            return dt.Rows.Count > 0;
        }

        private static bool CheckIfMainDatabaseExists()
        {
            return File.Exists("MainDatabase.db");
        }



        /// <summary>
        /// The current profile's database file name. (This used to return the first profile in the
        /// main database, so with more than one profile everything saved into the wrong person's file.)
        /// </summary>
        private static string? Getdatabasename() => Settings.Default.CurrentDatabase;







        private void ShowPharmList()
        {
            groupBox1.Visible = true;
            string? sql = "SELECT * FROM Pharmacy ORDER BY pharmacy_name ASC";
            string? dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            dataGridView1.BringToFront();
            groupBox1.Text = "Pharmacy List";
            dataGridView1.DataSource = dt;
            dataGridView1.Columns?["ID"]!.Visible = false;
            dataGridView1.Columns?["pharmacy_name"]!.HeaderText = "Pharmacy Name";
            dataGridView1.Columns?["pharmacy_name"]!.Width = 200;
            dataGridView1.Columns?["location"]!.HeaderText = "Location";
            dataGridView1.Columns?["location"]!.Width = 250;
            dataGridView1.Columns?["phone"]!.HeaderText = "Phone";
            dataGridView1.Columns?["fax"]!.HeaderText = "Fax";
            dataGridView1.Columns?["web_link"]!.HeaderText = "Web Site";
            dataGridView1.Columns?["web_link"]!.Width = 300;
            dataGridView1.Columns?["note"]!.HeaderText = "Note";
            dataGridView1.Columns?["note"]!.Width = 300;
        }



        private void MedicationsBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            groupBox1.Visible = true;
            dataGridView1.Visible = true;
            panel2.Visible = false;
            groupBox1.Text = "Medication List";
            currentform = "Medication";
            button3.Visible = false;
            //GetJustNames();
            ShowMedList();
        }


        private static bool Getmedicalstatus(string tablename)
        {
            string? sql = "SELECT * FROM " + tablename;
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn1 = new(cs);
            conn1.Open();
            using SQLiteCommand cmd = new(sql, conn1);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private void ShowMedList()
        {
            if (modding == "Editing" || modding == "Inserting") return;
            groupBox1.Visible = true;
            dataGridView1.Visible = true;
            databasename = Settings.Default.CurrentDatabase;
            AddBtn.Visible = true;
            //var medId = profileID;
            //Form4 f4 = new(0, databasename!, modding!);
            medsql = "SELECT * FROM medication";
            string? dataPath = Path.Combine(folderPath!, databasename!);
            string? cs1 = $"Data Source={dataPath};Version=3;";
            using SQLiteConnection connect = new(cs1);

            connect.Open();
            using SQLiteCommand cmd1 = new(medsql, connect);
            var da1 = new SQLiteDataAdapter(cmd1);
            DataTable dt1 = new(databasename);
            da1.Fill(dt1);
            dataGridView1.BringToFront();
            groupBox1.Text = "Medication List";

            dataGridView1.DataSource = dt1;
            dataGridView1.Columns?["MedicationID"]!.Visible = false;
            dataGridView1.Columns?["strength"]!.Visible = false;
            dataGridView1.Columns?["dosage_unit_name"]!.HeaderText = "Dosage";
            dataGridView1.Columns?["dosage_form_name"]!.Visible = false;
            dataGridView1.Columns?["number_of_intervals"]!.Visible = false;
            dataGridView1.Columns?["last_update"]!.Visible = false;
            dataGridView1.Columns?["medication_name"]!.HeaderText = "Medication Name";
            dataGridView1.Columns?["medication_name"]!.Width = 190;
            dataGridView1.Columns?["frequency_interval_name"]!.HeaderText = "Frequency";
            dataGridView1.Columns?["frequency_interval_name"]!.Width = 200;
            dataGridView1.Columns?["practitioner_name"]!.HeaderText = "Prescriber";
            dataGridView1.Columns?["practitioner_name"]!.Width = 150;
            dataGridView1.Columns?["pharmacy_name"]!.HeaderText = "Pharmacy";
            dataGridView1.Columns?["pharmacy_name"]!.Width = 150;
            dataGridView1.Columns?["quantity_on_hand"]!.HeaderText = "On Hand";
            dataGridView1.Columns?["dose_quantity"]!.Visible = false;
            dataGridView1.Columns?["refill_date"]!.HeaderText = "Refill On";
            dataGridView1.Columns?["refill_date"]!.Width = 100;
            dataGridView1.Columns?["start_date"]!.HeaderText = "Start Date";
            dataGridView1.Columns?["start_date"]!.Width = 185;
            dataGridView1.Columns?["end_date"]!.HeaderText = "End Date";
            dataGridView1.Columns?["end_date"]!.Width = 185;
            dataGridView1.Columns?["reason_note"]!.HeaderText = "Reason/Note";
            dataGridView1.Columns?["reason_note"]!.Width = 250;

            if (dataGridView1.Rows.Count > 0)
            {

                dataGridView1.Rows[0].Cells[1].Selected = true;
                fromDateBox.Text = Convert.ToString(dataGridView1!.SelectedRows[0]!.Cells[9]!.Value!);
            }
        }









        private static void CreateMainDatabase()
        {
            string? mainDbPath = Path.Combine(folderPath!, "MyMedicalDatabase.db");
            if (!File.Exists(mainDbPath))
            {
                string? cs = $"Data Source={mainDbPath};Version=3;";
                SQLiteConnection.CreateFile(mainDbPath);
                string? sql = "CREATE TABLE IF NOT EXISTS user (user_id INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                        "database_name TEXT, " +
                        "first_name_encrypted TEXT, " +
                        "last_name_encrypted TEXT, " +
                        "password_encrypted TEXT)";
                using var connection = new SQLiteConnection(cs);
                connection.Open();
                using var cmd = new SQLiteCommand(sql, connection);
                cmd.ExecuteNonQuery();
            }
        }









        private static void CreateDatabase(string databasename1)
        {
            string? dbPath = Path.Combine(folderPath!, databasename1!);
            string? cs = $"Data Source={dbPath};Version=3;";
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using var connection = new SQLiteConnection(cs);
            connection.Open();
            {
                string? SQL = "CREATE TABLE IF NOT EXISTS Allergy (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
               "allergy_name VarChar(250), " +
               "type VarChar(300), " +
               "severity VarChar(200), " +
               "start_date VARCHAR(100), " +
               "end_date VARCHAR(100), " +
               "practioner_id INTEGER, " +
               "note TEXT)";
                var cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Allergy_Docs (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "allergy_id INTEGER UNIQUE REFERENCES Allergy(ID) ON DELETE CASCADE, " +
                "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE SET NULL)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Condition (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                "condition_name VarChar(250), " +
                "type VarChar(300), " +
                "severity VarChar(200), " +
                "start_date VARCHAR(100), " +
                "end_date VARCHAR(100), " +
                "practioner_id INTEGER, " +
                "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Condition_Docs (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "condition_id INTEGER UNIQUE REFERENCES Condition(ID) ON DELETE CASCADE, " +
                "doc_id INTEGER UNIQUE REFERENCES Documents(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Document (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
             "file_data BLOB, " +
             "document_title VarChar(300), " +
             "file_name VarChar(400), " +
             "doc_date VARCHAR(100), " +
             "note TEXT, " +
             "include_in_report TINYINT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Contact (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                "contact_name VARCHAR(300), " +
                "relationship VARCHAR(200), " +
                "address VARCHAR(500), " +
                "phone VARCHAR(50), " +
                "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Doctor_Visit (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "type VARCHAR(200), " +
                    "location VARCHAR(300), " +
                    "visit_date VARCHAR(100), " +
                    "practioner_id INTEGER, " +
                    "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Doctor_Visit_Doc (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "doc_visit_id INTEGER UNIQUE REFERENCES Doctor_Visit(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();


                SQL = "CREATE TABLE IF NOT EXISTS Family_History (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                      "Medical_Event VARCHAR(300), " +
                        "relationship VARCHAR(200), " +
                        "age_years INTEGER, " +
                        "start_date VARCHAR(100), " +
                        "end_date VARCHAR(100), " +
                        "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Family_History_doc (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "family_history_id INTEGER UNIQUE REFERENCES Family_History(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Hospitalization (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "hospital_name VARCHAR(300), " +
                    "reason VARCHAR(400), " +
                    "location VARCHAR(300), " +
                    "start_date VARCHAR(100), " +
                    "end_date VARCHAR(100), " +
                    "practioner_id INTEGER)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Hospitalization_Doc (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "hospitalization_id INTEGER UNIQUE REFERENCES hospitalization(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = @"CREATE TABLE IF NOT EXISTS Medication (MedicationID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, 
                    medication_name TEXT, 
                    dosage_unit_name TEXT, 
                    dosage_form_name TEXT, 
                    frequency_interval_name TEXT, 
                    reason_note TEXT, 
                    dose_quantity REAL, 
                    strength REAL, 
                    number_of_intervals INTEGER, 
                    practitioner_name TEXT, 
                    start_date TEXT, 
                    end_date TEXT, 
                    pharmacy_name TEXT, 
                    last_update TEXT, 
                    quantity_on_hand INTEGER, 
                    refill_date TEXT)";


                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();


                SQL = "CREATE TABLE IF NOT EXISTS Medication_Docs (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "medication_id INTEGER UNIQUE REFERENCES Medication(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();


                SQL = "CREATE TABLE IF NOT EXISTS Insurance (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                  "insurance_name TEXT, " +
                  "insurance_id TEXT, " +
                  "plan_name TEXT, " +
                  "plan_number TEXT, " +
                  "group_number TEXT, " +
                  "customer_service_phone TEXT, " +
                  "web_link TEXT, " +
                  "note TEXT, " +
                  "start_date VARCHAR(100), " +
                  "end_date VARCHAR(100), " +
                  "type TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();


                SQL = "CREATE TABLE IF NOT EXISTS Note (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "title VARCHAR(300), " +
                "created_at VARCHAR(100), " +
                "note TEXT, " +
                "practitioner_id INTEGER)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Note_Doc (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "note_id INTEGER UNIQUE REFERENCES Note(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Pharmacy (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "pharmacy_name VARCHAR(300), " +
                    "location VARCHAR(500), " +
                    "phone VARCHAR(50), " +
                    "fax VARCHAR(50), " +
                    "web_link VARCHAR(300), " +
                    "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Practitioner (PractitionerID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "practitioner_name VARCHAR(300), " +
                    "specialty VARCHAR(200), " +
                    "address VARCHAR(500), " +
                    "phone VARCHAR(50), " +
                    "fax VARCHAR(50), " +
                    "email VARCHAR(200), " +
                    "web_link VARCHAR(300), " +
                    "location VARCHAR(500), " +
                    "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Vaccination (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "vaccine_name VARCHAR(250), " +
                    "location VARCHAR(300), " +
                    "start_date VARCHAR(100), " +
                    "end_date VARCHAR(100), " +
                    "practioner_id INTEGER, " +
                    "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS Vaccination_Docs (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "vaccination_id INTEGER UNIQUE REFERENCES Vaccination(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS preference (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "use_metric_units TINYINT, " +
                    "use_millimoles TINYINT, " +
                    "use_24_hr_time_format TINYINT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS profile (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "first_name TEXT, " +
                    "last_name TEXT, " +
                    "birth_date TEXT, " +
                    "gender TEXT, " +
                    "height_centimeters REAL, " +
                    "database_id INTEGER, " +
                    "blood_type TEXT)";

                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS reading (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "created_at TIME DEFAULT CURRENT_TIMESTAMP, " +
                    "time TIME DEFAULT CURRENT_TIME, " +
                    "systolic INTEGER, " +
                    "diastolic INTEGER, " +
                    "pulse INTEGER, " +
                    "weight REAL, " +
                    "oxygen_saturation_percent REAL, " +
                    "glucose_mg_dL REAL, " +
                    "note TEXT)";

                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS social_history_module (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "smoking_status VARCHAR(200), " +
                    "alcohol_use VARCHAR(200), " +
                    "drug_use VARCHAR(200), " +
                    "exercise_frequency VARCHAR(200), " +
                    "dietary_habits VARCHAR(300), " +
                    "occupation VARCHAR(200), " +
                    "living_arrangements VARCHAR(300), " +
                    "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();



                SQL = "CREATE TABLE IF NOT EXISTS surgery (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "surgery_name VARCHAR(300), " +
                    "type VARCHAR(200), " +
                    "location VARCHAR(300), " +
                    "surgery_date VARCHAR(100), " +
                    "practioner_id INTEGER, " +
                    "note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS surgery_doc (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "surgery_id INTEGER UNIQUE REFERENCES Surgery(ID) ON DELETE CASCADE, " +
                    "doc_id INTEGER UNIQUE REFERENCES Document(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS treatment (ID INTEGER PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                    "treatment_name TEXT, practitioner_id INTEGER REFERENCES practitioner(ID) ON DELETE SET NULL, " +
                    "treatement_date DATETIME, note TEXT)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();

                SQL = "CREATE TABLE IF NOT EXISTS treatment_document (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                   "treatment_id INTEGER UNIQUE REFERENCES document(ID) ON DELETE CASCADE, " +
                   "document_id INTEGER UNIQUE REFERENCES treatment(ID) ON DELETE CASCADE)";
                cmd = new SQLiteCommand(SQL, connection);
                cmd.ExecuteNonQuery();
            }
        }

        private void ProfileBtn_Click(object sender, EventArgs e)
        {
            ShowProfile();
        }

        private void ShowProfile()
        {
            panel2.Visible = false;
            contextMenuStrip2.Show(ProfileBtn, new Point(0, ProfileBtn.Height));
        }

        private void MedicalHistoryBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            ShowFamilyHistory();
        }


        private void AllergiesBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            button3.Visible = false;
            currentform = "Allergies";
            EditBtn.Visible = GetAllergyStatus();
            ShowAllergyLists();
        }


        private static bool GetAllergyStatus()
        {
            string? sql = "SELECT * FROM Allergy";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            if (dt.Rows.Count == 0)
            {
                conn.Close();
                return false;
            }
            else
            {
                conn.Close();
                return true;
            }
        }



        /// <summary>
        /// True (after telling the user) when an add/edit form is open. The section and Add/Delete buttons
        /// check this so they can't switch lists underneath an unsaved form — e.g. clicking Allergies while
        /// the first-run "create your profile" form is still open.
        /// </summary>
        private bool FormIsOpen()
        {
            var open = MdiChildren.FirstOrDefault(c => !c.IsDisposed && c.Visible);
            if (open == null) return false;
            MessageBox.Show(open is Form3 && modding == "Inserting"
                    ? "Please fill in and save your profile first (or click Cancel)."
                    : "Please save or cancel the form that's open first.",
                "My Medical Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);
            open.BringToFront();
            return true;
        }

        // ---------- Shared helpers for the sections edited with RecordEditorForm ----------

        /// <summary>The current profile's database file (the random-number file in the mmd folder).</summary>
        private static string CurrentDbPath() => Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);

        private static DataTable LoadTable(string sql)
        {
            using SQLiteConnection conn = new($"Data Source={CurrentDbPath()};Version=3;");
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            using SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            return dt;
        }

        /// <summary>Puts the main list back on screen with the right toolbar buttons.</summary>
        private void ShowList(string title, DataTable dt)
        {
            panel2.Visible = false;
            groupBox1.Text = title;
            groupBox1.Visible = true;
            dataGridView1.Visible = true;
            dataGridView1.DataSource = dt;
            dataGridView1.BringToFront();
            AddBtn.Visible = true;
            SaveBtn.Visible = false;
            cancelBtn.Visible = false;
            EditBtn.Visible = dt.Rows.Count > 0;
            button3.Visible = dt.Rows.Count > 0;   // Delete
        }

        private void OpenEditor(SectionDef section, int? recordId)
        {
            foreach (var open in MdiChildren.OfType<RecordEditorForm>().ToList()) open.Close();

            var editor = new RecordEditorForm(section, CurrentDbPath(), recordId) { MdiParent = this };
            int available = ClientSize.Height - groupBox1.Top - statusStrip1.Height - 10;
            if (editor.Height > available) editor.Height = available;   // form scrolls if needed
            editor.Location = new Point(Math.Max(10, (ClientSize.Width - editor.Width) / 2), groupBox1.Top + 5);

            modding = recordId.HasValue ? "Editing" : "Inserting";
            groupBox1.Visible = false;
            AddBtn.Visible = false;
            EditBtn.Visible = false;
            button3.Visible = false;
            SaveBtn.Visible = true;
            cancelBtn.Visible = true;
            editor.Show();
            editor.BringToFront();
        }

        private void CloseEditor(RecordEditorForm editor, bool saved)
        {
            var section = editor.Section;
            editor.Close();
            modding = "";
            if (saved) MessageBox.Show("Changes Saved");
            RefreshSection(section);
        }

        private void RefreshSection(SectionDef section)
        {
            if (section == Sections.Conditions) ShowConditions();
            else if (section == Sections.Readings) ShowReadings();
            else if (section == Sections.Notes) ShowNotes();
            else if (section == Sections.Insurance) ShowInsurance();
            else if (section == Sections.Documents) ShowDocuments();
            else if (section == Sections.FamilyHistory) ShowFamilyHistory();
            else if (section == Sections.Contacts) ShowContacts();
        }

        private int? SelectedRecordId(SectionDef section)
        {
            if (dataGridView1.SelectedRows.Count == 0) return null;
            var value = dataGridView1.SelectedRows[0].Cells[section.IdColumn].Value;
            return value is null or DBNull ? null : Convert.ToInt32(value);
        }

        private void DeleteSelected(SectionDef section)
        {
            var id = SelectedRecordId(section);
            if (id == null)
            {
                MessageBox.Show("Select a row to delete first.");
                return;
            }
            if (MessageBox.Show($"Delete this {section.SingularName.ToLower()} record? This cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using SQLiteConnection conn = new($"Data Source={CurrentDbPath()};Version=3;");
            conn.Open();
            using SQLiteCommand cmd = new($"DELETE FROM {section.Table} WHERE {section.IdColumn} = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            RefreshSection(section);
        }

        private static readonly string TempDocFolder = Path.Combine(Path.GetTempPath(), "MyMedicalDatabase");

        /// <summary>Writes a stored document to a temp file and opens it with the default program.</summary>
        private void OpenSelectedDocument()
        {
            var id = SelectedRecordId(Sections.Documents);
            if (id == null) return;

            using SQLiteConnection conn = new($"Data Source={CurrentDbPath()};Version=3;");
            conn.Open();
            using SQLiteCommand cmd = new("SELECT file_data, file_name FROM Document WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read() || r.IsDBNull(0))
            {
                MessageBox.Show("No file is attached to this document.");
                return;
            }

            byte[] data = (byte[])r["file_data"];
            string name = r.IsDBNull(1) ? "document" : Path.GetFileName(r.GetString(1));
            Directory.CreateDirectory(TempDocFolder);
            string path = Path.Combine(TempDocFolder, $"{id}_{name}");
            File.WriteAllBytes(path, data);
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the file:\n\n" + ex.Message);
            }
        }

        /// <summary>Removes documents that were extracted for viewing, so medical files don't linger in Temp.</summary>
        private static void CleanUpTempDocuments()
        {
            try { if (Directory.Exists(TempDocFolder)) Directory.Delete(TempDocFolder, true); }
            catch (IOException) { /* a file is still open in another program; try again next time */ }
            catch (UnauthorizedAccessException) { }
        }

        private void ContactsBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            ShowContacts();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            var section = Sections.ForKey(groupBox1.Text);
            if (section != null) { DeleteSelected(section); return; }
            if (!OlderLists.TryGetValue(groupBox1.Text, out var list)) return;

            if (dataGridView1.SelectedRows.Count == 0 || dataGridView1.SelectedRows[0].Cells[list.IdColumn].Value is null or DBNull)
            {
                MessageBox.Show("Select a row to delete first.");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[list.IdColumn].Value);
            string name = Convert.ToString(dataGridView1.SelectedRows[0].Cells[list.NameColumn].Value) ?? "";
            if (MessageBox.Show($"Delete the {list.Singular} \"{name}\"? This cannot be undone.", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (var conn = Db.OpenCurrent())
            using (var tx = conn.BeginTransaction())
            {
                if (list.Table == "Practitioner")
                {
                    // Records that pointed at this practitioner keep their data, just without a practitioner.
                    foreach (var (t, c) in new[] { ("Allergy", "practioner_id"), ("Condition", "practioner_id"), ("Note", "practitioner_id") })
                    {
                        using var clear = new SQLiteCommand($"UPDATE {t} SET {c} = NULL WHERE {c} = @id", conn, tx);
                        clear.Parameters.AddWithValue("@id", id);
                        clear.ExecuteNonQuery();
                    }
                }
                using var cmd = new SQLiteCommand($"DELETE FROM {list.Table} WHERE {list.IdColumn} = @id", conn, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                tx.Commit();
            }
            RefreshCurrentView();
        }

        /// <summary>The lists that use their own forms (Form4-7) rather than RecordEditorForm.</summary>
        private sealed record OlderList(string Table, string IdColumn, string NameColumn, string Singular);

        private static readonly Dictionary<string, OlderList> OlderLists = new()
        {
            ["Medication List"] = new("Medication", "MedicationID", "medication_name", "medication"),
            ["Allergies"] = new("Allergy", "ID", "allergy_name", "allergy"),
            ["Practitioner List"] = new("Practitioner", "PractitionerID", "practitioner_name", "practitioner"),
            ["Pharmacy List"] = new("Pharmacy", "ID", "pharmacy_name", "pharmacy"),
        };

        /// <summary>Show Delete whenever a deletable list has rows (runs after every grid refresh).</summary>
        private void DataGridView1_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            bool deletable = Sections.ForKey(groupBox1.Text) != null || OlderLists.ContainsKey(groupBox1.Text);
            button3.Visible = deletable && dataGridView1.Rows.Count > 0 && !MdiChildren.Any(c => !c.IsDisposed && c.Visible);

            // The Show... methods set column visibility/headers right after binding; size columns once they finish.
            if (IsHandleCreated) BeginInvoke(AutoSizeGridColumns);
        }

        private const int MinColumnWidth = 70, MaxColumnWidth = 350;

        /// <summary>Fit each visible column to its header and on-screen contents (capped), and let the last one fill.</summary>
        private void AutoSizeGridColumns()
        {
            var visible = dataGridView1.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
            if (visible.Count == 0) return;

            foreach (var col in visible)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                int fit = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.DisplayedCells, true);
                int header = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.ColumnHeader, true);
                col.Width = Math.Clamp(Math.Max(fit, header) + 12, MinColumnWidth, MaxColumnWidth);
            }

            // Spread any spare width into the last column instead of leaving a grey gap.
            int used = visible.Sum(c => c.Width);
            int available = dataGridView1.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            if (used < available) visible[^1].Width += available - used;
        }

        private void ShowContacts()
        {
            var dt = LoadTable("SELECT * FROM Contact ORDER BY contact_name ASC");
            ShowList("Contacts", dt);
            dataGridView1.Columns["ID"]!.Visible = false;
            dataGridView1.Columns["contact_name"]!.HeaderText = "Name";
            dataGridView1.Columns["contact_name"]!.Width = 200;
            dataGridView1.Columns["relationship"]!.HeaderText = "Relationship";
            dataGridView1.Columns["relationship"]!.Width = 150;
            dataGridView1.Columns["phone"]!.HeaderText = "Phone";
            dataGridView1.Columns["phone"]!.Width = 150;
            dataGridView1.Columns["address"]!.HeaderText = "Address";
            dataGridView1.Columns["address"]!.Width = 300;
            dataGridView1.Columns["note"]!.HeaderText = "Note";
            dataGridView1.Columns["note"]!.Width = 400;
        }

        private void ShowConditions()
        {
            var dt = LoadTable("SELECT c.*, p.practitioner_name AS practitioner FROM Condition c " +
                               "LEFT JOIN Practitioner p ON p.PractitionerID = c.practioner_id ORDER BY c.condition_name ASC");
            ShowList("Conditions", dt);
            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["practioner_id"]!.Visible = false;
            dataGridView1?.Columns["practitioner"]!.HeaderText = "Practitioner";
            dataGridView1?.Columns["practitioner"]!.Width = 150;
            dataGridView1?.Columns["condition_name"]!.Width = 250;
            dataGridView1?.Columns["condition_name"]!.HeaderText = "Condition";
            dataGridView1?.Columns["type"]!.Width = 300;
            dataGridView1?.Columns["type"]!.HeaderText = "Type";
            dataGridView1?.Columns["severity"]!.Width = 200;
            dataGridView1?.Columns["severity"]!.HeaderText = "Severity";
            dataGridView1?.Columns["start_date"]!.HeaderText = "Start Date";
            dataGridView1?.Columns["end_date"]!.HeaderText = "End Date";
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = 300;
        }


        private void ShowNotes()
        {
            var dt = LoadTable("SELECT n.*, p.practitioner_name AS practitioner FROM Note n " +
                               "LEFT JOIN Practitioner p ON p.PractitionerID = n.practitioner_id ORDER BY n.ID DESC");
            ShowList("Notes && Questions", dt);
            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["title"]!.HeaderText = "Title";
            dataGridView1?.Columns["title"]!.Width = 250;
            dataGridView1?.Columns["created_at"]!.HeaderText = "Date";
            dataGridView1?.Columns["created_at"]!.Width = 200;
            dataGridView1?.Columns["practitioner_id"]!.Visible = false;
            dataGridView1?.Columns["practitioner"]!.HeaderText = "Practitioner";
            dataGridView1?.Columns["practitioner"]!.Width = 150;
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = Math.Max(300, dataGridView1.Width - 655);
        }



        private void ShowAllergyLists()
        {
            string? sql = "SELECT * FROM allergy ORDER BY allergy_name ASC";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            groupBox1.Text = "Allergies";
            groupBox1.Visible = true;
            dataGridView1.BringToFront();
            dataGridView1?.DataSource = dt;
            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["allergy_name"]!.HeaderText = "Allergy";
            dataGridView1?.Columns["allergy_name"]!.Width = 200;
            dataGridView1?.Columns["type"]!.HeaderText = "Type";
            dataGridView1?.Columns["severity"]!.HeaderText = "Severity";
            dataGridView1?.Columns["start_date"]!.HeaderText = "Start Date";
            dataGridView1?.Columns["start_date"]!.Width = 200;
            dataGridView1?.Columns["end_date"]!.HeaderText = "End Date";
            dataGridView1?.Columns["end_date"]!.Width = 200;
            dataGridView1?.Columns["practioner_id"]!.Visible = false;
            // dataGridView1!.Columns["practitioner_id"]!.Width = 250;
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = 300;
        }


        private void ShowReadings()
        {
            var dt = LoadTable("SELECT * FROM reading ORDER BY ID DESC");
            ShowList("Readings", dt);

            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["created_at"]!.HeaderText = "Date";
            dataGridView1?.Columns["created_at"]!.Width = 200;
            dataGridView1?.Columns["created_at"]!.DefaultCellStyle.Format = "D";   // long date
            dataGridView1?.Columns["time"]!.HeaderText = "Time";
            dataGridView1?.Columns["time"]!.DefaultCellStyle.Format = "t";         // short time
            dataGridView1?.Columns["systolic"]!.HeaderText = "Systolic";
            dataGridView1?.Columns["diastolic"]!.HeaderText = "Diastolic";
            dataGridView1?.Columns["pulse"]!.HeaderText = "Pulse";
            dataGridView1?.Columns["weight"]!.HeaderText = "Weight";
            dataGridView1?.Columns["oxygen_saturation_percent"]!.HeaderText = "Oxygen";
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = 300;
            dataGridView1?.Columns["glucose_mg_dL"]!.HeaderText = "Glucose";
        }



        private void ShowFamilyHistory()
        {
            var dt = LoadTable("SELECT * FROM Family_History ORDER BY relationship, Medical_Event");
            ShowList("Family History", dt);
            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["Medical_Event"]!.HeaderText = "Medical Event";
            dataGridView1?.Columns["Medical_Event"]!.Width = 250;
            dataGridView1?.Columns["relationship"]!.HeaderText = "Relationship";
            dataGridView1?.Columns["age_years"]!.HeaderText = "Age at Onset";
            dataGridView1?.Columns["start_date"]!.HeaderText = "Start Date";
            dataGridView1?.Columns["start_date"]!.Width = 200;
            dataGridView1?.Columns["end_date"]!.HeaderText = "End Date";
            dataGridView1?.Columns["end_date"]!.Width = 200;
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = 300;
        }



        private void ShowInsurance()
        {
            var dt = LoadTable("SELECT * FROM Insurance ORDER BY insurance_name ASC");
            ShowList("Insurance", dt);
            dataGridView1?.Columns?["ID"]!.Visible = false;
            dataGridView1?.Columns?["insurance_name"]!.HeaderText = "Insurance Name";
            dataGridView1?.Columns?["insurance_name"]!.Width = 150;
            dataGridView1?.Columns?["type"]!.HeaderText = "Type";
            dataGridView1?.Columns?["insurance_id"]!.HeaderText = "Insurance ID";
            dataGridView1?.Columns?["insurance_id"]!.Width = 150;
            dataGridView1?.Columns?["plan_name"]!.HeaderText = "Plan Name";
            dataGridView1?.Columns?["plan_number"]!.HeaderText = "Plan Number";
            dataGridView1?.Columns?["plan_number"]!.Width = 150;
            dataGridView1?.Columns?["group_number"]!.HeaderText = "Group Number";
            dataGridView1?.Columns?["group_number"]!.Width = 150;
            dataGridView1?.Columns?["customer_service_phone"]!.HeaderText = "Phone";
            dataGridView1?.Columns?["web_link"]!.HeaderText = "Website";
            dataGridView1?.Columns?["web_link"]!.Width = 300;
            dataGridView1?.Columns?["start_date"]!.HeaderText = "Start Date";
            dataGridView1?.Columns?["end_date"]!.HeaderText = "End Date";
            dataGridView1?.Columns?["note"]!.HeaderText = "Note";
            dataGridView1?.Columns?["note"]!.Width = 300;
        }





        private void ShowDocuments()
        {
            // Don't pull the file bytes into the grid; they're loaded only when a document is opened.
            var dt = LoadTable("SELECT ID, document_title, doc_date, file_name, " +
                               "CASE include_in_report WHEN 1 THEN 'Yes' ELSE '' END AS in_report, note " +
                               "FROM Document ORDER BY document_title ASC");
            ShowList("Documents && Images", dt);
            dataGridView1?.Columns?["ID"]!.Visible = false;
            dataGridView1?.Columns?["file_name"]!.HeaderText = "File (double-click to open)";
            dataGridView1?.Columns?["file_name"]!.Width = 250;
            dataGridView1?.Columns?["in_report"]!.HeaderText = "In Report";
            dataGridView1?.Columns?["document_title"]!.HeaderText = "Document Name";
            dataGridView1?.Columns?["document_title"]!.Width = 170;
            dataGridView1?.Columns?["doc_date"]!.HeaderText = "Date";
            dataGridView1?.Columns?["note"]!.HeaderText = "Note";
            dataGridView1?.Columns?["note"]!.Width = 500;
        }




        private void ShowPractitioners(string databasename)
        {
            groupBox1.Visible = true;
            dataGridView1.Visible = true;
            currentform = "Practitioner";
            medsql = "SELECT * FROM practitioner";
            string? dataPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
            string? cs1 = $"Data Source={dataPath};Version=3;";
            using SQLiteConnection connect = new(cs1);
            connect.Open();
            using SQLiteCommand cmd1 = new(medsql, connect);
            var da1 = new SQLiteDataAdapter(cmd1);
            DataTable dt1 = new(databasename);
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;
            dataGridView1.BringToFront();
            groupBox1.Text = "Practitioner List";
            dataGridView1?.Columns?[0]!.Visible = false;
            dataGridView1?.Columns?["practitioner_name"]!.Width = 150;
            dataGridView1?.Columns?["practitioner_name"]!.HeaderText = "Practitioner Name";
            dataGridView1?.Columns?["specialty"]!.HeaderText = "Specialty";
            dataGridView1?.Columns?["address"]!.HeaderText = "Address";
            dataGridView1?.Columns?["email"]!.HeaderText = "Email";
            dataGridView1?.Columns?["phone"]!.HeaderText = "Phone";
            dataGridView1?.Columns?["fax"]!.HeaderText = "Fax";
            dataGridView1?.Columns?["web_link"]!.HeaderText = "Website";
            dataGridView1?.Columns?["location"]!.HeaderText = "Location";
            dataGridView1?.Columns?["note"]!.HeaderText = "Note";
            dataGridView1?.Columns?["note"]!.Width = 500;
        }







        private void GetPageBtn_Click(object sender, EventArgs e)
        {
            Form2 form2 = new();
            form2.Show();
        }

        private void ConditionsBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            ShowConditions();
        }


        private void PharmacyBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            button3.Visible = false;
            ShowPharmList();
        }

        private void ReadingsBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            ShowReadings();
        }

        private void NotesBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            ShowNotes();
        }



        private void InsurancesBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            ShowInsurance();
        }

        private void DocumentsBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            ShowDocuments();
        }



        private void PractitionersBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            panel2.Visible = false;
            button3.Visible = false;
            ShowPractitioners(databasename!);
        }









        private void GetJustProfileNames()
        {
            string? temp = profileBox.Text;
            if (temp != "")
            {
                string[] parts = temp.Split([", "], StringSplitOptions.None);
                lastname = parts[0];
                firstname = parts[1];
            }
        }






        private void AddNewProfileBtn_Click(object sender, EventArgs e)
        {
            if (MdiChildren.Length > 0)
            {
                MessageBox.Show("Please save or cancel the record you're working on first.");
                return;
            }

            // Every profile gets its own new database file. Switch to it now (so the profile is saved
            // into it), and remember the old one in case the user cancels.
            previousProfileDb = Settings.Default.CurrentDatabase;
            pendingNewProfileDb = NewDatabaseName();
            Settings.Default.CurrentDatabase = pendingNewProfileDb;
            databasename = pendingNewProfileDb;
            CreateDatabase(CurrentDbPath());

            modding = "Inserting";
            AddBtn.Visible = false;
            EditBtn.Visible = false;
            button3.Visible = false;
            SaveBtn.Visible = true;
            cancelBtn.Visible = true;
            groupBox1.Visible = false;

            Form3 f3 = new(0, "Inserting", pendingNewProfileDb) { MdiParent = this };
            f3.label11.Text = "Add New Profile";
            f3.Location = new Point(Math.Max(10, (ClientSize.Width - f3.Width) / 2), groupBox1.Top + 5);
            f3.Show();
            f3.BringToFront();
        }

        private void DeleteProfileBtn_Click(object? sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            if (profileBox.SelectedItem is not ProfileItem p)
            {
                MessageBox.Show("There is no profile selected to delete.");
                return;
            }
            string deletedFolder = Path.Combine(folderPath!, "Deleted");
            if (MessageBox.Show($"Delete the profile \"{p.Display}\" and all of its medical records?\n\n" +
                                $"Its database file will be moved to:\n{deletedFolder}\nso it can be recovered if this was a mistake.",
                    "Delete Profile", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            // Release the file (pooled connections / undisposed commands keep it open) and move it aside.
            dataGridView1.DataSource = null;
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            string source = Path.Combine(folderPath!, p.DbName);
            string target = Path.Combine(deletedFolder, $"{Path.GetFileName(p.DbName)}_{DateTime.Now:yyyyMMdd_HHmmss}");
            try
            {
                Directory.CreateDirectory(deletedFolder);
                if (File.Exists(source)) File.Move(source, target);
            }
            catch (IOException ex)
            {
                MessageBox.Show("The profile could not be deleted because its file is in use:\n\n" + ex.Message);
                RefreshCurrentView();
                return;
            }

            using (var main = new SQLiteConnection($"Data Source={maindatabasename};Version=3;"))
            {
                main.Open();
                using var cmd = new SQLiteCommand("DELETE FROM user WHERE database_name = @db", main);
                cmd.Parameters.AddWithValue("@db", p.DbName);
                cmd.ExecuteNonQuery();
            }

            if (CheckIfDataInMainDatabase())
            {
                LoadProfiles();                 // the deleted one is gone, so this selects another profile
                MedicationsBtn.PerformClick();
            }
            else
            {
                // That was the last profile: start fresh, like the first time the app runs.
                profileBox.Items.Clear();
                Settings.Default.CurrentDatabase = NewDatabaseName();
                Settings.Default.Save();
                CreateDatabase(CurrentDbPath());
                AddDataToDatabase(Settings.Default.CurrentDatabase!);
            }
        }

        /// <summary>Undo a cancelled "Add New Profile": go back to the previous profile and remove the empty file.</summary>
        private void AbandonNewProfile()
        {
            if (pendingNewProfileDb == null) return;
            string abandoned = Path.Combine(folderPath!, pendingNewProfileDb);
            pendingNewProfileDb = null;
            if (!string.IsNullOrEmpty(previousProfileDb)) UseProfileDatabase(previousProfileDb);
            previousProfileDb = null;
            // CreateDatabase leaves undisposed SQLiteCommands behind, which keep the file locked until
            // they're finalized; force that before deleting.
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try { File.Delete(abandoned); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }



        private ArrayList GetAllDatabases()
        {
            var items = new ArrayList();
            for (int x = 0; x < profileBox.Items.Count; x++)
            {
                items.Add(profileBox.Items[x]);
            }
            return items;
        }






        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (FormIsOpen()) return;
            var section = Sections.ForKey(groupBox1.Text);
            if (section != null)
            {
                OpenEditor(section, null);
                return;
            }

            this.IsMdiContainer = true;
            AddBtn.Visible = false;
            SaveBtn.Visible = true;
            cancelBtn.Visible = true;
            if (groupBox1.Text == "Medication List")
            {
                if (profileID == null)
                { profileID = Settings.Default.CurrentProfileID; }
                databaseid = Convert.ToInt32(profileID!);
                modding = "Inserting";
                var f4 = new Form4((int)databaseid!, databasename!, modding)
                {
                    MdiParent = this
                };
                f4.label11.Text = "Add Medication Record";

                var parent = this.MdiParent ?? this;

                f4.Location = new Point(
                    (parent.ClientSize.Width - f4.Width) / 2 - 300,
                    (parent.ClientSize.Height - f4.Height) / 2 + 80
                );
                groupBox1.Visible = false;
                f4.Show();
                return;
            }
            else
            {
                if (groupBox1.Text == "Allergies")
                {

                    modding = "inserting";
                    Form5 form5 = new(0, databasename!, modding!);
                    form5.label11.Text = "Add Allergy Record";
                    modding = "Inserting";
                    Point pt = new()
                    {
                        X = this.Location.X + (this.Width - form5.Width) / 2 - this.Left - 250,
                        Y = this.Location.Y + (this.Height - form5.Height) / 2 - 250
                    };
                    form5.Location = pt;
                    form5.MdiParent = this;
                    groupBox1.Visible = false;
                    form5.Show();
                    form5.TopMost = true;
                }

                else
                {
                    if (groupBox1.Text == "Practitioner List")
                    {
                        databasename = Getdatabasename();
                        Form6 form6 = new(0, modding!, databasename!);
                        form6.label11.Text = "Add Practitioner Record";
                        modding = "Inserting";
                        Point pt = new()
                        {
                            X = this.Location.X + (this.Width - form6.Width) / 2 - this.Left - 250,
                            Y = this.Location.Y + (this.Height - form6.Height) / 2 - 250
                        };
                        form6.Location = pt;
                        form6.MdiParent = this;
                        groupBox1.Visible = false;
                        form6.Show();
                        form6.TopMost = true;
                    }
                    else
                    {
                        if (groupBox1.Text == "Pharmacy List")
                        {
                            Form7 form7 = new(0, databasename!);
                            form7.label11.Text = "Add Pharmacy Record";
                            modding = "Inserting";
                            Point pt = new()
                            {
                                X = this.Location.X + (this.Width - form7.Width) / 2 - this.Left - 250,
                                Y = this.Location.Y + (this.Height - form7.Height) / 2 - 250
                            };
                            form7.Location = pt;
                            form7.MdiParent = this;
                            groupBox1.Visible = false;
                            form7.Show();
                            form7.TopMost = true;
                        }
                    }
                }
            }
        }



        private void Form1_Shown(object sender, EventArgs e)
        {
            AutoSizeGridColumns();   // the first list loads before the window exists
            return;
            // var pdnames = firstname + "_" + lastname + ".db";
            ShowMedList();
            dataGridView1.Select();

            try
            {
                //     string? tab = dataGridView1.CurrentRow!.Cells[3]!.Value?.ToString();
                //     string? quantity = dataGridView1.CurrentRow!.Cells[4]!.Value?.ToString();
                //     string? freq = dataGridView1.CurrentRow!.Cells[5]!.Value?.ToString();
            }
            catch { }
        }




        /// <summary>Builds the Frequency text shown in the medication list, e.g. "2 Tablets Every 4 Hours".</summary>
        private static string DescribeFrequency(Form4 f4)
        {
            string form = f4.doseFormBox.Text;
            if (Db.ParseDouble(f4.Dose_quant) > 1 && form.Length > 0 && !form.EndsWith('s')) form += "s";
            return f4.Freq_int_name switch
            {
                "Every" => $"{f4.Dose_quant} {form} Every {f4.freqDailyBox.Text} {f4.freqTimeBox.Text}".Trim(),
                "" => "",
                _ => $"{f4.Freq_int_name} {f4.Dose_quant} {form}".Trim(),   // Daily, Weekly, As Needed...
            };
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            var editor = MdiChildren.OfType<RecordEditorForm>().FirstOrDefault();
            if (editor != null)
            {
                if (editor.SaveRecord()) CloseEditor(editor, saved: true);
                return;   // if the save failed, leave the form open so the user can fix it
            }

            foreach (Form child in this.MdiChildren)
            {
                if (child is Form3 f3)
                {
                    SaveProfileFromForm(f3);
                    return;
                }
                else
                {
                    if (child is Form4 f4)
                    {

                        string dose = "";

                        databaseid = Settings.Default.CurrentProfileID;
                        if (databaseid == null) databaseid = 0;

                        //--------------------------------------------
                        string? value1 = f4.med_name;
                        if (value1 == null) goto done;
                        medname = value1;
                        //--------------------------------------------
                        string? value2 = f4.Dose_unit_name;
                        doseunitname = value2;
                        //--------------------------------------------
                        string? value3 = f4.Dose_form_name;
                        doseformname = value3;
                        //--------------------------------------------
                        string? value4 = f4.Num_of_intv;
                        freqintname = value4;
                        //--------------------------------------------
                        string? value5 = f4.Medreason_note_name;
                        dosereason = value5;
                        //--------------------------------------------
                        string? value6 = f4.Dose_quant;
                        dosequantity = Db.ParseDouble(value6);
                        //--------------------------------------------
                        string? value7 = f4.Strength;
                        strength = value7;
                        //--------------------------------------------
                        // number_of_intervals is the "every N" count (Form4 loads it back into freqDailyBox)
                        numofintvs = Db.ParseInt(f4.Dose_freq_name);
                        //--------------------------------------------
                        string? value9 = f4.Pract_id;
                        practid = value9;
                        //--------------------------------------------
                        string? value10 = f4.Start_date;
                        startdate = value10;
                        //--------------------------------------------
                        string? value11 = f4.End_date;
                        enddate = value11;
                        //--------------------------------------------
                        string? value12 = f4.Pharm_id;
                        pharmid = value12;
                        //--------------------------------------------
                        string? value13 = f4.Last_update;
                        lastupd = value13;
                        //--------------------------------------------
                        quantonhand = Db.ParseInt(f4.quantonhand);
                        //--------------------------------------------
                        string? value15 = f4.refillBox.Text;
                        refilldate = value15;
                        //--------------------------------------------

                        if (string.IsNullOrWhiteSpace(medname))
                        {
                            MessageBox.Show("Please enter the medication name.");
                            return;
                        }
                        if (Db.ParseInt(f4.Dose_freq_name) > 1 && !string.IsNullOrEmpty(doseformname) && !doseformname.EndsWith('s'))
                        {
                            doseformname += "s";
                        }
                    done:;
                        if (modding == "Inserting")
                        {
                            var sql = @"INSERT INTO Medication (
                                        medication_name, 
                                        dosage_unit_name, 
                                        dosage_form_name, 
                                        frequency_interval_name, 
                                        reason_note, 
                                        dose_quantity, 
                                        strength, 
                                        number_of_intervals,  
                                        practitioner_name, 
                                        start_date, 
                                        end_date, 
                                        pharmacy_name,
                                        last_update, 
                                        quantity_on_hand, 
                                        refill_date) VALUES (

                                        @medname, 
                                        @doseunitname, 
                                        @doseformname, 
                                        @freqintname,                                        
                                        @note,                                     
                                        @dosequant, 
                                        @strng, 
                                        @numintvs, 
                                        @practid, 
                                        @startd, 
                                        @endd, 
                                        @pharmid,                                                                                                                        
                                        @lupdate, 
                                        @quantonhand, 
                                        @refilldate)";

                            string? dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
                            string? cs = $"Data Source={dbPath};Version=3;";
                            using SQLiteConnection conn = new(cs);

                            conn.Open();
                            using SQLiteCommand cmd = new(sql, conn);

                            dose = DescribeFrequency(f4);
                            freqintname = dose;
                            string? dosage = strength + " " + doseunitname;
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@medname", medname);
                            cmd.Parameters.AddWithValue("@doseunitname", dosage);
                            cmd.Parameters.AddWithValue("@doseformname", doseformname);
                            cmd.Parameters.AddWithValue("@dosequant", dosequantity);
                            cmd.Parameters.AddWithValue("@freqintname", dose);
                            cmd.Parameters.AddWithValue("@note", dosereason);
                            cmd.Parameters.AddWithValue("@startd", startdate);
                            cmd.Parameters.AddWithValue("@endd", enddate);
                            cmd.Parameters.AddWithValue("@pharmid", pharmid);
                            cmd.Parameters.AddWithValue("@numintvs", numofintvs);
                            cmd.Parameters.AddWithValue("@strng", strength);
                            cmd.Parameters.AddWithValue("@practid", practid);
                            cmd.Parameters.AddWithValue("@lupdate", lastupd);
                            cmd.Parameters.AddWithValue("@quantonhand", quantonhand);
                            cmd.Parameters.AddWithValue("@refilldate", refilldate);
                            cmd.ExecuteNonQuery();
                            modding = "";

                            f4.Close();
                            AddBtn.Visible = true;
                            SaveBtn.Visible = false;
                            cancelBtn.Visible = false;
                            MessageBox.Show("Changes Saved");
                            MedicationsBtn.PerformClick();
                            return;
                        }

                        else
                        if (modding == "Editing")
                        {
                            //GetJustNames();
                            Getdatabasename();

                            dose = DescribeFrequency(f4);
                            freqintname = dose;
                            string? dosage = strength + " " + doseunitname;   // same "10 mg" format as when adding

                            var sql = @"UPDATE Medication SET medication_name = @medname, dosage_unit_name = @doseuname, dosage_form_name = @dosefname,
                                dose_quantity = @dosequant, reason_note = @note, frequency_interval_name = @freqintname, start_date = @startd, end_date = @endd, pharmacy_name = @pharm_id, number_of_intervals = @numintvs, strength = @strng, practitioner_name = @pract_id, last_update = @lupdate, quantity_on_hand = @quantonhand, refill_date = @refilldate WHERE MedicationID = @id";
                            string? dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
                            string? cs = $"Data Source={dbPath};Version=3;";
                            using SQLiteConnection conn = new(cs);
                            conn.Open();
                            using SQLiteCommand cmd = new(sql, conn);
                            cmd.Parameters.AddWithValue("@medname", medname);
                            cmd.Parameters.AddWithValue("@doseuname", dosage);
                            cmd.Parameters.AddWithValue("@dosefname", doseformname);
                            cmd.Parameters.AddWithValue("@note", dosereason);
                            cmd.Parameters.AddWithValue("@dosequant", dosequantity);
                            cmd.Parameters.AddWithValue("@strng", strength);
                            cmd.Parameters.AddWithValue("@freqintname", freqintname);
                            cmd.Parameters.AddWithValue("@startd", startdate);
                            cmd.Parameters.AddWithValue("@endd", enddate);
                            cmd.Parameters.AddWithValue("@pharm_id", pharmid);
                            cmd.Parameters.AddWithValue("@numintvs", numofintvs);

                            cmd.Parameters.AddWithValue("@pract_id", practid);
                            cmd.Parameters.AddWithValue("@lupdate", lastupd);
                            cmd.Parameters.AddWithValue("@quantonhand", quantonhand);
                            cmd.Parameters.AddWithValue("@refilldate", refilldate);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(formid));   // the medication being edited
                            cmd.ExecuteNonQuery();
                            f4.Close();
                            AddBtn.Visible = true;
                            SaveBtn.Visible = false;
                            modding = "";
                            MessageBox.Show("Changes Saved");
                            MedicationsBtn.PerformClick();
                            return;
                        }
                    }
                    else
                    {
                        if (groupBox1.Text == "Allergies")
                        {

                            if (child is Form5 f5)
                            {
                                if (modding == "Inserting")
                                {
                                    string value1 = f5.allergy_name;
                                    allergyname = value1;
                                    string? value2 = f5.type_name;
                                    allergytype = value2;
                                    string? value3 = f5.Severity_name;
                                    allergyseverity = value3;
                                    string? value4 = f5.start_date;
                                    allergystartdate = DateTime.Parse(value4).ToLongDateString();
                                    string? value5 = f5.end_date;
                                    allergyenddate = DateTime.Parse(value5).ToLongDateString();
                                    practitionerid = f5.PractitionerId;
                                    string? value7 = f5.note_name;
                                    allergynote = value7;

                                    var sql = "INSERT INTO Allergy (allergy_name, type, severity, start_date, end_date, practioner_id, note) VALUES (" +
                                       "@allergy_name, @type, @severity, @startd, @endd, @practid, @note)";
                                    string? dbPath = Path.Combine(folderPath!, databasename!);
                                    string? cs = $"Data Source={dbPath};Version=3;";
                                    using SQLiteConnection conn = new(cs);

                                    conn.Open();
                                    using SQLiteCommand cmd = new(sql, conn);
                                    cmd.Parameters.AddWithValue("@allergy_name", allergyname);
                                    cmd.Parameters.AddWithValue("@type", allergytype);
                                    cmd.Parameters.AddWithValue("@severity", allergyseverity);
                                    cmd.Parameters.AddWithValue("@startd", allergystartdate);
                                    cmd.Parameters.AddWithValue("@endd", allergyenddate);
                                    cmd.Parameters.AddWithValue("@practid", (object?)practitionerid ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@note", allergynote);
                                    cmd.ExecuteNonQuery();
                                    conn.Close();

                                    f5.Close();
                                    AddBtn.Visible = true;
                                    SaveBtn.Visible = false;
                                    modding = "";
                                    MessageBox.Show("Changes Saved");
                                    f5.Close();
                                    groupBox1.Visible = true;
                                    AllergiesBtn.PerformClick();
                                }
                                else
                                if (modding == "Editing")
                                {
                                    string? value1 = f5.allergy_name;
                                    allergyname = value1;
                                    string? value2 = f5.type_name;
                                    allergytype = value2;
                                    string? value3 = f5.Severity_name;
                                    allergyseverity = value3;
                                    string? value4 = f5.start_date;
                                    allergystartdate = DateTime.Parse(value4).ToLongDateString();
                                    string? value5 = f5.end_date;
                                    allergyenddate = DateTime.Parse(value5).ToLongDateString();
                                    string? value6 = f5.note_name;
                                    allergynote = value6;
                                    var sql = "UPDATE Allergy SET allergy_name = @allergy_name, type = @type, severity = @severity, start_date = @startd, end_date = @endd, practioner_id = @practid, note = @note WHERE ID = @id";
                                    string? dbPath = Path.Combine(folderPath!, databasename!);
                                    string? cs = $"Data Source={dbPath};Version=3;";
                                    using SQLiteConnection conn = new(cs);
                                    conn.Open();
                                    using SQLiteCommand cmd = new(sql, conn);
                                    cmd.Parameters.AddWithValue("@allergy_name", allergyname);
                                    cmd.Parameters.AddWithValue("@type", allergytype);
                                    cmd.Parameters.AddWithValue("@severity", allergyseverity);
                                    cmd.Parameters.AddWithValue("@startd", allergystartdate);
                                    cmd.Parameters.AddWithValue("@endd", allergyenddate);
                                    cmd.Parameters.AddWithValue("@note", allergynote);
                                    cmd.Parameters.AddWithValue("@practid", (object?)f5.PractitionerId ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@id", editingRecordId);   // the allergy being edited
                                    cmd.ExecuteNonQuery();
                                    f5.Close();
                                    AddBtn.Visible = true;
                                    SaveBtn.Visible = false;
                                    cancelBtn.Visible = false;
                                    modding = "";
                                    MessageBox.Show("Changes Saved");
                                    AllergiesBtn.PerformClick();
                                }
                            }
                        }
                        else
                        {
                            if (child is Form6 f6)
                            {
                                //GetJustNames();
                                databasename = Getdatabasename();
                                if (modding == "Inserting")
                                {
                                    string? value1 = f6.practitionerNameBox.Text;
                                    practitionername = value1;
                                    string? value2 = f6.typeComboBox.Text;
                                    practitionerspecialty = value2;
                                    string? value3 = f6.practAddrBox.Text;
                                    practitionerAddress = value3;
                                    string? value4 = f6.phoneNumberBox.Text;
                                    practitionerPhone = value4;
                                    string? value5 = f6.faxBox.Text;
                                    practitionerFax = value5;
                                    string? value6 = f6.emailBox.Text;
                                    practitionerEmail = value6;
                                    string? value7 = f6.webLinkBox.Text;
                                    practitionerWebsite = value7;
                                    string? value8 = f6.locationBox.Text;
                                    practitionerLocation = value8;
                                    string? value9 = f6.noteBox.Text;
                                    practitionernote = value9;
                                    var sql = "INSERT INTO Practitioner (practitioner_name, specialty, address, phone, fax, email, web_link, location, note) VALUES (" +
                                       "@practitioner_name, @specialty, @address, @phone, @fax, @email, @weblink, @location, @note)";

                                    string? dbPath = Path.Combine(folderPath!, databasename!);
                                    string? cs = $"Data Source={dbPath};Version=3;";
                                    using SQLiteConnection conn = new(cs);
                                    conn.Open();
                                    using SQLiteCommand cmd = new(sql, conn);
                                    cmd.Parameters.AddWithValue("@practitioner_name", practitionername);
                                    cmd.Parameters.AddWithValue("@specialty", practitionerspecialty);
                                    cmd.Parameters.AddWithValue("@address", practitionerAddress);
                                    cmd.Parameters.AddWithValue("@phone", practitionerPhone);
                                    cmd.Parameters.AddWithValue("@fax", practitionerFax);
                                    cmd.Parameters.AddWithValue("@email", practitionerEmail);
                                    cmd.Parameters.AddWithValue("@weblink", practitionerWebsite);
                                    cmd.Parameters.AddWithValue("@location", practitionerLocation);
                                    cmd.Parameters.AddWithValue("@note", practitionernote);
                                    cmd.ExecuteNonQuery();
                                    AddBtn.Visible = true;
                                    SaveBtn.Visible = false;
                                    modding = "";
                                    MessageBox.Show("Changes Saved");
                                    f6.Close();
                                    groupBox1.Visible = true;
                                    PractitionersBtn.PerformClick();
                                    modding = "";
                                }
                                else
                                {
                                    if (modding == "Editing")
                                    {
                                        string? value1 = f6.practitionerNameBox.Text;
                                        practitionername = value1;
                                        string? value2 = f6.typeComboBox.Text;
                                        practitionerspecialty = value2;
                                        string? value3 = f6.practAddrBox.Text;
                                        practitionerAddress = value3;
                                        string? value4 = f6.phoneNumberBox.Text;
                                        practitionerPhone = value4;
                                        string? value5 = f6.faxBox.Text;
                                        practitionerFax = value5;
                                        string? value6 = f6.emailBox.Text;
                                        practitionerEmail = value6;
                                        string? value7 = f6.webLinkBox.Text;
                                        practitionerWebsite = value7;
                                        string? value8 = f6.locationBox.Text;
                                        practitionerLocation = value8;
                                        string? value9 = f6.noteBox.Text;
                                        practitionernote = value9;
                                        var sql = "UPDATE Practitioner SET practitioner_name = @practitioner_name, specialty = @specialty, address = @address, phone = @phone, fax = @fax, email = @email, web_link = @weblink, location = @location, note = @note WHERE PractitionerID = @id";
                                        string? dbPath = Path.Combine(folderPath!, databasename!);
                                        string? cs = $"Data Source={dbPath};Version=3;";
                                        using SQLiteConnection conn = new(cs);
                                        conn.Open();
                                        using SQLiteCommand cmd = new(sql, conn);
                                        cmd.Parameters.AddWithValue("@practitioner_name", practitionername);
                                        cmd.Parameters.AddWithValue("@specialty", practitionerspecialty);
                                        cmd.Parameters.AddWithValue("@address", practitionerAddress);
                                        cmd.Parameters.AddWithValue("@phone", practitionerPhone);
                                        cmd.Parameters.AddWithValue("@fax", practitionerFax);
                                        cmd.Parameters.AddWithValue("@email", practitionerEmail);
                                        cmd.Parameters.AddWithValue("@weblink", practitionerWebsite);
                                        cmd.Parameters.AddWithValue("@location", practitionerLocation);
                                        cmd.Parameters.AddWithValue("@note", practitionernote);
                                        cmd.Parameters.AddWithValue("@id", editingRecordId);   // the practitioner being edited
                                        cmd.ExecuteNonQuery();
                                        conn.Close();
                                        f6.Close();
                                        AddBtn.Visible = true;
                                        SaveBtn.Visible = false;
                                        cancelBtn.Visible = false;
                                        modding = "";
                                        MessageBox.Show("Changes Saved");
                                        PractitionersBtn.PerformClick();
                                    }
                                }
                            }
                            if (child is Form7 f7)
                            {
                                //GetJustNames();
                                databasename = Getdatabasename();
                                if (modding == "Inserting")
                                {
                                    string? value1 = f7.pharmacyNameBox.Text;
                                    pharmacyname = value1;
                                    string? value2 = f7.locationBox.Text;
                                    pharmacylocation = value2;
                                    string? value3 = f7.phoneBox.Text;
                                    pharmacyphone = value3;
                                    string? value4 = f7.faxBox.Text;
                                    pharmacyfax = value4;
                                    string? value5 = f7.webBox.Text;
                                    pharmacyweb = value5;
                                    string? value6 = f7.noteBox.Text;
                                    pharmacynote = value6;
                                    var sql = "INSERT INTO pharmacy (pharmacy_name, location, phone, fax, web_link, note) VALUES (" +
                                       "@name, @location, @phone, @fax, @weblink, @note)";

                                    string? dbPath = Path.Combine(folderPath!, databasename!);
                                    string? cs = $"Data Source={dbPath};Version=3;";
                                    using SQLiteConnection conn = new(cs);
                                    conn.Open();
                                    using SQLiteCommand cmd = new(sql, conn);
                                    cmd.Parameters.AddWithValue("@name", pharmacyname);
                                    cmd.Parameters.AddWithValue("@location", pharmacylocation);
                                    cmd.Parameters.AddWithValue("@phone", pharmacyphone);
                                    cmd.Parameters.AddWithValue("@fax", pharmacyfax);
                                    cmd.Parameters.AddWithValue("@weblink", pharmacyweb);
                                    cmd.Parameters.AddWithValue("@note", pharmacynote);
                                    cmd.ExecuteNonQuery();
                                    AddBtn.Visible = true;
                                    SaveBtn.Visible = false;
                                    modding = "";
                                    cancelBtn.Visible = false;
                                    MessageBox.Show("Changes Saved");
                                    f7.Close();
                                    groupBox1.Visible = true;
                                    PharmacyBtn.PerformClick();
                                }
                                else
                                {
                                    if (modding == "Editing")
                                    {
                                        pharmacyname = f7.pharmacyNameBox.Text;
                                        pharmacyphone = f7.phoneBox.Text;
                                        pharmacyfax = f7.faxBox.Text;
                                        pharmacyweb = f7.webBox.Text;
                                        pharmacylocation = f7.locationBox.Text;
                                        pharmacynote = f7.noteBox.Text;
                                        var sql = "UPDATE Pharmacy SET pharmacy_name = @name, location = @location, phone = @phone, fax = @fax, web_link = @weblink, note = @note WHERE ID = @id";
                                        string? dbPath = Path.Combine(folderPath!, databasename!);
                                        string? cs = $"Data Source={dbPath};Version=3;";
                                        using SQLiteConnection conn = new(cs);
                                        conn.Open();
                                        using SQLiteCommand cmd = new(sql, conn);
                                        cmd.Parameters.AddWithValue("@name", pharmacyname);
                                        cmd.Parameters.AddWithValue("@location", pharmacylocation);
                                        cmd.Parameters.AddWithValue("@phone", pharmacyphone);
                                        cmd.Parameters.AddWithValue("@fax", pharmacyfax);
                                        cmd.Parameters.AddWithValue("@weblink", pharmacyweb);
                                        cmd.Parameters.AddWithValue("@note", pharmacynote);
                                        cmd.Parameters.AddWithValue("@id", editingRecordId);   // the pharmacy being edited
                                        cmd.ExecuteNonQuery();
                                        f7.Close();
                                        AddBtn.Visible = true;
                                        SaveBtn.Visible = false;
                                        cancelBtn.Visible = false;
                                        modding = "";
                                        MessageBox.Show("Changes Saved");
                                        PharmacyBtn.PerformClick();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }







        private void EditProfileBtn_Click(object sender, EventArgs e)
        {
            if (MdiChildren.Length > 0)
            {
                MessageBox.Show("Please save or cancel the record you're working on first.");
                return;
            }
            var profileId = GetProfileRowId();
            if (profileId == null)
            {
                MessageBox.Show("This profile has no details saved yet.");
                return;
            }

            modding = "Editing";
            AddBtn.Visible = false;
            EditBtn.Visible = false;
            button3.Visible = false;
            SaveBtn.Visible = true;
            cancelBtn.Visible = true;
            groupBox1.Visible = false;

            Form3 f3 = new(profileId, modding, Settings.Default.CurrentDatabase) { MdiParent = this };
            f3.label11.Text = "Edit Profile";
            f3.label11.ForeColor = Color.Blue;
            f3.Location = new Point(Math.Max(10, (ClientSize.Width - f3.Width) / 2), groupBox1.Top + 5);
            f3.Show();
            f3.BringToFront();
        }








        private void CancelBtn_Click(object sender, EventArgs e)
        {
            var editor = MdiChildren.OfType<RecordEditorForm>().FirstOrDefault();
            if (editor != null)
            {
                CloseEditor(editor, saved: false);
                return;
            }

            foreach (Form child in this.MdiChildren)
            {
                if (child is Form3 f3)
                {
                    f3.Close();
                    AbandonNewProfile();
                    AddBtn.Visible = true;
                    SaveBtn.Visible = false;
                    cancelBtn.Visible = false;
                    EditBtn.Visible = true;
                    modding = "";
                    groupBox1.Visible = true;
                    return;
                }
                if (child is Form4 f4)
                {
                    f4.Close();
                    AddBtn.Visible = true;
                    SaveBtn.Visible = false;
                    cancelBtn.Visible = false;
                    EditBtn.Visible = true;
                    modding = "";
                    groupBox1.Visible = true;
                    return;
                }
                if (child is Form5 f5)
                {
                    f5.Close();
                    AddBtn.Visible = true;
                    SaveBtn.Visible = false;
                    cancelBtn.Visible = false;
                    EditBtn.Visible = true;
                    modding = "";
                    groupBox1.Visible = true;
                    return;
                }
                if (child is Form6 f6)
                {
                    f6.Close();
                    AddBtn.Visible = true;
                    SaveBtn.Visible = false;
                    cancelBtn.Visible = false;
                    EditBtn.Visible = true;
                    modding = "";
                    groupBox1.Visible = true;
                    return;
                }
                if (child is Form7 f7)
                {
                    f7.Close();
                    AddBtn.Visible = true;
                    SaveBtn.Visible = false;
                    cancelBtn.Visible = false;
                    EditBtn.Visible = true;
                    modding = "";
                    groupBox1.Visible = true;
                    return;
                }

            }
            cancelBtn.Visible = false;
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            var section = Sections.ForKey(groupBox1.Text);
            if (section != null)
            {
                var id = SelectedRecordId(section);
                if (id == null) MessageBox.Show("Select a row to edit first.");
                else OpenEditor(section, id);
                return;
            }

            if (MdiChildren.Length > 0) return;   // already editing something

            // Every list below edits the row that's selected in the grid.
            object? selectedId = dataGridView1.SelectedRows.Count > 0 ? dataGridView1.SelectedRows[0].Cells[0].Value : null;
            if (selectedId is null or DBNull)
            {
                MessageBox.Show("Select a row to edit first.");
                return;
            }
            editingRecordId = Convert.ToInt32(selectedId);

            if (groupBox1.Text == "Practitioner List")
            {
                modding = "Editing";
                Form6 f6 = new(editingRecordId.Value, modding, databasename!) { MdiParent = this };
                f6.label11.Text = "Edit Practitioner Record";
                f6.Location = new Point(Math.Max(10, (ClientSize.Width - f6.Width) / 2), groupBox1.Top + 5);
                AddBtn.Visible = false;
                EditBtn.Visible = false;
                SaveBtn.Visible = true;
                cancelBtn.Visible = true;
                groupBox1.Visible = false;
                f6.Show();
                return;
            }

            if (groupBox1.Text == "Medication List")
            {
                formid = editingRecordId;
                modding = "Editing";
                Getdatabasename();
                Form4 f4 = new(Convert.ToInt32(formid)!, databasename!, modding)
                {
                    MdiParent = this
                };
                AddBtn.Visible = false;
                SaveBtn.Visible = true;
                cancelBtn.Visible = true;
                EditBtn.Visible = false;
                groupBox1.Visible = false;



                Point pt = new()
                {
                    X = this.Location.X + (this.Width - this.Width) / 2 - this.Left + 50,
                    Y = this.Location.Y + (this.Height - this.Height) / 2 - 100
                };
                f4.Location = pt;
                modding = "Editing";
                f4.Show();
                f4.TopMost = true;
                return;
            }
            else
            {
                if (groupBox1.Text == "Pharmacy List")
                {
                    modding = "Editing";
                    AddBtn.Visible = false;
                    SaveBtn.Visible = true;
                    cancelBtn.Visible = true;
                    EditBtn.Visible = false;
                    groupBox1.Visible = false;
                    Form7 f7 = new(editingRecordId, databasename)
                    {
                        MdiParent = this
                    };
                    f7.label11.Text = "Edit Pharmacy Record";
                    using (var connection = Db.OpenCurrent())
                    {
                        using var cmd1 = new SQLiteCommand("SELECT pharmacy_name, location, phone, fax, web_link, note FROM Pharmacy WHERE ID = @id", connection);
                        cmd1.Parameters.AddWithValue("@id", editingRecordId);
                        using var reader = cmd1.ExecuteReader();
                        if (reader.Read())
                        {
                            f7.pharmacyNameBox.Text = reader.Str(0);
                            f7.locationBox.Text = reader.Str(1);
                            f7.phoneBox.Text = reader.Str(2);
                            f7.faxBox.Text = reader.Str(3);
                            f7.webBox.Text = reader.Str(4);
                            f7.noteBox.Text = reader.Str(5);
                        }
                    }

                    Point pt = new()
                    {
                        X = this.Location.X + (this.Width - this.Width) / 2 - this.Left + 50,
                        Y = this.Location.Y + (this.Height - this.Height) / 2 - 100
                    };
                    f7.Location = pt;
                    f7.Show();
                    f7.TopMost = true;
                    return;
                }
                else
                {
                    if (groupBox1.Text == "Allergies")
                    {
                        //Form1 f1 = new();
                        modding = "Editing";
                        EditBtn.Visible = false;
                        //GetJustNames();
                        AddBtn.Visible = false;
                        SaveBtn.Visible = true;
                        cancelBtn.Visible = true;
                        Form5 f5 = new(editingRecordId.Value, databasename!, modding!);
                        f5.label11.Text = "Edit Allergy Record";
                        modding = "Editing";
                        Point pt = new()
                        {
                            X = this.Location.X + (this.Width - f5.Width) / 2 - this.Left - 250,
                            Y = this.Location.Y + (this.Height - f5.Height) / 2 - 250
                        };
                        f5.Location = pt;
                        f5.MdiParent = this;
                        groupBox1.Visible = false;

                        f5.Show();
                        f5.TopMost = true;
                        return;
                    }
                }
            }
            ShowMedList();
        }





        private void Form1_Load(object sender, EventArgs e)
        {

            if (File.Exists(databasename))
            {
                if (modding == "Inserting" || modding == "Editing") return;
                groupBox1.Visible = true;
                dataGridView1.Visible = true;
                AddBtn.Visible = true;
                SaveBtn.Visible = false;
                cancelBtn.Visible = false;
                MedicationsBtn.PerformClick();
                modding = "";
            }
        }






        private void button2_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
        }





        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // header click

            var section = Sections.ForKey(groupBox1.Text);
            if (section == Sections.Documents)
            {
                OpenSelectedDocument();
                return;
            }
            if (section != null)
            {
                OpenEditor(section, SelectedRecordId(section));
                return;
            }

            if (groupBox1.Text == "Medication List")
            {
                formid = dataGridView1.SelectedRows[0].Cells["MedicationID"].Value;
                cancelBtn.Visible = true;
                modding = "Editing";
                EditBtn_Click(this, null!);
            }
        }




        public static class InputBox
        {
            public static string? Show(string? prompt, string? title)
            {
                Form form = new();
                Label label = new();
                TextBox textBox = new();
                Button buttonOk = new();
                Button buttonCancel = new();
                form.Text = title;
                label.Text = prompt;
                textBox.Text = "".ToLower();
                buttonOk.Text = "OK";
                buttonCancel.Text = "Cancel";
                buttonOk.DialogResult = DialogResult.OK;
                buttonCancel.DialogResult = DialogResult.Cancel;
                label.SetBounds(9, 20, 372, 13);
                textBox.SetBounds(12, 36, 372, 20);
                buttonOk.SetBounds(228, 72, 75, 23);
                buttonCancel.SetBounds(309, 72, 75, 23);
                label.AutoSize = true;
                textBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                form.ClientSize = new Size(396, 107);
                form.Controls.AddRange([label, textBox, buttonOk, buttonCancel]);
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterScreen;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.AcceptButton = buttonOk;
                form.CancelButton = buttonCancel;
                return form.ShowDialog() == DialogResult.OK ? textBox.Text : null;
            }
        }
    }
}
