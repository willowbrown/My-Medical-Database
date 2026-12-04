using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;

namespace My_Medical_Database
{
    /// <summary>
    /// Encrypts profile first and last names (an extra layer on top of the encrypted database files).
    ///
    /// The key is derived from the database key in <see cref="KeyStore"/>, which only this Windows account
    /// can unlock, so there is no password in the source code. Each value gets its own random nonce
    /// (AES-GCM), so the same name never encrypts to the same text twice.
    /// Stored form: "v2:" + Base64(nonce | tag | ciphertext).
    /// </summary>
    internal static class NameCipher
    {
        private const string Prefix = "v2:";
        private static readonly byte[] Info = Encoding.UTF8.GetBytes("My Medical Database / profile names v2");

        private static byte[] Key =>
            HKDF.DeriveKey(HashAlgorithmName.SHA256,
                KeyStore.Key ?? throw new InvalidOperationException("The database key has not been unlocked."), 32, info: Info);

        public static string Encrypt(string plainText)
        {
            byte[] plain = Encoding.UTF8.GetBytes(plainText);
            byte[] nonce = RandomNumberGenerator.GetBytes(12), tag = new byte[16], cipher = new byte[plain.Length];
            using (var aes = new AesGcm(Key, 16)) aes.Encrypt(nonce, plain, cipher, tag);
            return Prefix + Convert.ToBase64String([.. nonce, .. tag, .. cipher]);
        }

        /// <summary>Decrypts a stored name. Older (legacy) values and plain text are returned readable too.</summary>
        public static string Decrypt(string? stored)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            try
            {
                if (stored.StartsWith(Prefix, StringComparison.Ordinal))
                {
                    byte[] all = Convert.FromBase64String(stored[Prefix.Length..]);
                    byte[] plain = new byte[all.Length - 28];
                    using var aes = new AesGcm(Key, 16);
                    aes.Decrypt(all.AsSpan(0, 12), all.AsSpan(28), all.AsSpan(12, 16), plain);
                    return Encoding.UTF8.GetString(plain);
                }
                return DecryptLegacy(stored);
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException or ArgumentException)
            {
                return stored;   // an older unencrypted value
            }
        }

        public static bool IsCurrent(string? stored) =>
            string.IsNullOrEmpty(stored) || stored.StartsWith(Prefix, StringComparison.Ordinal);

        // ---------- Legacy format, only for reading names saved by older versions ----------
        // Older versions used a fixed key and IV, so this key is public and protects nothing on its own.
        // UpgradeAll re-encrypts those names with the protected key on startup.

        private static string DecryptLegacy(string cipherText)
        {
            using var aes = Aes.Create();
            aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes("5690Dt2026!"));
            aes.IV = new byte[16];
            byte[] cipher = Convert.FromBase64String(cipherText);
            return Encoding.UTF8.GetString(aes.CreateDecryptor().TransformFinalBlock(cipher, 0, cipher.Length));
        }

        /// <summary>
        /// Re-encrypts names stored in the legacy format: the main database's profile list and the
        /// profile table in each profile database. Returns how many names were upgraded.
        /// </summary>
        public static int UpgradeAll(string mainDbPath)
        {
            if (!File.Exists(mainDbPath)) return 0;
            int upgraded = 0;
            var profileDbs = new List<string>();

            using (var conn = new SQLiteConnection(Db.Cs(mainDbPath)))
            {
                conn.Open();
                if (!TableExists(conn, "user")) return 0;
                upgraded += UpgradeTable(conn, "user", "user_id", "first_name_encrypted", "last_name_encrypted");
                using var cmd = new SQLiteCommand("SELECT database_name FROM user", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    if (!r.IsDBNull(0)) profileDbs.Add(Path.Combine(Db.Folder, r.GetString(0)));
            }

            foreach (var path in profileDbs.Where(File.Exists))
            {
                using var conn = new SQLiteConnection(Db.Cs(path));
                conn.Open();
                if (TableExists(conn, "profile"))
                    upgraded += UpgradeTable(conn, "profile", "ID", "first_name", "last_name");
            }
            return upgraded;
        }

        private static int UpgradeTable(SQLiteConnection conn, string table, string idColumn, string firstColumn, string lastColumn)
        {
            var rows = new List<(object Id, string? First, string? Last)>();
            using (var cmd = new SQLiteCommand($"SELECT {idColumn}, {firstColumn}, {lastColumn} FROM {table}", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                {
                    string? first = r.IsDBNull(1) ? null : Convert.ToString(r.GetValue(1));
                    string? last = r.IsDBNull(2) ? null : Convert.ToString(r.GetValue(2));
                    if (!IsCurrent(first) || !IsCurrent(last)) rows.Add((r.GetValue(0), first, last));
                }
            if (rows.Count == 0) return 0;

            using var tx = conn.BeginTransaction();
            foreach (var (id, first, last) in rows)
            {
                using var update = new SQLiteCommand(
                    $"UPDATE {table} SET {firstColumn} = @first, {lastColumn} = @last WHERE {idColumn} = @id", conn, tx);
                update.Parameters.AddWithValue("@first", Reencrypt(first));
                update.Parameters.AddWithValue("@last", Reencrypt(last));
                update.Parameters.AddWithValue("@id", id);
                update.ExecuteNonQuery();
            }
            tx.Commit();
            return rows.Count;
        }

        private static object Reencrypt(string? stored) =>
            string.IsNullOrEmpty(stored) ? (object?)stored ?? DBNull.Value
            : IsCurrent(stored) ? stored : Encrypt(Decrypt(stored));

        private static bool TableExists(SQLiteConnection conn, string name)
        {
            using var cmd = new SQLiteCommand("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@n", conn);
            cmd.Parameters.AddWithValue("@n", name);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
