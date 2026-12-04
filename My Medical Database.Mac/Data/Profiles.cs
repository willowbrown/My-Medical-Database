using System.Data.SQLite;
using System.Globalization;

namespace My_Medical_Database
{
    public sealed record ProfileItem(string DbName, string First, string Last)
    {
        public string Display => $"{Last}, {First}";
        public override string ToString() => Display;
    }

    public sealed class ProfileData
    {
        public string First { get; set; } = "";
        public string Last { get; set; } = "";
        public DateTime? BirthDate { get; set; }
        public string Gender { get; set; } = "";
        public double? HeightCm { get; set; }
        public string BloodType { get; set; } = "";
    }

    /// <summary>
    /// Profiles (one per person), the same way the Windows app keeps them: the main database's "user" table lists
    /// each profile's database file (a random number) with encrypted names, and each file has a "profile" row.
    /// </summary>
    internal static class Profiles
    {
        public static void EnsureMainDatabase()
        {
            Directory.CreateDirectory(Db.Folder);
            Schema.CreateMainDatabase(Db.MainDbPath);
            using var conn = Db.Open(Db.MainDbPath);
            Exec(conn, "CREATE TABLE IF NOT EXISTS app_state (key TEXT PRIMARY KEY, value TEXT)");
        }

        public static List<ProfileItem> List()
        {
            var items = new List<ProfileItem>();
            using var conn = Db.Open(Db.MainDbPath);
            using var cmd = new SQLiteCommand("SELECT database_name, first_name_encrypted, last_name_encrypted FROM user ORDER BY user_id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string db = r.Str(0);
                if (db.Length == 0 || !File.Exists(Path.Combine(Db.Folder, db))) continue;
                items.Add(new ProfileItem(db, NameCipher.Decrypt(r.Str(1)), NameCipher.Decrypt(r.Str(2))));
            }
            return items.OrderBy(i => i.Display, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        public static string? GetState(string key)
        {
            using var conn = Db.Open(Db.MainDbPath);
            using var cmd = new SQLiteCommand("SELECT value FROM app_state WHERE key = @k", conn);
            cmd.Parameters.AddWithValue("@k", key);
            return cmd.ExecuteScalar() as string;
        }

        public static void SetState(string key, string value)
        {
            using var conn = Db.Open(Db.MainDbPath);
            using var cmd = new SQLiteCommand("INSERT INTO app_state (key, value) VALUES (@k, @v) ON CONFLICT(key) DO UPDATE SET value = excluded.value", conn);
            cmd.Parameters.AddWithValue("@k", key);
            cmd.Parameters.AddWithValue("@v", value);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Makes this profile the current one (and adds any tables an older file is missing).</summary>
        public static void Use(string dbName)
        {
            Db.CurrentDatabase = dbName;
            Schema.CreateProfileDatabase(Db.CurrentPath);
            SetState("current_database", dbName);
        }

        public static string Add(ProfileData p)
        {
            string dbName = NewDatabaseName();
            Schema.CreateProfileDatabase(Path.Combine(Db.Folder, dbName));
            string encFirst = NameCipher.Encrypt(p.First), encLast = NameCipher.Encrypt(p.Last);

            long userId;
            using (var main = Db.Open(Db.MainDbPath))
            using (var cmd = new SQLiteCommand("INSERT INTO user (database_name, first_name_encrypted, last_name_encrypted) VALUES (@db, @fn, @ln); SELECT last_insert_rowid();", main))
            {
                cmd.Parameters.AddWithValue("@db", dbName);
                cmd.Parameters.AddWithValue("@fn", encFirst);
                cmd.Parameters.AddWithValue("@ln", encLast);
                userId = Convert.ToInt64(cmd.ExecuteScalar());
            }

            using (var conn = Db.Open(Path.Combine(Db.Folder, dbName)))
            using (var cmd = new SQLiteCommand(@"INSERT INTO profile (first_name, last_name, birth_date, gender, height_centimeters, database_id, blood_type)
                                                VALUES (@fn, @ln, @dob, @gender, @height, @dbid, @blood)", conn))
            {
                AddProfileParams(cmd, p, encFirst, encLast);
                cmd.Parameters.AddWithValue("@dbid", userId);
                cmd.ExecuteNonQuery();
            }
            return dbName;
        }

        public static ProfileData Load(string dbName)
        {
            var p = new ProfileData();
            using var conn = Db.Open(Path.Combine(Db.Folder, dbName));
            using var cmd = new SQLiteCommand("SELECT first_name, last_name, birth_date, gender, height_centimeters, blood_type FROM profile ORDER BY ID LIMIT 1", conn);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return p;
            p.First = NameCipher.Decrypt(r.Str(0));
            p.Last = NameCipher.Decrypt(r.Str(1));
            if (DateTime.TryParse(r.Str(2), CultureInfo.CurrentCulture, DateTimeStyles.None, out var dob)) p.BirthDate = dob;
            p.Gender = r.Str(3);
            if (double.TryParse(r.Str(4), NumberStyles.Float, CultureInfo.CurrentCulture, out var h)) p.HeightCm = h;
            p.BloodType = r.Str(5);
            return p;
        }

        public static void Update(string dbName, ProfileData p)
        {
            string encFirst = NameCipher.Encrypt(p.First), encLast = NameCipher.Encrypt(p.Last);
            using (var conn = Db.Open(Path.Combine(Db.Folder, dbName)))
            {
                bool hasRow;
                using (var check = new SQLiteCommand("SELECT COUNT(*) FROM profile", conn)) hasRow = Convert.ToInt32(check.ExecuteScalar()) > 0;
                string sql = hasRow
                    ? @"UPDATE profile SET first_name = @fn, last_name = @ln, birth_date = @dob, gender = @gender,
                        height_centimeters = @height, blood_type = @blood WHERE ID = (SELECT ID FROM profile ORDER BY ID LIMIT 1)"
                    : @"INSERT INTO profile (first_name, last_name, birth_date, gender, height_centimeters, blood_type)
                        VALUES (@fn, @ln, @dob, @gender, @height, @blood)";
                using var cmd = new SQLiteCommand(sql, conn);
                AddProfileParams(cmd, p, encFirst, encLast);
                cmd.ExecuteNonQuery();
            }
            using var main = Db.Open(Db.MainDbPath);
            using var cmd2 = new SQLiteCommand("UPDATE user SET first_name_encrypted = @fn, last_name_encrypted = @ln WHERE database_name = @db", main);
            cmd2.Parameters.AddWithValue("@fn", encFirst);
            cmd2.Parameters.AddWithValue("@ln", encLast);
            cmd2.Parameters.AddWithValue("@db", dbName);
            cmd2.ExecuteNonQuery();
        }

        /// <summary>Moves the profile's file into the Deleted folder (so it can be recovered) and removes it from the list.</summary>
        public static string Delete(string dbName)
        {
            string deletedFolder = Path.Combine(Db.Folder, "Deleted");
            Db.ReleaseFiles();
            Directory.CreateDirectory(deletedFolder);
            string source = Path.Combine(Db.Folder, dbName);
            if (File.Exists(source)) File.Move(source, Path.Combine(deletedFolder, $"{dbName}_{DateTime.Now:yyyyMMdd_HHmmss}"));

            using var main = Db.Open(Db.MainDbPath);
            using var cmd = new SQLiteCommand("DELETE FROM user WHERE database_name = @db", main);
            cmd.Parameters.AddWithValue("@db", dbName);
            cmd.ExecuteNonQuery();
            return deletedFolder;
        }

        private static void AddProfileParams(SQLiteCommand cmd, ProfileData p, string encFirst, string encLast)
        {
            cmd.Parameters.AddWithValue("@fn", encFirst);
            cmd.Parameters.AddWithValue("@ln", encLast);
            cmd.Parameters.AddWithValue("@dob", p.BirthDate?.ToLongDateString() ?? "");
            cmd.Parameters.AddWithValue("@gender", p.Gender);
            cmd.Parameters.AddWithValue("@height", (object?)p.HeightCm ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@blood", p.BloodType);
        }

        private static string NewDatabaseName()
        {
            string name;
            do { name = Random.Shared.Next(1, 999999).ToString(CultureInfo.InvariantCulture); }
            while (File.Exists(Path.Combine(Db.Folder, name)));
            return name;
        }

        private static void Exec(SQLiteConnection conn, string sql)
        {
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
