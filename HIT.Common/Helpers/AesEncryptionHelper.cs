using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace HIT.Common.Helpers
{
    public static class AesEncryptionHelper
    {
        private static string _key = string.Empty;

        public static void Initialize(string keyFromConfig)
        {
            if (string.IsNullOrWhiteSpace(keyFromConfig))
                throw new ArgumentNullException(nameof(keyFromConfig), "Encryption key is required");

            _key = keyFromConfig;
        }

        public static string EncryptQueryString(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
                throw new ArgumentNullException(nameof(plainText));
            if (string.IsNullOrWhiteSpace(_key))
                throw new InvalidOperationException("Encryption key not initialized.");

            byte[] key = GetKeyBytes(32); // AES-256 => 32 bytes
            byte[] iv = GetKeyBytes(16);  // AES block size => 16 bytes

            using var aes = new AesCryptoServiceProvider
            {
                KeySize = 256,
                BlockSize = 128,
                Mode = CipherMode.CBC,
                Padding = PaddingMode.PKCS7,
                Key = key,
                IV = iv
            };

            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using var sw = new StreamWriter(cs);
            sw.Write(plainText);
            sw.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string DecryptQueryString(string cipherText)
        {
            if (string.IsNullOrWhiteSpace(cipherText))
                throw new ArgumentNullException(nameof(cipherText));
            if (string.IsNullOrWhiteSpace(_key))
                throw new InvalidOperationException("Encryption key not initialized.");

            byte[] key = GetKeyBytes(32);
            byte[] iv = GetKeyBytes(16);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using var aes = new AesCryptoServiceProvider
            {
                KeySize = 256,
                BlockSize = 128,
                Mode = CipherMode.CBC,
                Padding = PaddingMode.PKCS7,
                Key = key,
                IV = iv
            };

            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write);
            cs.Write(cipherBytes, 0, cipherBytes.Length);
            cs.FlushFinalBlock();

            return Encoding.UTF8.GetString(ms.ToArray());
        }

        private static byte[] GetKeyBytes(int length)
        {
            string paddedKey = _key.PadRight(length, '0'); // pad to required length
            return Encoding.UTF8.GetBytes(paddedKey[..length]); // trim to exact length
        }
    }
}
