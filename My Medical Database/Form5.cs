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
    public partial class Form5 : Form
    {

        // Form1 form1 = new Form1();
        private static string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
        public static string dbPath = Path.Combine(folderPath, Form1.databasename!);
        private static string cs = $"Data Source={dbPath};Version=3;";
        public int _recordId;
        public string _databasename;
        public string _modding;
        private static int? practitionerid;


        public string allergy_name => allergyNameBox.Text;
        public string type_name => typeComboBox.Text;
        public string Severity_name => severityComboBox.Text;
        public string start_date => dateStartedTimePicker.Value.ToShortDateString();
        public string end_date => dateEndedTimePicker.Value.ToShortDateString();
        public string practitioner => practitionerComboBox.Text;
        public string note_name => noteBox.Text;


        public Form5(int recordId, string databasename, string modding)
        {
            InitializeComponent();
            _recordId = recordId;
            _databasename = databasename;
            _modding = modding;
            this.Load += Form5_Load!;
            Form1 f = new();
            f.AddBtn.Visible = false;
            f.SaveBtn.Visible = true;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            Form1 f1 = new();
            GetPractitionersName();
            if (_modding == "Editing")
            {
                using var conn = new SQLiteConnection(cs);
                conn.Open();

                string sql = "SELECT allergy_name, type, severity, start_date, end_date, practitioner_id, note FROM allergy WHERE id = @id";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", _recordId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    allergyNameBox.Text = reader.GetString(0);
                    typeComboBox.Text = reader.GetString(1);
                    severityComboBox.Text = reader.GetString(2);
                    dateStartedTimePicker.Value = DateTime.Parse(reader.GetString(3));
                    dateEndedTimePicker.Value = DateTime.Parse(reader.GetString(4));
                    practitionerid = reader.GetInt32(5);
                    noteBox.Text = reader.GetString(6);
                }
            }
            else
            {
                if (_modding == "Inserting")
                {
                }
            }
            f1.groupBox1.Visible = false;
            f1.AddBtn.Visible = false;
            f1.EditBtn.Visible = false;
            f1.SaveBtn.Visible = true;
            return;
        }
       
      


        private void GetPractitionersName()
        {
            
            string? dbPath = Path.Combine(folderPath!, _databasename!);
            string? cs = $"Data Source={dbPath};Version=3;";
            string? sql = "SELECT practitioner_name FROM Practitioner WHERE PractitionerID = @id";
            using SQLiteConnection conn = new(cs);
            conn.Open();
            using SQLiteCommand cmd = new(sql, conn);
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@id", 1);
            using SQLiteDataReader? reader = cmd.ExecuteReader();
            practitionerComboBox.Items.Clear();
            reader.Read();
            {
                // Assuming the practitioner's name is in the "practitioner_name" column

                //  var practitionerNameObj = reader["practitioner_name"];
                //   if (practitionerNameObj is string practitionerName && !string.IsNullOrWhiteSpace(practitionerName))
                // {

                practitionerComboBox?.Items?.Add(reader.GetString(0));
                practitionerComboBox?.SelectedIndex = 0;
                //  }
            }
        }
    }
}
