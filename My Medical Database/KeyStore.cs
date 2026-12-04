using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;

namespace My_Medical_Database
{
    /// <summary>
    /// Holds the key that encrypts every database file (SQLCipher, AES-256).
    ///
    /// The key is 32 random bytes made the first time the app runs. On disk it is stored only in a form
    /// Windows can unlock for the same Windows user (DPAPI, CurrentUser) — so other users of this PC, or
    /// anyone who copies the files, can't read it. For a new PC or a reset Windows account, the user
    /// can export a password-protected backup of the key and import it again.
    /// </summary>
    internal static class KeyStore
    {
        /// <summary>DPAPI-protected key file. Settable so tests can use a throwaway location.</summary>
        internal static string KeyFilePath => Path.Combine(Db.Folder, "database.key");

        private static readonly byte[] DpapiEntropy = Encoding.UTF8.GetBytes("My Medical Database / database key v1");
        private const int KeyLength = 32;

        public static byte[]? Key { get; private set; }

        /// <summary>The key in the form SQLCipher takes as a raw key (no slow passphrase derivation).</summary>
        public static string SqlCipherKeyLiteral =>
            Key == null ? throw new InvalidOperationException("The database key has not been unlocked.")
                        : $"x'{Convert.ToHexString(Key)}'";

        /// <summary>
        /// Loads the key, creating one on first run or importing a backup when this Windows account can't
        /// unlock it. Returns false if the user gives up (the app should then exit).
        /// <paramref name="createdNewKey"/> is true when a brand-new key was generated.
        /// </summary>
        public static bool Unlock(out bool createdNewKey)
        {
            createdNewKey = false;

            if (File.Exists(KeyFilePath))
            {
                try
                {
                    Key = ProtectedData.Unprotect(File.ReadAllBytes(KeyFilePath), DpapiEntropy, DataProtectionScope.CurrentUser);
                    if (Key.Length == KeyLength) return true;
                }
                catch (CryptographicException) { }

                return ImportAtStartup(
                    "Your medical database is encrypted, and this Windows account can't unlock its key.\n\n" +
                    "This happens on a new PC or after Windows was reset. To open your data, choose the backup key " +
                    "file you exported (Profile → Export Backup Key...).");
            }

            if (AnyEncryptedDatabase())
            {
                return ImportAtStartup(
                    "Your medical database is encrypted, but its key file is missing from\n" + Db.Folder + "\n\n" +
                    "To open your data, choose the backup key file you exported (Profile → Export Backup Key...).");
            }

            // First run with encryption: make a new key.
            Key = RandomNumberGenerator.GetBytes(KeyLength);
            SaveProtected();
            createdNewKey = true;
            return true;
        }

        /// <summary>For tests: use a known key without touching any key file.</summary>
        internal static void UseKeyForTesting(byte[] key) => Key = key;

