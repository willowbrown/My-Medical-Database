using System.Data.SQLite;
using System.Globalization;

namespace My_Medical_Database
{
    /// <summary>
    /// Database paths and connections for the Mac app. Same file names and layout as the Windows app's
    /// mmd folder, so a folder copied from Windows opens here (with the exported backup key).
    /// </summary>
    internal static class Db
    {
        /// <summary>
        /// macOS: ~/Library/Application Support/MyMedicalDatabase.
        /// Elsewhere (testing on Windows): %LOCALAPPDATA%\MyMedicalDatabase-Avalonia, never the Windows app's data.
        /// --data-folder "path" overrides both.
        /// </summary>
        public static string Folder { get; private set; } = DefaultFolder();

        private static string DefaultFolder() =>
            OperatingSystem.IsMacOS()
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", "MyMedicalDatabase")
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MyMedicalDatabase-Avalonia");

        public static void UseFolder(string path) => Folder = Path.GetFullPath(path);

        public static string MainDbPath => Path.Combine(Folder, "MyMedicalDatabase.db");

        /// <summary>The selected profile's database file name (a number), or null before one is chosen.</summary>
        public static string? CurrentDatabase { get; set; }

        public static string CurrentPath => Path.Combine(Folder, CurrentDatabase ?? "");

        /// <summary>Connection string including the encryption key. Every connection must use this.</summary>
        public static string Cs(string path) =>
            $"Data Source={path};Version=3;Password=\"{KeyStore.SqlCipherKeyLiteral}\";";

        /// <summary>Foreign keys stay off, as in the Windows app (see its Db.cs for why).</summary>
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

        public static SQLiteConnection Open(string path)
        {
            var conn = new SQLiteConnection(Cs(path));
            conn.Open();
            return conn;
        }

        public static SQLiteConnection OpenCurrent() => Open(CurrentPath);

        public static string Str(this SQLiteDataReader r, int i) =>
            r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i), CultureInfo.CurrentCulture) ?? "";

        /// <summary>Releases pooled connections so a database file can be moved or replaced.</summary>
        public static void ReleaseFiles()
        {
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}
