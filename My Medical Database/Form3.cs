using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Data.SQLite;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Security.Cryptography;
using My_Medical_Database.Properties;
using System.Runtime.CompilerServices;

namespace My_Medical_Database
{
    public partial class Form3 : Form
    {

        private enum InputMode { HeightBox, FeetInch }
        private InputMode currentMode;
        public int? _recordId;
        public int? _databaseid;
        public string? _databasename;
        public string? _firstName;
        public string? _lastName;
        public string? _modding;


        public string? DOB => birthDatePicker.Value.ToLongDateString();
        public string? Gender => genderComboBox.Text;
        public double? MyHeight => Convert.ToDouble(heightBox.Text);
        public  string? Bloodtype => bloodTypeComboBox.Text;
        private static readonly string? folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments) + @"\mmd\";



        public Form3(int? recordid, string? modding, string? currentdatabase)
        {
            InitializeComponent();
            _recordId = recordid;
            _databasename = currentdatabase;                        
            _modding = modding;
            //  firstNameBox.Text = _firstName;
            //  lastNameBox.Text = _lastName;
        }

        private void ClrBtn_Click(object sender, EventArgs e)
        {
            birthDatePicker.Text = DateTime.Now.ToString();
        }


        private void HeightBox_TextChanged(object sender, EventArgs e)
        {
            if (heightBox.Text == "") return;
            if (currentMode == InputMode.HeightBox)
            {
                if (!double.TryParse(heightBox.Text, out double cm)) return;   // ignore non-numbers while typing
                double inches = cm / 2.54;
                double feet = Math.Floor(inches / 12);
                double remainingInches = inches % 12;
                feetBox.Text = double.Parse(feet.ToString()).ToString("0");
                inchBox.Text = double.Parse(remainingInches.ToString()).ToString("0");
            }
        }

        private void FeetBox_TextChanged(object sender, EventArgs e)
        {
            if (feetBox.Text == "") return;
            if (currentMode == InputMode.FeetInch)
            {
                if (!int.TryParse(feetBox.Text, out int ft)) return;
                if (!int.TryParse(inchBox.Text, out int inch)) inch = 0;
                if (ft < 9 && inch < 12)
                {
                    if (ft < 9 && inch >= 0)
                    {
                        double centimeters = (ft * 12 + inch) * 2.54;
                        int cent = Convert.ToInt32((int)centimeters);
                        string cents = cent.ToString();
                        heightBox.Text = cents.ToString();
                    }
                }
            }
        }

        private void InchBox_TextChanged(object sender, EventArgs e)
        {
            if (inchBox.Text == "") return;
            if (currentMode == InputMode.FeetInch)
            {
                if (!int.TryParse(inchBox.Text, out int inch)) return;
                if (!int.TryParse(feetBox.Text, out int ft)) ft = 0;
                if (ft < 9 && inch < 12)
                {
                    if (ft < 9 && inch >= 0)
                    {
                        double centimeters = (ft * 12 + inch) * 2.54;
                        int cent = Convert.ToInt32((int)centimeters);
                        string cents = cent.ToString();
                        heightBox.Text = cents.ToString();
                    }
                }
            }
        }


        private void HeightBox_MouseDown(object sender, MouseEventArgs e)
        {
            currentMode = InputMode.HeightBox;
        }

        private void FeetBox_MouseDown(object sender, MouseEventArgs e)
        {
            currentMode = InputMode.FeetInch;
        }

        private void InchBox_MouseDown(object sender, MouseEventArgs e)
        {
            currentMode = InputMode.FeetInch;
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




        private void Form3_Load(object sender, EventArgs e)
        {                       
            if (_modding == "Editing")
            {
                byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
                byte[] iv = new byte[16];
                const string sql = "SELECT first_name, last_name, birth_date, gender, height_centimeters, database_id, blood_type FROM profile WHERE ID = @id";
                using var connection = Db.OpenCurrent();
                using var cmd1 = new SQLiteCommand(sql, connection);
                cmd1.Parameters.AddWithValue("@id", _recordId);
                using SQLiteDataReader reader = cmd1.ExecuteReader();
                if (reader.Read())
                {
                    firstNameBox.Text = SafeDecrypt(reader.Str(0), key, iv);
                    lastNameBox.Text = SafeDecrypt(reader.Str(1), key, iv);
                    if (Db.TryDate(reader.Str(2), out var dob)) birthDatePicker.Value = dob;
                    genderComboBox.Text = reader.Str(3);
                    heightBox.Text = reader.Str(4);
                    label13.Text = reader.Str(5);
                    bloodTypeComboBox.Text = reader.Str(6);
                }
            }
            // When adding a new profile the form starts blank.
            firstNameBox.Focus();
        }

        /// <summary>Names are stored encrypted; fall back to the raw text for older unencrypted rows.</summary>
        private static string SafeDecrypt(string text, byte[] key, byte[] iv)
        {
            if (text.Length == 0) return "";
            try { return DecryptString(text, key, iv); }
            catch (FormatException) { return text; }
            catch (CryptographicException) { return text; }
        }
    }
}