        private static void SaveProtected()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(KeyFilePath)!);
            File.WriteAllBytes(KeyFilePath, ProtectedData.Protect(Key!, DpapiEntropy, DataProtectionScope.CurrentUser));
        }

        private static bool AnyEncryptedDatabase()
        {
            if (!Directory.Exists(Db.Folder)) return false;
            return Directory.GetFiles(Db.Folder).Any(f => IsAppDatabaseName(f) && DatabaseEncryption.IsEncrypted(f));
        }

        /// <summary>The main database and the numbered per-profile files belong to this app.</summary>
        internal static bool IsAppDatabaseName(string path)
        {
            string name = Path.GetFileName(path);
            return name.Equals("MyMedicalDatabase.db", StringComparison.OrdinalIgnoreCase) || name.All(char.IsDigit);
        }

        private static bool ImportAtStartup(string reason)
        {
            while (true)
            {
                var choice = MessageBox.Show(reason + "\n\nChoose the backup key file now?", "Unlock My Medical Database",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (choice != DialogResult.Yes) return false;

                using var open = new OpenFileDialog { Title = "Choose your backup key", Filter = "Backup key (*.mmdkey)|*.mmdkey|All files|*.*" };
                if (open.ShowDialog() != DialogResult.OK) continue;

                string? password = PasswordDialog.Ask("Enter the password you chose when you exported this backup key.", confirm: false);
                if (password == null) continue;

                try
                {
                    Key = ReadBackup(File.ReadAllBytes(open.FileName), password);
                    SaveProtected();   // so this Windows account can unlock it from now on
                    MessageBox.Show("Backup key imported. Your data is unlocked.", "My Medical Database");
                    return true;
                }
                catch (CryptographicException)
                {
                    MessageBox.Show("That password is wrong, or the file isn't a My Medical Database backup key.", "Unlock failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------- Backup key file: password-protected with PBKDF2 + AES-GCM ----------
        // Layout: "MMDK" | version(1) | iterations(int32 LE) | salt(16) | nonce(12) | tag(16) | ciphertext(32)

        private static readonly byte[] Magic = "MMDK"u8.ToArray();
        private const int Iterations = 600_000;

        public static byte[] CreateBackup(string password)
        {
            if (Key == null) throw new InvalidOperationException("The database key has not been unlocked.");
            byte[] salt = RandomNumberGenerator.GetBytes(16), nonce = RandomNumberGenerator.GetBytes(12);
            byte[] wrapKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            byte[] cipher = new byte[Key.Length], tag = new byte[16];
            using (var aes = new AesGcm(wrapKey, 16)) aes.Encrypt(nonce, Key, cipher, tag, Magic);

            using var ms = new MemoryStream();
            ms.Write(Magic); ms.WriteByte(1); ms.Write(BitConverter.GetBytes(Iterations));
            ms.Write(salt); ms.Write(nonce); ms.Write(tag); ms.Write(cipher);
            return ms.ToArray();
        }

        public static byte[] ReadBackup(byte[] file, string password)
        {
            if (file.Length != 4 + 1 + 4 + 16 + 12 + 16 + KeyLength || !file.AsSpan(0, 4).SequenceEqual(Magic) || file[4] != 1)
                throw new CryptographicException("Not a backup key file.");
            int iterations = BitConverter.ToInt32(file, 5);
            byte[] salt = file[9..25], nonce = file[25..37], tag = file[37..53], cipher = file[53..];
            byte[] wrapKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
            byte[] key = new byte[KeyLength];
            using (var aes = new AesGcm(wrapKey, 16)) aes.Decrypt(nonce, cipher, tag, key, Magic);   // throws on wrong password
            return key;
        }

        /// <summary>Profile → Export Backup Key...</summary>
        public static void ExportInteractive(IWin32Window owner)
        {
            string? password = PasswordDialog.Ask(
                "Choose a password for the backup key. You'll need it to open your data on another PC.\n" +
                "Keep the file and the password somewhere safe (not on this PC).", confirm: true);
            if (password == null) return;

            using var save = new SaveFileDialog
            {
                Title = "Save backup key",
                Filter = "Backup key (*.mmdkey)|*.mmdkey",
                FileName = $"My Medical Database backup key {DateTime.Now:yyyy-MM-dd}.mmdkey"
            };
            if (save.ShowDialog(owner) != DialogResult.OK) return;
            File.WriteAllBytes(save.FileName, CreateBackup(password));
            MessageBox.Show(owner, "Backup key saved to:\n" + save.FileName, "Backup key exported");
        }
    }

    /// <summary>Encrypting databases that were created before encryption was added.</summary>
    internal static class DatabaseEncryption
    {
        private static readonly byte[] PlainHeader = "SQLite format 3\0"u8.ToArray();

        /// <summary>True for a non-empty file that isn't a plain SQLite database.</summary>
        public static bool IsEncrypted(string path)
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length == 0) return false;
            byte[] header = new byte[16];
            using (var fs = File.OpenRead(path)) if (fs.Read(header, 0, 16) < 16) return false;
            return !header.SequenceEqual(PlainHeader);
        }

        public static bool IsPlainSqlite(string path)
        {
            var info = new FileInfo(path);
            return info.Exists && info.Length > 0 && !IsEncrypted(path);
        }

        /// <summary>
        /// Encrypts the main database and every profile database it lists (plus the current one),
        /// if they're still plain. Returns how many files were converted.
        /// </summary>
        public static int EncryptExistingDatabases(string mainDbPath, string? currentProfilePath)
        {
            int converted = 0;
            if (EncryptInPlace(mainDbPath)) converted++;

            var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (File.Exists(mainDbPath))
            {
                using var conn = new SQLiteConnection(Db.Cs(mainDbPath));
                conn.Open();
                using var check = new SQLiteCommand("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='user'", conn);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                {
                    using var cmd = new SQLiteCommand("SELECT database_name FROM user", conn);
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                        if (!r.IsDBNull(0)) targets.Add(Path.Combine(Db.Folder, r.GetString(0)));
                }
            }
            if (!string.IsNullOrEmpty(currentProfilePath)) targets.Add(currentProfilePath);

            foreach (var path in targets)
                if (EncryptInPlace(path)) converted++;
            return converted;
        }

        /// <summary>
        /// Converts one plain database to an encrypted copy, checks every table's row count matches, then
        /// replaces the original. Leaves the file alone if it's missing, empty or already encrypted.
        /// </summary>
        public static bool EncryptInPlace(string path)
        {
            if (!IsPlainSqlite(path)) return false;

            string temp = path + ".encrypting";
            if (File.Exists(temp)) File.Delete(temp);

            var plainCounts = new Dictionary<string, long>();
            using (var conn = new SQLiteConnection($"Data Source={path};Version=3;"))   // deliberately no key: reading the plain file
            {
                conn.Open();
                foreach (var table in TableNames(conn)) plainCounts[table] = Count(conn, table);
                Exec(conn, $"ATTACH DATABASE '{temp.Replace("'", "''")}' AS enc KEY \"{KeyStore.SqlCipherKeyLiteral}\"");
                Exec(conn, "SELECT sqlcipher_export('enc')");
                Exec(conn, "DETACH DATABASE enc");
            }

            using (var conn = new SQLiteConnection(Db.Cs(temp)))
            {
                conn.Open();
                foreach (var (table, count) in plainCounts)
                    if (Count(conn, table) != count)
                        throw new InvalidOperationException($"Encrypting {Path.GetFileName(path)} failed: table {table} doesn't match. The original file was not changed.");
            }

            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            File.Move(temp, path, overwrite: true);
            return true;
        }

        private static List<string> TableNames(SQLiteConnection conn)
        {
            var list = new List<string>();
            using var cmd = new SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(r.GetString(0));
            return list;
        }

        private static long Count(SQLiteConnection conn, string table)
        {
            using var cmd = new SQLiteCommand($"SELECT COUNT(*) FROM \"{table.Replace("\"", "\"\"")}\"", conn);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        private static void Exec(SQLiteConnection conn, string sql)
        {
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>Small password prompt (optionally with a confirm box).</summary>
    internal sealed class PasswordDialog : Form
    {
        private readonly TextBox _first = new() { UseSystemPasswordChar = true, Width = 360 };
        private readonly TextBox _second = new() { UseSystemPasswordChar = true, Width = 360 };

        private PasswordDialog(string prompt, bool confirm)
        {
            Text = "Backup key password";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MinimizeBox = MaximizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(12);

            var layout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false };
            layout.Controls.Add(new Label { Text = prompt, AutoSize = true, MaximumSize = new Size(380, 0) });
            layout.Controls.Add(new Label { Text = "Password", AutoSize = true, Margin = new Padding(0, 10, 0, 0) });
            layout.Controls.Add(_first);
            if (confirm)
            {
                layout.Controls.Add(new Label { Text = "Type it again", AutoSize = true });
                layout.Controls.Add(_second);
            }
            var ok = new Button { Text = "OK", DialogResult = DialogResult.None, Width = 80 };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 80 };
            var buttons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 10, 0, 0) };
            buttons.Controls.Add(ok);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons);
            Controls.Add(layout);
            AcceptButton = ok;
            CancelButton = cancel;

            ok.Click += (_, _) =>
            {
                if (confirm && _first.Text.Length < 8)
                    MessageBox.Show(this, "Please use at least 8 characters.");
                else if (confirm && _first.Text != _second.Text)
                    MessageBox.Show(this, "The two passwords don't match.");
                else if (_first.Text.Length == 0)
                    MessageBox.Show(this, "Please enter the password.");
                else
                    DialogResult = DialogResult.OK;
            };
        }

        public static string? Ask(string prompt, bool confirm)
        {
            using var dlg = new PasswordDialog(prompt, confirm);
            return dlg.ShowDialog() == DialogResult.OK ? dlg._first.Text : null;
        }
    }
}
