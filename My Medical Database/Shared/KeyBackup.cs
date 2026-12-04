using System.Security.Cryptography;

namespace My_Medical_Database
{
    /// <summary>
    /// The password-protected backup key file (.mmdkey), shared by the Windows and Mac apps so a key
    /// exported on one opens the records on the other.
    /// Layout: "MMDK" | version(1) | iterations(int32 LE) | salt(16) | nonce(12) | tag(16) | ciphertext(32).
    /// The key is wrapped with AES-GCM under a key derived from the password with PBKDF2-SHA256.
    /// </summary>
    public static class KeyBackup
    {
        public const int KeyLength = 32;
        private static readonly byte[] Magic = "MMDK"u8.ToArray();
        private const int Iterations = 600_000;

        public static byte[] Create(byte[] key, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16), nonce = RandomNumberGenerator.GetBytes(12);
            byte[] wrapKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            byte[] cipher = new byte[key.Length], tag = new byte[16];
            using (var aes = new AesGcm(wrapKey, 16)) aes.Encrypt(nonce, key, cipher, tag, Magic);

            using var ms = new MemoryStream();
            ms.Write(Magic); ms.WriteByte(1); ms.Write(BitConverter.GetBytes(Iterations));
            ms.Write(salt); ms.Write(nonce); ms.Write(tag); ms.Write(cipher);
            return ms.ToArray();
        }

        /// <summary>Returns the key. Throws CryptographicException for a wrong password or a file that isn't a backup key.</summary>
        public static byte[] Read(byte[] file, string password)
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
    }
}
