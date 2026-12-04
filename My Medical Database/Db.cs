using System.Data.SQLite;
using System.Globalization;
using My_Medical_Database.Properties;

namespace My_Medical_Database
{
    /// <summary>One place for database paths and null-safe reads, shared by all forms.</summary>
    internal static class Db
    {
        /// <summary>
        /// C:\Users\Public\Documents\mmd, unless the app was started with --data-folder "path"
        /// (for screenshots or testing with sample data, without touching the real data).
        /// </summary>
        public static string Folder { get; private set; } =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "mmd");

        /// <summary>Called once at startup, before anything opens a database.</summary>
        public static void UseFolder(string path) => Folder = Path.GetFullPath(path);

        /// <summary>Full path of the selected profile's database file.</summary>
        public static string CurrentPath => Path.Combine(Folder, Settings.Default.CurrentDatabase ?? "");

        /// <summary>
        /// Connection string for any of the app's database files, including the encryption key.
        /// Every connection must go through this, or SQLCipher sees the file as "not a database".
        /// </summary>
        public static string Cs(string path) =>
            $"Data Source={path};Version=3;Password=\"{KeyStore.SqlCipherKeyLiteral}\";";

        /// <summary>
        /// Foreign keys stay off, as they were with plain SQLite. The SQLCipher build turns them on by default,
        /// and several link tables in CreateDatabase reference columns that don't exist (e.g. Medication(ID)
        /// instead of MedicationID), which makes deleting a medication or practitioner fail with
        /// "foreign key mismatch". "Foreign Keys=False" in the connection string is ignored by System.Data.SQLite
        /// (it only ever turns them on), so switch them off as each connection opens. Every connection gets its
        /// string from Cs(), so this static constructor always runs before the first one opens.
        /// </summary>
        static Db()
        {
            SQLiteConnection.Changed += (sender, e) =>
            {
                if (e.EventType != SQLiteConnectionEventType.Opened || sender is not SQLiteConnection conn) return;
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "PRAGMA foreign_keys = OFF";
                cmd.ExecuteNonQuery();
            };
        }

        public static string CurrentConnectionString => Cs(CurrentPath);

        public static SQLiteConnection OpenCurrent()
        {
            var conn = new SQLiteConnection(CurrentConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Column as text; empty string for NULL. Never throws on type mismatches.</summary>
        public static string Str(this SQLiteDataReader r, int i) =>
            r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i), CultureInfo.CurrentCulture) ?? "";

        public static int? IntOrNull(this SQLiteDataReader r, int i) =>
            r.IsDBNull(i) ? null : Convert.ToInt32(r.GetValue(i), CultureInfo.InvariantCulture);

        public static bool TryDate(string text, out DateTime value) =>
            DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value);

        /// <summary>Lenient number parse: "" or junk becomes the fallback instead of throwing.</summary>
        public static double ParseDouble(string? text, double fallback = 0) =>
            double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out var d) ? d : fallback;

        public static int ParseInt(string? text, int fallback = 0) =>
            int.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var n) ? n
            : double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out var d) ? (int)Math.Round(d)
            : fallback;
    }
}
