using System.Data.SQLite;

namespace My_Medical_Database
{
    public partial class Form6 : Form
    {
        public string practitionername => practitionerNameBox.Text;
        public string type_name => typeComboBox.Text;
        public string Address => practAddrBox.Text;
        public string phone => phoneNumberBox.Text;
        public string fax => faxBox.Text;
        public string email => emailBox.Text;
        public string web => webLinkBox.Text;
        public string locatation => locationBox.Text;
        public string note_name => noteBox.Text;
        private readonly int? _databaseid;   // the PractitionerID being edited
        private readonly string? _modding;
        private readonly string? _databasename;

        public Form6(int databaseid, string modding, string databasename)
        {
            InitializeComponent();
            _modding = modding;
            _databaseid = databaseid;
            _databasename = databasename;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            if (_modding != "Editing") return;

            const string sql = "SELECT practitioner_name, specialty, address, phone, fax, email, web_link, location, note " +
                               "FROM Practitioner WHERE PractitionerID = @id";
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", _databaseid);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                practitionerNameBox.Text = reader.Str(0);
                typeComboBox.Text = reader.Str(1);
                practAddrBox.Text = reader.Str(2);
                phoneNumberBox.Text = reader.Str(3);
                faxBox.Text = reader.Str(4);
                emailBox.Text = reader.Str(5);
                webLinkBox.Text = reader.Str(6);
                locationBox.Text = reader.Str(7);
                noteBox.Text = reader.Str(8);
            }
        }
    }
}
