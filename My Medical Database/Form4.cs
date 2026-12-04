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
        private static string? folderPath => Db.Folder + Path.DirectorySeparatorChar;

        private int? _recordId;
        private string? _databasename;
        private string? _modding;

     
        public string med_name => medNameBox.Text;
        public string Dose_unit_name => doseUnitNameBox.Text;
        public string Dose_form_name => doseFormBox.Text;
        public string Freq_int_name => frequencyBox.Text;
        public string Dose_freq_name => freqDailyBox.Text;
        public string Medreason_note_name => doseReasonBox.Text;
        public string Dose_quant => freqCountBox.Text;
        public string Strength => DosageBox.Text;
        public string Num_of_intv => freqTimeBox.Text;
        public string Pract_id => practitionerBox.Text;   // stored in medication.practitioner_name
        public string Start_date => startDateBox.Text;
        public string End_date => endDateBox.Text;
        public string Pharm_id => pharmacyBox.Text;       // stored in medication.pharmacy_name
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







        private readonly ToolTip noteToolTip = new();

        // The button beside Reason / Note opens a bigger window for notes too long for the box.
        private void NoteBtn_Click(object? sender, EventArgs e)
        {
            string? text = NoteDialog.Edit(this, "Reason / Note", doseReasonBox.Text);
            if (text != null)
            {
                doseReasonBox.Text = text;
                doseReasonBox.SelectionStart = 0;   // show the start of the note in the one-line box
            }
        }

        private void Form4_Load(object? sender, EventArgs e)
        {
            noteToolTip.SetToolTip(button1, "Open a larger window to read or type the note");

            using var conn = Db.OpenCurrent();

            // Prescriber and pharmacy drop-downs: real names, for both adding and editing.
            FillNames(conn, practitionerBox, "SELECT practitioner_name FROM Practitioner ORDER BY practitioner_name");
            FillNames(conn, pharmacyBox, "SELECT pharmacy_name FROM Pharmacy ORDER BY pharmacy_name");

            if (_modding != "Editing") return;

            const string sql = @"SELECT medication_name, dosage_unit_name, dosage_form_name, frequency_interval_name, reason_note,
                                        dose_quantity, strength, number_of_intervals, practitioner_name, start_date, end_date,
                                        pharmacy_name, last_update, quantity_on_hand, refill_date
                                 FROM Medication WHERE MedicationID = @id";
            using var comm = new SQLiteCommand(sql, conn);
            comm.Parameters.AddWithValue("@id", _recordId);
            using var reader = comm.ExecuteReader();
            if (!reader.Read()) return;

            medNameBox.Text = reader.Str(0);
            // dosage_unit_name is saved as "<strength> <unit>", e.g. "10 mg"
            string[] dosage = reader.Str(1).Split(' ', 2);
            doseUnitNameBox.Text = dosage.Length > 1 ? dosage[1] : dosage[0];
            doseFormBox.Text = reader.Str(2);
            doseReasonBox.Text = reader.Str(4);
            SetNumber(freqCountBox, reader.Str(5));
            DosageBox.Text = reader.Str(6);
            SetNumber(freqDailyBox, reader.Str(7));
            practitionerBox.Text = reader.Str(8);
            if (Db.TryDate(reader.Str(9), out var start)) startDateBox.Value = start;
            if (Db.TryDate(reader.Str(10), out var end)) endDateBox.Value = end;
            pharmacyBox.Text = reader.Str(11);
            if (Db.TryDate(reader.Str(12), out var updated)) lastUpdatedBox.Value = updated;
            quantityOnHandBox.Text = reader.Str(13);
            if (Db.TryDate(reader.Str(14), out var refill)) refillBox.Value = refill;

            // frequency_interval_name is e.g. "2 Tablets Every 4 Hours" or "Daily..."
            string fb = reader.Str(3);
            string[] parts = fb.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int every = Array.FindIndex(parts, p => p.Equals("Every", StringComparison.OrdinalIgnoreCase));
            if (every >= 0)
            {
                frequencyBox.Text = "Every";
                if (parts.Length > every + 1) SetNumber(freqDailyBox, parts[every + 1]);
                if (parts.Length > every + 2) freqTimeBox.Text = parts[every + 2];
            }
            else
            {
                string[] known = ["Daily", "Hourly", "Weekly", "Monthly", "As Needed"];
                frequencyBox.Text = known.FirstOrDefault(k => fb.StartsWith(k, StringComparison.OrdinalIgnoreCase)) ?? fb;
            }
        }

        private static void SetNumber(NumericUpDown box, string text)
        {
            if (!decimal.TryParse(text, out var n)) return;
            box.Value = Math.Clamp(n, box.Minimum, box.Maximum);
        }

        private static void FillNames(SQLiteConnection conn, ComboBox box, string sql)
        {
            box.Items.Clear();
            using var cmd = new SQLiteCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string name = r.Str(0);
                if (name.Length > 0 && !box.Items.Contains(name)) box.Items.Add(name);
            }
        }






        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Form1 restores its own buttons after Save/Cancel. (This used to create a hidden
            // second Form1, which re-ran the whole startup/database code for nothing.)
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
