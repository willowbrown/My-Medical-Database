using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace My_Medical_Database
{
    public partial class Form2 : Form
    {

        public static int selectedMedicationID;
        // (Unfinished form.) Reads the current profile's database, which is where medications live.
        private static string cs => Db.CurrentConnectionString;




        public Form2()
        {
            InitializeComponent();
        }

        private void OKBtn_Click(object sender, EventArgs e)
        {
            SavetoDatabase();
            this.Close();
        }

        private void SavetoDatabase()
        {
            //
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Medication WHERE MedicationID = @id";
            using var conn = new SQLiteConnection(cs);
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", selectedMedicationID);
            conn.Open();

            // enable foreign keys for this connection (important if you rely on FK behavior)
           
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string a = reader.IsDBNull(0) ? null : reader.GetString(0);
               
                // use the values (map to a model, populate form controls, etc.)

            }
        }
    }
}

