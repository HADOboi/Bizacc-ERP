using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding
{
    public class AESCrypto
    {
        public static string Encrypt(string plainText, string password)
        {
            using (AesManaged aesAlg = new AesManaged())
            {
                // Derive key and IV from password
                Rfc2898DeriveBytes keyDerivation = new Rfc2898DeriveBytes(password, aesAlg.KeySize / 8, 1000);
                aesAlg.Key = keyDerivation.GetBytes(aesAlg.KeySize / 8);
                aesAlg.IV = keyDerivation.GetBytes(aesAlg.BlockSize / 8);

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        // Write all data to the stream.
                        swEncrypt.Write(plainText);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        public static string Decrypt(string cipherText, string password)
        {
            using (AesManaged aesAlg = new AesManaged())
            {
                // Derive key and IV from password
                Rfc2898DeriveBytes keyDerivation = new Rfc2898DeriveBytes(password, aesAlg.KeySize / 8, 1000);
                aesAlg.Key = keyDerivation.GetBytes(aesAlg.KeySize / 8);
                aesAlg.IV = keyDerivation.GetBytes(aesAlg.BlockSize / 8);

                // Create a decryptor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                {
                    // Read the decrypted bytes from the decrypting stream and place them in a string.
                    return srDecrypt.ReadToEnd();
                }
            }
        }
    }
}
