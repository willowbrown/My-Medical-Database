using System.Data.SQLite;

namespace My_Medical_Database
{
    public partial class Form5 : Form
    {
        public int _recordId;
        public string _databasename;
        public string _modding;

        // PractitionerIDs in the same order as practitionerComboBox.Items (index 0 = "(none)").
        private readonly List<int?> _practitionerIds = [];
        private int? _loadedPractitionerId;

        public string allergy_name => allergyNameBox.Text;
        public string type_name => typeComboBox.Text;
        public string Severity_name => severityComboBox.Text;
        public string start_date => dateStartedTimePicker.Value.ToShortDateString();
        public string end_date => dateEndedTimePicker.Value.ToShortDateString();
        public string practitioner => practitionerComboBox.Text;
        public string note_name => noteBox.Text;

        /// <summary>The selected practitioner's ID, or null for none.</summary>
        public int? PractitionerId =>
            practitionerComboBox.SelectedIndex >= 0 && practitionerComboBox.SelectedIndex < _practitionerIds.Count
                ? _practitionerIds[practitionerComboBox.SelectedIndex]
                : null;

        public Form5(int recordId, string databasename, string modding)
        {
            InitializeComponent();
            _recordId = recordId;
            _databasename = databasename;
            _modding = modding;   // Load is wired in the designer
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            if (_modding == "Editing")
            {
                using var conn = Db.OpenCurrent();
                const string sql = "SELECT allergy_name, type, severity, start_date, end_date, practioner_id, note FROM Allergy WHERE ID = @id";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", _recordId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    allergyNameBox.Text = reader.Str(0);
                    typeComboBox.Text = reader.Str(1);
                    severityComboBox.Text = reader.Str(2);
                    if (Db.TryDate(reader.Str(3), out var start)) dateStartedTimePicker.Value = start;
                    if (Db.TryDate(reader.Str(4), out var end)) dateEndedTimePicker.Value = end;
                    _loadedPractitionerId = reader.IntOrNull(5);
                    noteBox.Text = reader.Str(6);
                }
            }
            LoadPractitioners();
        }

        private void LoadPractitioners()
        {
            practitionerComboBox.Items.Clear();
            _practitionerIds.Clear();
            practitionerComboBox.Items.Add("(none)");
            _practitionerIds.Add(null);

            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand("SELECT PractitionerID, practitioner_name FROM Practitioner ORDER BY practitioner_name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                _practitionerIds.Add(reader.GetInt32(0));
                practitionerComboBox.Items.Add(reader.Str(1));
            }

            int idx = _practitionerIds.IndexOf(_loadedPractitionerId);
            practitionerComboBox.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }
}
