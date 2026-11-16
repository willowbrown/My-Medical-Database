using My_Medical_Database.Properties;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;


namespace My_Medical_Database
{
    public partial class Form4 : Form
    {
        private static readonly string? folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments) + @"\mmd\";

        private int? _recordId;
        private string? _databasename;
        private string? _modding;       
        private string? practitionername;
        private string? pharmacyname;

     
        public string med_name => medNameBox.Text;
        public string Dose_unit_name => doseUnitNameBox.Text;
        public string Dose_form_name => doseFormBox.Text;
        public string Freq_int_name => frequencyBox.Text;
        public string Dose_freq_name => freqDailyBox.Text;
        public string Medreason_note_name => doseReasonBox.Text;
        public string Dose_quant => freqCountBox.Text;
        public string Strength => DosageBox.Text;
        public string Num_of_intv => freqTimeBox.Text;
        public string Pract_id => practitionername!;
        public string Start_date => startDateBox.Text;
        public string End_date => endDateBox.Text;
        public string Pharm_id => pharmacyname!;
        public string Last_update => lastUpdatedBox.Text;
        public string quantonhand => quantityOnHandBox.Text;
        public string Refill_date => refillBox.Text;
 
        public Form4(int recordId, string databasename, string modding)
        {
            InitializeComponent();
            _recordId = recordId!;
            _databasename = folderPath + databasename;
            _modding = modding;          
        }







        private void Form4_Load(object? sender, EventArgs e)
        {
            if (_modding == "Editing")
            {
                string dbPath = _databasename!;
                string cs = $"Data Source={folderPath + Settings.Default.CurrentDatabase};Version=3;";               
                using var conn = new SQLiteConnection(cs);
                conn.Open();
                string comboQuery = "SELECT practitioner_name FROM practitioner";
                using var cmd = new SQLiteCommand(comboQuery, conn);
                using (SQLiteDataAdapter da = new(comboQuery, conn))
                {
                    DataTable dt = new("practitioner");
                    da.Fill(dt);
                    practitionerBox.Items.Clear();
                    for (int x = 0; x < dt.Rows.Count; x++)
                    {
                        practitionerBox.Items.Add(dt.Rows[x].ToString()!);
                    }
                }
                string query = "SELECT pharmacy_name FROM pharmacy ";
                using (SQLiteDataAdapter da = new(query, conn))
                {
                    DataTable dt = new("pharmacy");
                    da.Fill(dt);
                    pharmacyBox.Items.Clear();
                    for (int x = 0; x < dt.Rows.Count; x++)
                    {
                        pharmacyBox.Items.Add(dt.Rows[x].ToString()!);
                    }
                }
                conn.Close();
                string sql = @"SELECT medication_name, dosage_unit_name, dosage_form_name, frequency_interval_name, reason_note, dose_quantity, strength, number_of_intervals, practitioner_name, start_date, end_date, pharmacy_name, last_update, quantity_on_hand, refill_date FROM medication WHERE MedicationID = @id";
                using var con = new SQLiteConnection(cs);
                con.Open();
                using var comm = new SQLiteCommand(sql, con);
                comm.Parameters.AddWithValue("@id", _recordId);
                SQLiteDataReader reader = comm.ExecuteReader();
                while (reader.Read())
                {
                    medNameBox.Text = reader.GetString(0);
                    string? mg = reader.GetString(1);
                    doseUnitNameBox.Text = mg.Split(" ")[1];
                    doseFormBox.Text = reader.GetString(2);                   
                    doseReasonBox.Text = reader.GetString(4);
                    double? fq = reader.GetDouble(5);
                    freqCountBox.Text = fq.ToString() + " " + doseFormBox.Text;
                    DosageBox.Text = reader.GetDouble(6).ToString();
                    freqDailyBox.Text = reader.GetDouble(7).ToString();
                 // freqTimeBox.Text = reader.GetString(8);
                    startDateBox.Text = reader.GetString(9);
                    endDateBox.Text = reader.GetString(10);
                    lastUpdatedBox.Text = reader.GetString(12);
                    quantityOnHandBox.Text = reader.GetDouble(13).ToString();
                    refillBox.Text = reader.GetString(14);
                    string fb = reader.GetString(3);
                    if (fb.Contains(' ')) 
                    {
                        frequencyBox.Text = fb.Split(" ")[2];
                        freqDailyBox.Text = fb.Split(" ")[3];
                        freqTimeBox.Text = fb.Split(" ")[4];
                    }
                    else
                    {
                        frequencyBox.Text = fb.Split("Tablet0")[0];
                    }
                }
            }
            else
            {
                if(_modding == "Inserting")
                {

                }
            }
        }






        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1 form = new();

            form.groupBox1.Visible = true;
            form.AddBtn.Visible = true;
            form.SaveBtn.Visible = false;
            form.cancelBtn.Visible = false;
            form.modding = "";
        }

        private void frequencyBox_TextChanged(object sender, EventArgs e)
        {                      
            switch (frequencyBox.Text)
            {
                case "Daily":
                    label14.Text = "Per Day";
                    freqCountBox.Visible = false;
                    freqDailyBox.Visible = false;
                    break;
                case "Hourly":
                    label14.Text = "Per Hour";
                    freqCountBox.Visible = false;
                    freqDailyBox.Visible = false;
                    break;
                case "Weekly":
                    label14.Text = "Per Week";
                    freqCountBox.Visible = false;
                    freqDailyBox.Visible = false;
                    break;
                case "Monthly":
                    label14.Text = "Per Month";
                    freqCountBox.Visible = false;
                    freqDailyBox.Visible = false;
                    break;
                case "Every":
                    label14.Text = "Every";
                    freqCountBox.Visible = true;
                    freqTimeBox.Visible = true;
                    freqDailyBox.Visible = true;
                    break;
                case "As Needed":
                    label14.Text = "";
                    freqCountBox.Visible = false;
                    freqDailyBox.Visible = false;
                    freqTimeBox.Visible = false;
                    break;
            }
        }

        private void startDateBox_ValueChanged(object sender, EventArgs e)
        {
            textBox1.Text = startDateBox.Text;
        }
    }
}
