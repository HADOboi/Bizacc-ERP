
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
namespace atACCFramework
{
    public static class PasswordEncryption
    {
        // Custom 32-character key (keep this secret)
        private static readonly string SecretKey =
            "SecbizKey#20261124*567890#000001";

        public static string Encrypt(string password)
        {
            byte[] key = Encoding.UTF8.GetBytes(SecretKey);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = Encoding.UTF8.GetBytes("1234567890123456");

                using (MemoryStream ms = new MemoryStream())
                {
                    // Store IV at the beginning
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (CryptoStream cs = new CryptoStream(
                        ms, aes.CreateEncryptor(),
                        CryptoStreamMode.Write))
                    {
                        byte[] data = Encoding.UTF8.GetBytes(password);
                        cs.Write(data, 0, data.Length);
                        cs.FlushFinalBlock();
                    }

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string Decrypt(string encryptedText)
        {
            byte[] key = Encoding.UTF8.GetBytes(SecretKey);
            byte[] data = Convert.FromBase64String(encryptedText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;

                byte[] iv = new byte[16];
                Array.Copy(data, 0, iv, 0, 16);
                aes.IV = iv;

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(
                    ms, aes.CreateDecryptor(),
                    CryptoStreamMode.Write))
                {
                    cs.Write(data, 16, data.Length - 16);
                    cs.FlushFinalBlock();

                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
        }
    }
}