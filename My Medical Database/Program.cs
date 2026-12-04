namespace My_Medical_Database
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // --data-folder "path": use a different data folder (for screenshots or testing with sample data).
            int i = Array.FindIndex(args, a => a.Equals("--data-folder", StringComparison.OrdinalIgnoreCase));
            if (i >= 0 && i + 1 < args.Length) Db.UseFolder(args[i + 1]);

            // Every database is encrypted. Unlock the key first (or create it on first run).
            if (!KeyStore.Unlock(out bool createdNewKey))
            {
                MessageBox.Show("My Medical Database can't open your data without its key, so it will close now.",
                    "My Medical Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Databases made before encryption was added are converted once.
            Directory.CreateDirectory(Db.Folder);
            string mainDb = Path.Combine(Db.Folder, "MyMedicalDatabase.db");
            try
            {
                int converted = DatabaseEncryption.EncryptExistingDatabases(mainDb, Db.CurrentPath);
                if (converted > 0)
                    MessageBox.Show($"Your data is now encrypted ({converted} database file{(converted == 1 ? "" : "s")}).",
                        "My Medical Database", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Names saved by older versions used a fixed, public key. Re-encrypt them with the protected key.
                NameCipher.UpgradeAll(mainDb);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Encrypting your existing data didn't finish, and nothing was changed:\n\n" + ex.Message,
                    "My Medical Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (createdNewKey &&
                MessageBox.Show("Your data is protected by a key that only your Windows account can unlock.\n\n" +
                                "If you move to a new PC or Windows is reset, you'll need a backup of this key to open your data. " +
                                "Create a password-protected backup now?\n\n(You can also do it later: Profile → Export Backup Key...)",
                                "Back up your key", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                KeyStore.ExportInteractive(null!);
            }

            Application.Run(new Form1());
        }
    }
}
