using System;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace Credit.Shared.Helpers
{
    public class AESEncryption
    {        
        public static string Encrypt(string toEncrypt, string securityManager)
        {
            byte[] toEncryptArray = Encoding.UTF8.GetBytes(toEncrypt);

            var keyArray = GetAesKey(securityManager);

            using var aes = Aes.Create();
            aes.Key = keyArray;
            aes.GenerateIV();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor();
            byte[] encryptedData = encryptor.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            
            byte[] result = new byte[aes.IV.Length + encryptedData.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(encryptedData, 0, result, aes.IV.Length, encryptedData.Length);

            string ecryptedString = Convert.ToBase64String(result);
            return ecryptedString;

            //var tdes = new TripleDESCryptoServiceProvider
            //{
            //    Key = keyArray,
            //    Mode = CipherMode.ECB,
            //    Padding = PaddingMode.PKCS7
            //};

            //var cTransform = tdes.CreateEncryptor();
            //var toEncryptArray = Encoding.UTF8.GetBytes(toEncrypt);
            //var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            //tdes.Clear();
            //return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        public static string Decrypt(string cipherString, string securityManager)
        {
            var keyArray = GetAesKey(securityManager);

            byte[] cipherArray = Convert.FromBase64String(cipherString);


            // Extract the IV (first 16 bytes)
            byte[] iv = new byte[16];
            Buffer.BlockCopy(cipherArray, 0, iv, 0, 16);

            byte[] encryptedData = new byte[cipherArray.Length - 16];
            Buffer.BlockCopy(cipherArray, 16, encryptedData, 0, encryptedData.Length);

            using var aes = Aes.Create();
            aes.Key = keyArray;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            byte[] decryptedData = decryptor.TransformFinalBlock(encryptedData, 0, encryptedData.Length);

            string dcryptedString = Encoding.UTF8.GetString(decryptedData);

            return dcryptedString;

            //var tdes = new TripleDESCryptoServiceProvider
            //{
            //    Key = keyArray,
            //    Mode = CipherMode.ECB,
            //    Padding = PaddingMode.PKCS7
            //};

            //var cTransform = tdes.CreateDecryptor();
            //var toEncryptArray = Convert.FromBase64String(cipherString);
            //var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            //tdes.Clear();
            //return Encoding.UTF8.GetString(resultArray);
        }
        private static byte[] GetAesKey(string key)
        {
            using var sha256 = SHA256.Create();
            byte[] fullKey = sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
            
            byte[] aesKey = new byte[16]; // AES-128
            Buffer.BlockCopy(fullKey, 0, aesKey, 0, aesKey.Length);
            return aesKey;
        }


        public static string DecryptFromSwift(string cipherText, string securityManager)
        {
            if (string.IsNullOrWhiteSpace(securityManager))
                throw new ArgumentException("Invalid security key");

            byte[] keyBytes = Encoding.UTF8.GetBytes(securityManager);

            // AES supports only 16, 24, or 32 byte keys
            if (!(keyBytes.Length == 16 || keyBytes.Length == 24 || keyBytes.Length == 32))
                throw new ArgumentException("Key must be 16, 24, or 32 bytes long.");

            byte[] ivBytes = Encoding.UTF8.GetBytes(securityManager)
                                          .Take(16)
                                          .ToArray();

            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = ivBytes;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}