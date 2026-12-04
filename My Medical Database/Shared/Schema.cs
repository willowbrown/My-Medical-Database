using System.Data.SQLite;

namespace My_Medical_Database
{
    /// <summary>
    /// Creates the tables in the main database (the profile list) and in each profile's database.
    /// Shared by the Windows and Mac apps, so both make identical files. CREATE TABLE IF NOT EXISTS,
    /// so running it on an older file just adds any missing tables.
    /// </summary>
    public static class Schema
    {
        public static void CreateMainDatabase(string mainDbPath)
        {
            if (!File.Exists(mainDbPath))
            {
                string? cs = Db.Cs(mainDbPath);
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

        public static void CreateProfileDatabase(string dbPath)
        {
            string? cs = Db.Cs(dbPath);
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
    }
}
