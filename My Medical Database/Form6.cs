using System.Data.SQLite;
namespace My_Medical_Database
{

    public partial class Form6 : Form
    {


        private static string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
        private static string dbPath = Path.Combine(folderPath, Form1.databasename!);
        private static string cs = $"Data Source={dbPath};Version=3;";


        public string practitionername => practitionerNameBox.Text;
        public string type_name => typeComboBox.Text;
        public string Address => practAddrBox.Text;
        public string phone => phoneNumberBox.Text;
        public string fax => faxBox.Text;
        public string email => emailBox.Text;
        public string web => webLinkBox.Text;
        public string locatation => locationBox.Text;
        public string note_name => noteBox.Text;
        private  int? _databaseid;
        private  string? _modding;
        private  string? _databasename;


        public Form6(int databaseid, string modding, string databasename)
        {
            InitializeComponent();
            _modding = modding;
            _databaseid = databaseid;
            _databasename = databasename;

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            Form1 f1 = new();
            string sql = "SELECT practitioner_name, specialty, address, phone, fax, email, web_link, location, note FROM allergy WHERE id = @id";
            if (_modding == "Editing")
            {
                using var conn = new SQLiteConnection(cs);
                conn.Open();


                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", _databaseid);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    practitionerNameBox.Text = reader.GetString(0);
                    typeComboBox.Text = reader.GetString(1);
                    practAddrBox.Text = reader.GetString(2);
                    phoneNumberBox.Text = reader.GetString(3);
                    faxBox.Text = reader.GetString(4);
                    emailBox.Text = reader.GetString(5);
                    webLinkBox.Text = reader.GetString(6);
                    locationBox.Text = reader.GetString(7);
                    noteBox.Text = reader.GetString(8);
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
            f1.cancelBtn.Visible = true;
            return;
        }
    }
}
