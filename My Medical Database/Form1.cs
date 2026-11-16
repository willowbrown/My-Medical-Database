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
        public static string? databasename;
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

            modding = "";
            Random rnd = new();
            int? rndnum = rnd.Next(1, 999999);
            if (!File.Exists(maindatabasename))
            {
                modding = "Inserting";
                CreateMainDatabase();
                Settings.Default.CurrentDatabase = rndnum.ToString();
                Settings.Default.Save();
                CreateDatabase(Path.Combine(folderPath!, rndnum.ToString()!));
            }
            if (!CheckIfDataInMainDatabase())
            {
                AddDataToDatabase(rndnum.ToString()!);
            }
            if (modding == "") ShowMedList();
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




        private void GetProfileNames()
        {
            profileBox.Items.Clear();
            string? firstname1, firstnameact;
            string? lastname1, lastnameact;
            string? sql = "SELECT * FROM profile";
            string? dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
            string? cs = $"Data Source={dbPath};Version=3;";
            byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
            byte[] iv = new byte[16];
            using (SQLiteConnection conn = new(cs))
            {
                conn.Open();
                using SQLiteCommand cmd = new(sql, conn);
                var dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        firstname1 = dr["first_name"].ToString();
                        firstnameact = DecryptString(firstname1!, key, iv);
                        lastname1 = dr["last_name"].ToString();
                        lastnameact = DecryptString(lastname1!, key, iv);
                        profileBox.Items.Add(lastnameact + ", " + firstnameact);
                    }
                }
            }
            profileBox.SelectedIndex = 0;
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



        private static string? Getdatabasename()
        {
            string? sql = "SELECT * FROM user";
            using var conn = new SQLiteConnection($"Data Source={Path.Combine(folderPath!, maindatabasename!)};Version=3;");
            conn.Open();
            using var cmd = new SQLiteCommand(sql, conn);
            using SQLiteDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                var dbNameObj = reader["database_name"];
                reader.Close();
                return dbNameObj != null ? dbNameObj.ToString() : string.Empty;
            }
            return null;
        }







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
            groupBox1.Visible = true;
            dataGridView1.Visible = true;
            panel2.Visible = false;
            groupBox1.Text = "Medication List";
            currentform = "Medication";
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
            panel2.Visible = false;
            ShowFamilyHistory();
        }


        private void AllergiesBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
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



        private void ShowConditions()
        {
            Getdatabasename();
            string? sql = "SELECT * FROM Condition ORDER BY condition_name ASC";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            groupBox1.Text = "Conditions";
            dataGridView1?.DataSource = dt;
            dataGridView1?.Columns["ID"]!.Visible = false;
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
            string? sql = "SELECT * FROM note";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new("note");
            da.Fill(dt);
            groupBox1.Text = "Notes && Questions";
            dataGridView1.DataSource =
            dataGridView1?.DataSource = dt;
            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["title"]!.HeaderText = "Document Name";
            dataGridView1?.Columns["title"]!.Width = 250;
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = dataGridView1.Width - 405;
            dataGridView1?.Columns["practitioner_id"]!.Visible = false;
            dataGridView1?.Columns["created_at"]!.HeaderText = "Date";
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
            da.Fill(dt);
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
            //dataGridView1?.Columns["practitioner_id"]!.Visible = false;
            // dataGridView1!.Columns["practitioner_id"]!.Width = 250;
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = 300;
        }


        private void ShowReadings()
        {
            Getdatabasename();
            groupBox1.Text = "Readings";
            string? sql = "SELECT * FROM reading";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new("reading");
            da.Fill(dt);
            dataGridView1?.DataSource = dt;

            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["created_at"]!.HeaderText = "Date";
            dataGridView1?.Columns["time"]!.HeaderText = "Time";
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
            groupBox1.Text = "Family History";
            string? sql = "SELECT * FROM Family_History";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new("Family_History");
            da.Fill(dt);
            dataGridView1?.DataSource = dt;
            dataGridView1?.Columns["ID"]!.Visible = false;
            dataGridView1?.Columns["Medical_Event"]!.HeaderText = "Medical Event";
            dataGridView1?.Columns["relationship"]!.HeaderText = "Relationship";
            dataGridView1?.Columns["start_date"]!.HeaderText = "Start Date";
            dataGridView1?.Columns["start_date"]!.Width = 200;
            dataGridView1?.Columns["end_date"]!.HeaderText = "End Date";
            dataGridView1?.Columns["end_date"]!.Width = 200;
            dataGridView1?.Columns["note"]!.HeaderText = "Note";
            dataGridView1?.Columns["note"]!.Width = 300;
        }



        private void ShowInsurance()
        {
            Getdatabasename();
            string? sql = "SELECT * FROM Insurance ORDER BY insurance_name ASC";
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            groupBox1.Text = "Insurance";
            dataGridView1?.DataSource = dt;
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
            string? dbPath = Path.Combine(folderPath!, databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            string? sql = "SELECT * FROM Document ORDER BY document_title ASC";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            SQLiteDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);
            groupBox1.Text = "Documents && Images";
            dataGridView1.DataSource = dt;
            dataGridView1?.Columns?["ID"]!.Visible = false;
            dataGridView1?.Columns?["file_name"]!.Visible = false;
            dataGridView1?.Columns?["file_data"]!.Visible = false;
            dataGridView1?.Columns?["include_in_report"]!.Visible = false;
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
            panel2.Visible = false;
            ShowConditions();
        }


        private void PharmacyBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            ShowPharmList();
        }

        private void ReadingsBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            ShowReadings();
        }

        private void NotesBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            ShowNotes();
        }



        private void InsurancesBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            ShowInsurance();
        }

        private void DocumentsBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            ShowDocuments();
        }



        private void PractitionersBtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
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
            AddBtn.Visible = false;
            SaveBtn.Visible = true;
            groupBox1.Visible = false;
            Random rnd = new();
            int? rndnum = rnd.Next(1, 999999);
            if (!File.Exists(maindatabasename))
            {
                Settings.Default.CurrentDatabase = rndnum.ToString();
                Settings.Default.Save();
                var dbPath = Path.Combine(folderPath!, rndnum.ToString()!);
                CreateDatabase(dbPath);
                // Settings.Default.CurrentDatabase = currentdatabase!;
                // Settings.Default.Save();
                // var cdb = Settings.Default.CurrentDatabase;
                Form3 f3 = new(0, "Inserting", dbPath)
                {
                    MdiParent = this
                };
                Point pt = new()
                {
                    X = this.Location.X + (this.Width - f3.Width) / 2 - this.Left - 250,
                    Y = this.Location.Y + (this.Height - f3.Height) / 2 + 50
                };
                f3.Location = pt;
                f3.TopMost = true;
                f3.BringToFront();
                modding = "Inserting";
                groupBox1.Visible = false;
                f3.Show();
            }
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




        private void SaveBtn_Click(object sender, EventArgs e)
        {

            foreach (Form child in this.MdiChildren)
            {
                if (child is Form3 f3)
                {
                    SaveBtn.Visible = false;
                    AddBtn.Visible = true;
                    cancelBtn.Visible = false;
                    if (modding == "Inserting")
                    {
                        lastname = f3.lastNameBox.Text;
                        firstname = f3.firstNameBox.Text;
                        isnewprofile = true;
                        var curuser = lastname + ", " + firstname;
                        Settings.Default.CurrentUser = curuser;
                        Settings.Default.Save();
                        SaveProfile(0, databasename!, firstname, lastname);
                        f3.Close();
                        AddDataToMainDatabase(Settings.Default.CurrentDatabase!, firstname!, lastname!);
                    }
                    if (modding == "Editing")
                    {
                        isnewprofile = false;
                        SaveProfile((int)profileid!, databasename!, firstname!, lastname!);
                        modding = "";
                        f3.Close();
                    }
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
                        dosequantity = Convert.ToDouble(value6);
                        //--------------------------------------------
                        string? value7 = f4.Strength;
                        strength = value7;
                        //--------------------------------------------
                        int? value8 = Convert.ToInt32(f4.Dose_quant);
                        numofintvs = value8;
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
                        string? value14 = f4.quantonhand;
                        if (value14 == "") value14 = "0";
                        quantonhand = Convert.ToInt32(value14);
                        //--------------------------------------------
                        string? value15 = f4.refillBox.Text;
                        refilldate = value15;
                        //--------------------------------------------

                        if (Convert.ToInt32(f4.Dose_freq_name) > 1)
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

                            string? freq1 = f4.Freq_int_name;
                            if (freq1 == "Daily")
                                dose = f4.frequencyBox.Text + f4.doseFormBox.Text + f4.freqDailyBox.Text;
                            if (freq1 == "Every")
                                dose = f4.Dose_quant + " " + f4.doseFormBox.Text + " Every " + f4.freqDailyBox.Text + " " + f4.freqTimeBox.Text;
                            freqintname = dose!;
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
                            cmd.Parameters.AddWithValue("@practid", practitionername);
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

                            string? freq1 = f4.Freq_int_name;
                            if (freq1 == "Daily")
                                dose = f4.frequencyBox.Text + f4.doseFormBox.Text + f4.freqDailyBox.Text;
                            if (freq1 == "Every")
                                dose = f4.Dose_quant + " " + f4.doseFormBox.Text + "  Every " + f4.freqDailyBox.Text + " " + f4.freqTimeBox.Text;
                            freqintname = dose;
                            string? dosage = strength + " " + doseunitname;

                            var sql = @"UPDATE Medication SET medication_name = @medname, dosage_unit_name = @doseuname, dosage_form_name = @dosefname, 
                                dose_quantity = @dosequant, reason_note = @note, frequency_interval_name = @freqintname, start_date = @startd, end_date = @endd, pharmacy_id = @pharm_id, number_of_intervals = @numintvs, strength = @strng, practitioner_id = @pract_id, last_update = @lupdate, quantity_on_hand = @quantonhand, refill_date = @refilldate WHERE MedicationID = @id";
                            string? dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
                            string? cs = $"Data Source={dbPath};Version=3;";
                            using SQLiteConnection conn = new(cs);
                            conn.Open();
                            using SQLiteCommand cmd = new(sql, conn);
                            cmd.Parameters.AddWithValue("@medname", medname);
                            cmd.Parameters.AddWithValue("@doseuname", doseunitname);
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
                            cmd.Parameters.AddWithValue("@id", databaseid);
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
                                    int? value6 = 1;//(int)dataGridView1!.SelectedRows[0]!.Cells[0]!.Value!;
                                    practitionerid = value6;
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
                                    cmd.Parameters.AddWithValue("@practid", practitionerid);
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
                                    var sql = "UPDATE Allergy SET allergy_name = @allergy_name, type = @type, severity = @severity, start_date = @startd, end_date = @endd, note = @note WHERE ID = @id";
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
                                    cmd.Parameters.AddWithValue("@id", databaseid);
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
                                        var sql = "UPDATE Practitioner SET practitioner_name = @practitioner_name, specialty = @specialty, phone = @phone, fax = @fax, web_link = @weblink, location = @location, note = @note WHERE PractitionerID = @id";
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
                                        cmd.Parameters.AddWithValue("@id", databaseid);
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
                                    MessageBox.Show("Changes Saved");
                                    f7.Close();
                                    groupBox1.Visible = true;
                                    PractitionersBtn.PerformClick();
                                }
                                else
                                {
                                    if (modding == "Editing")
                                    {
                                        string? value1 = f7.pharmacyNameBox.Text;
                                        pharmacyname = value1;
                                        string? value2 = f7.phoneBox.Text;
                                        pharmacyphone = value2;
                                        string? value3 = f7.faxBox.Text;
                                        practitionerFax = value3;
                                        string? value4 = f7.webBox.Text;
                                        pharmacyweb = value4;
                                        string? value5 = f7.locationBox.Text;
                                        practitionerLocation = value5;
                                        string? value6 = f7.noteBox.Text;
                                        practitionernote = value6;
                                        var sql = "UPDATE Practitioner SET pharmacy_name = @name, location = @location, phone = @phone, fax = @fax, web_link = @weblink, note = @note WHERE ID = @id";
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
                                        cmd.Parameters.AddWithValue("@id", databaseid);
                                        cmd.ExecuteNonQuery();
                                        f7.Close();
                                        AddBtn.Visible = true;
                                        SaveBtn.Visible = false;
                                        cancelBtn.Visible = false;
                                        modding = "";
                                        MessageBox.Show("Changes Saved");
                                        PractitionersBtn.PerformClick();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }







        private void SaveProfile(int databaseId, string databasename, string firstname, string lastname)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Form3 f3)
                {

                    if (modding == "Inserting")
                    {
                        byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
                        byte[] iv = new byte[16];

                        string? value3 = f3.birthDatePicker.Value.ToLongDateString();
                        dob = value3;
                        string? value4 = f3.genderComboBox.Text;
                        gender = value4;
                        int? value5 = Convert.ToInt32(f3.heightBox.Text);
                        height = value5;
                        int? value6 = databaseId;
                        databaseid = value6;
                        string? value7 = f3.bloodTypeComboBox.Text;
                        bloodtype = value7;
                        if (Convert.ToInt32(dosequantity) > 1)
                        {
                            freqintname += "s";
                        }

                        var dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);


                        var cs = $"Data Source={dbPath};Version=3;";
                        using var conn = new SQLiteConnection(cs);
                        conn.Open();
                        string sql = @"INSERT INTO Profile (first_name, last_name, birth_date, gender, height_centimeters, database_id, blood_type) VALUES (
                                     @fname, @lname, @dob, @gender, @height, @databaseid, @bloodtype); SELECT last_insert_rowid();";
                        using var command = new SQLiteCommand(sql, conn);
                        command.Parameters.AddWithValue("@fname", EncryptString(firstname!, key, iv));
                        command.Parameters.AddWithValue("@lname", EncryptString(lastname!, key, iv));
                        command.Parameters.AddWithValue("@dob", dob);
                        command.Parameters.AddWithValue("@gender", gender);
                        command.Parameters.AddWithValue("@height", height);
                        command.Parameters.AddWithValue("@databaseid", databaseid);
                        command.Parameters.AddWithValue("@bloodtype", bloodtype);
                        profileID = command.ExecuteScalar();
                        Settings.Default.CurrentProfileID = Convert.ToInt32(profileID);
                        Settings.Default.Save();
                        modding = "";
                        GetProfileNames();
                        return;
                    }
                    else
                    {
                        if (modding == "Editing")
                            // GetJustNames();
                            databaseid = (int)dataGridView1!.SelectedRows[0]!.Cells[0]!.Value!;
                        // if (temp != "")
                        {
                            groupBox1.Visible = false;
                            fname = firstname!;
                            lname = lastname!;
                            string? value31 = f3.birthDatePicker.Value.ToLongDateString();
                            dob = value31;
                            string? value41 = f3.genderComboBox.Text;
                            gender = value41;
                            int? value51 = Convert.ToInt32(f3.heightBox.Text);
                            height = value51;
                            int? value61 = databaseId;
                            databaseid = value61;
                            string? value71 = f3.bloodTypeComboBox.Text;
                            bloodtype = value71;

                            var dbPath = Path.Combine(folderPath!, profileid!.ToString()!);
                            var cs = $"Data Source={dbPath};Version=3;";
                            using var conn1 = new SQLiteConnection(cs);
                            conn1.Open();
                            string? sql = "UPDATE Profile SET first_name = @fname, last_name = @lname, birth_date = @dbdate, gender = @gender, height_centimeters = @cent, database_id = @dbid, blood_type = @bloodtype WHERE ID = @id";
                            using var command1 = new SQLiteCommand(sql, conn1);
                            command1.Parameters.Clear();
                            command1.Parameters.AddWithValue("@fname", firstname);
                            command1.Parameters.AddWithValue("@lname", lastname);
                            command1.Parameters.AddWithValue("@dbdate", dob);
                            command1.Parameters.AddWithValue("@gender", gender);
                            command1.Parameters.AddWithValue("@cent", height);
                            command1.Parameters.AddWithValue("@dbid", databaseid);
                            command1.Parameters.AddWithValue("@bloodtype", bloodtype);
                            command1.Parameters.AddWithValue("@id", (int)profileID!);
                            command1.ExecuteNonQuery();
                            modding = "";
                        }
                    }
                    modding = "";
                    f3.Close();
                    AddBtn.Visible = true;
                    SaveBtn.Visible = false;
                    modding = "";
                    isnewprofile = false;
                    MessageBox.Show("Changes Saved");

                    MedicationsBtn.PerformClick();
                    return;
                }
            }
        }









        private void EditProfileBtn_Click(object sender, EventArgs e)
        {
            modding = "Editing";
            //GetJustNames();
            databasename = Getdatabasename();
            AddBtn.Visible = false;
            SaveBtn.Visible = true;
            cancelBtn.Visible = true;
            var profileId = GetCurrentProfileId();
            Form3 f3 = new(profileId, modding, Settings.Default.CurrentDatabase)
            {
                MdiParent = this
            };

            groupBox1.Visible = false;

            Point pt = new()
            {
                X = this.Location.X + (this.Width - f3.Width) / 2 - this.Left - 250,
                Y = this.Location.Y + (this.Height - f3.Height) / 2 - 250
            };

            f3.Location = pt;
            f3.label11.Text = "Edit Profile";
            f3.label11.ForeColor = Color.Blue;
            f3.Show();
            f3.BringToFront();
            f3.TopMost = true;
        }

        private static int? GetCurrentProfileId()
        {
            var sql = "SELECT * FROM profile";
            string? dbPath = Path.Combine(folderPath!, Settings.Default.CurrentDatabase!);
            var cs = $"Data Source={dbPath};Version=3;";
            using var conn = new SQLiteConnection(cs);
            conn.Open();
            using var da = new SQLiteDataAdapter(sql, conn);
            DataTable dt = new("profile");
            da.Fill(dt);


            return 1;
        }

        private void ProfileBox_TextChanged(object sender, EventArgs e)
        {
            var temp = profileBox.Text;
            string[] words = temp.Split([", "], StringSplitOptions.None);
            firstname = words[1];
            lastname = words[0];
            databasename = firstname + "_" + lastname + ".db";
            if (currentform == "Medications")
            {
                MedicationsBtn.PerformClick();
                return;
            }
            else
            {
                if (currentform == "Allergies")
                {
                    AllergiesBtn.PerformClick();
                    return;
                }

                else
                {
                    if (currentform == null)
                    {
                        MedicationsBtn.PerformClick();
                        return;
                    }
                }

                modding = "";
            }
        }








        private void CancelBtn_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Form3 f3)
                {
                    f3.Close();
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
            if (groupBox1.Text == "Medication List")
            {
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
                    //GetJustNames();
                    AddBtn.Visible = false;
                    SaveBtn.Visible = true;
                    EditBtn.Visible = false;
                    groupBox1.Visible = false;
                    int? databaseid = (int)dataGridView1!.SelectedRows[0]!.Cells[0]!.Value!;
                    Form7 f7 = new(databaseid, databasename)
                    {
                        MdiParent = this
                    };
                    var sql = "SELECT pharmacy_name, location, phone, fax, web_link, note FROM pharmacy WHERE id = @id";
                    string? dbPath = Path.Combine(folderPath!, databasename!);
                    string? cs = $"Data Source={dbPath};Version=3;";
                    using var connection = new SQLiteConnection(cs);

                    connection.Open();
                    using var cmd1 = new SQLiteCommand(sql, connection);
                    var da = new SQLiteDataAdapter(cmd1);
                    cmd1.Parameters.AddWithValue("@id", databaseid);
                    var reader = cmd1.ExecuteReader();
                    {
                        if (reader.HasRows && reader != null)
                        {
                            if (reader.Read())
                            {
                                f7.pharmacyNameBox.Text = reader.GetString(0);
                                f7.locationBox.Text = reader.GetString(1);
                                f7.phoneBox.Text = reader.GetString(2);
                                f7.faxBox.Text = reader.GetString(3);
                                f7.webBox.Text = reader.GetString(4);
                                f7.noteBox.Text = reader.GetString(5);

                            }
                            reader.Close();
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
                        var databaseid = (int)dataGridView1!.SelectedRows[0]!.Cells[0]!.Value!;
                        Form5 f5 = new(databaseid, databasename!, modding!);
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