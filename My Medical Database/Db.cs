using System.Data.SQLite;
using System.Globalization;
using My_Medical_Database.Properties;

namespace My_Medical_Database
{
    /// <summary>One place for database paths and null-safe reads, shared by all forms.</summary>
    internal static class Db
    {
        /// <summary>C:\Users\Public\Documents\mmd</summary>
        public static readonly string Folder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "mmd");

        /// <summary>Full path of the selected profile's database file.</summary>
        public static string CurrentPath => Path.Combine(Folder, Settings.Default.CurrentDatabase ?? "");

        public static string CurrentConnectionString => $"Data Source={CurrentPath};Version=3;";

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
