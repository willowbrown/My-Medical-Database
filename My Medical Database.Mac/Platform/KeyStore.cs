using System.Diagnostics;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;

namespace My_Medical_Database
{
    /// <summary>
    /// Holds the key that encrypts every database file (SQLCipher, AES-256).
    ///
    /// On a Mac the key is kept in the user's login Keychain, so only this Mac user can unlock it (the Mac
    /// equivalent of the Windows app's DPAPI protection). When this app runs on Windows (for testing) the key
    /// is protected with DPAPI in database.key, in the same format as the Windows app.
    /// A password-protected backup key (.mmdkey, see KeyBackup) moves the key between computers.
    /// </summary>
    internal static class KeyStore
    {
        public static byte[]? Key { get; private set; }

        public static string SqlCipherKeyLiteral =>
            Key == null ? throw new InvalidOperationException("The database key has not been unlocked.")
                        : $"x'{Convert.ToHexString(Key)}'";

        private static IKeyProtector Protector =>
            OperatingSystem.IsMacOS() ? new KeychainProtector()
            : OperatingSystem.IsWindows() ? new DpapiProtector()
            : throw new PlatformNotSupportedException("My Medical Database runs on macOS and Windows.");

        /// <summary>True when there are records in the data folder, so a new key must not be made.</summary>
        public static bool HasRecords
        {
            get
            {
                var main = new FileInfo(Db.MainDbPath);
                return main.Exists && main.Length > 0;
            }
        }

        /// <summary>
        /// Loads the stored key, or makes a new one when there are no records yet.
        /// Returns false when there are records but this computer has no key for them: the user must import a backup key.
        /// </summary>
        public static bool TryUnlock(out bool createdNewKey)
        {
            createdNewKey = false;
            byte[]? stored = null;
            try { stored = Protector.Load(); } catch (Exception) { /* treated as no key */ }

            if (stored is { Length: KeyBackup.KeyLength })
            {
                Key = stored;
                return true;
            }
            if (HasRecords) return false;

            Key = RandomNumberGenerator.GetBytes(KeyBackup.KeyLength);
            Protector.Save(Key);
            createdNewKey = true;
            return true;
        }

        /// <summary>Uses a key read from a backup file, and stores it so this computer can unlock it from now on.</summary>
        public static void UseImportedKey(byte[] key)
        {
            Key = key;
            Protector.Save(key);
        }

        /// <summary>Checks a key against the main database (SQLCipher reports "file is not a database" for a wrong key).</summary>
        public static bool KeyOpensRecords(byte[] key)
        {
            if (!HasRecords) return true;
            var previous = Key;
            try
            {
                Key = key;
                using var conn = Db.Open(Db.MainDbPath);
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master";
                cmd.ExecuteScalar();
                return true;
            }
            catch (Exception) { return false; }
            finally { Key = previous; System.Data.SQLite.SQLiteConnection.ClearAllPools(); }
        }

        public static byte[] CreateBackup(string password) =>
            KeyBackup.Create(Key ?? throw new InvalidOperationException("The database key has not been unlocked."), password);
    }

    internal interface IKeyProtector
    {
        byte[]? Load();
        void Save(byte[] key);
    }

    /// <summary>
    /// The macOS login Keychain, through Apple's /usr/bin/security tool. The key is written to the tool's
    /// standard input (interactive mode), never on a command line where other programs could see it.
    /// </summary>
    internal sealed class KeychainProtector : IKeyProtector
    {
        private const string Service = "MyMedicalDatabase", Account = "database-key";

        public byte[]? Load()
        {
            var (exit, output) = Run(["find-generic-password", "-s", Service, "-a", Account, "-w"], stdin: null);
            if (exit != 0) return null;
            string hex = output.Trim();
            return hex.Length == KeyBackup.KeyLength * 2 ? Convert.FromHexString(hex) : null;
        }

        public void Save(byte[] key)
        {
            string command = $"add-generic-password -U -s {Service} -a {Account} -w {Convert.ToHexString(key)}\n";
            var (exit, output) = Run(["-i"], stdin: command);
            byte[]? check = Load();
            if (exit != 0 || check == null || !check.AsSpan().SequenceEqual(key))
                throw new InvalidOperationException("The key couldn't be saved in your Keychain. " + output.Trim());
        }

        private static (int Exit, string Output) Run(string[] args, string? stdin)
        {
            var psi = new ProcessStartInfo("/usr/bin/security")
            {
                RedirectStandardInput = stdin != null,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (var a in args) psi.ArgumentList.Add(a);
            using var p = Process.Start(psi) ?? throw new InvalidOperationException("Couldn't start /usr/bin/security.");
            if (stdin != null)
            {
                p.StandardInput.Write(stdin);
                p.StandardInput.Close();
            }
            string output = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
            p.WaitForExit();
            return (p.ExitCode, output);
        }
    }

    /// <summary>Windows DPAPI, same file and format as the Windows app (database.key in the data folder).</summary>
    [SupportedOSPlatform("windows")]
    internal sealed class DpapiProtector : IKeyProtector
    {
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("My Medical Database / database key v1");
        private static string KeyFile => Path.Combine(Db.Folder, "database.key");

        public byte[]? Load() =>
            File.Exists(KeyFile) ? ProtectedData.Unprotect(File.ReadAllBytes(KeyFile), Entropy, DataProtectionScope.CurrentUser) : null;

        public void Save(byte[] key)
        {
            Directory.CreateDirectory(Db.Folder);
            File.WriteAllBytes(KeyFile, ProtectedData.Protect(key, Entropy, DataProtectionScope.CurrentUser));
        }
    }
}
