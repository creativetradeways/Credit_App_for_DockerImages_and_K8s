using System;
using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Security.Cryptography;
using System.Text;
using CREDIT.Core.Helpers;

namespace CREDIT.Infrastructure.Helpers
{
    public class Utilities : IUtilities
    {
        private readonly IHttpClient _httpClient;
        private string _internationalPhoneCode = "00";
        private string _internationalPhoneSymbol = "+";
        private string _zero = "0";
        private string _saudiInternationalPhoneCode = "966";
        private const int SaltValueSize = 16;
        private static readonly string[] HashAlgorithms = new string[] { "SHA256", "SHA1", "MD5", "SHA512" };


        public Utilities(IHttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        public string ValidatePhoneNumber(string phoneNumber)
        {
            if (phoneNumber.StartsWith(_internationalPhoneCode))
                phoneNumber = phoneNumber.Substring(_internationalPhoneCode.Length);
            else if (phoneNumber.StartsWith(_internationalPhoneSymbol))
                phoneNumber = phoneNumber.Substring(_internationalPhoneSymbol.Length);

            if (!phoneNumber.StartsWith(_saudiInternationalPhoneCode))
            {
                if (phoneNumber.StartsWith(_zero))
                    phoneNumber = phoneNumber.Substring(_zero.Length);

                phoneNumber = _saudiInternationalPhoneCode + phoneNumber;
            }

            return phoneNumber;
        }
        public string GetUserIp()
        {
            var ip = _httpClient?.GetCurrentContext()?.Connection?.RemoteIpAddress?.ToString();
            return ip;
        }

        public string GetServerIp()
        {
            var ip = _httpClient?.GetCurrentContext()?.Connection?.RemoteIpAddress?.ToString();
            return ip;
        }

        public string GetUserAgent()
        {
            return _httpClient?.GetCurrentContext()?.Request.Headers["User-Agent"];
        }

        public string GetMacAddress()
        {
            const int minMacAddrLength = 12;
            string macAddress = string.Empty;
            long maxSpeed = -1;

            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                string tempMac = nic.GetPhysicalAddress().ToString();
                if (nic.Speed > maxSpeed &&
                    !string.IsNullOrEmpty(tempMac) &&
                    tempMac.Length >= minMacAddrLength)
                {
                    maxSpeed = nic.Speed;
                    macAddress = tempMac;
                }
            }
            return macAddress;
        }

        public int GetOtpRandom()
        {
            Random random = new Random();
            int otp = random.Next(1000, 9999);
            return otp;
        }
        public string GetNewReferenceId()
        {
            string referenceId = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 15);
            return referenceId;
        }

        public string HashData(string plainText, string salt)
        {
            //if (hashAlgorithm == null)
            string hashAlgorithm = HashAlgorithms[0];
            Encoding encoding = Encoding.Unicode;
            //string salt = null;
            if (salt == null)
            {
                salt = Guid.NewGuid().ToString("N").Substring(0, SaltValueSize * 2);
            }
            int saltSize = string.IsNullOrEmpty(salt) ? 0 : salt.Length / 2;
            byte[] valueToHash = new byte[saltSize + encoding.GetByteCount(plainText)];
            for (int i = 0; i < saltSize; i++)
            {
                valueToHash[i] = byte.Parse(salt.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat);
            }
            encoding.GetBytes(plainText, 0, plainText.Length, valueToHash, saltSize);

            using (HashAlgorithm hash = HashAlgorithm.Create(hashAlgorithm))
            {
                byte[] hashValue = hash.ComputeHash(valueToHash);
                StringBuilder hashedText = new StringBuilder((hashValue.Length + saltSize) * 2);
                if (!string.IsNullOrEmpty(salt))
                    hashedText.Append(salt);

                foreach (byte hexdigit in hashValue)
                {
                    hashedText.AppendFormat(CultureInfo.InvariantCulture.NumberFormat, "{0:X2}", hexdigit);
                }
                return hashedText.ToString();
            }
        }

        public void InitiateSslTrust()
        {
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(
               delegate
               {
                   return true;
               });

        }

        public bool ValidateIban(string iban)
        {
            iban = iban.ToLower().Replace("sa", "");
            if (iban.Length < 22)
            {
                return false;
            }
            return true;
        }
    }

    public class AesEncryption
    {
        private const string SharedKey = "Passw0rd@1234567";
        public static string Encrypt(string toEncrypt)
        {
            var key = SharedKey;
            var keyArray = Encoding.UTF8.GetBytes(key);

            var tdes = new TripleDESCryptoServiceProvider
            {
                Key = keyArray,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            var cTransform = tdes.CreateEncryptor();
            var toEncryptArray = Encoding.UTF8.GetBytes(toEncrypt);
            var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        //public static string Decrypt(string cipherString,string securityManager)
        //{
        //    var key = securityManager;
        //    var keyArray = Encoding.UTF8.GetBytes(key);

        //    var tdes = new TripleDESCryptoServiceProvider
        //    {
        //        Key = keyArray,
        //        Mode = CipherMode.ECB,
        //        Padding = PaddingMode.PKCS7
        //    };

        //    var cTransform = tdes.CreateDecryptor();
        //    var toEncryptArray = Convert.FromBase64String(cipherString);
        //    var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //    tdes.Clear();
        //    return Encoding.UTF8.GetString(resultArray);
        //}



        public static string Decrypt(string cipherString, string securityManager)
        {
            if (string.IsNullOrEmpty(cipherString))
                return string.Empty;

            try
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
            }
            catch
            {
                // Return empty string if decryption fails (invalid format, corrupted data, etc.)
                return string.Empty;
            }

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

        public static decimal? DecryptNullableDecimal(string encryptedValue, string securityManager)
        {
            if (string.IsNullOrEmpty(encryptedValue)) return null;
            try
            {
                string decrypted = Decrypt(encryptedValue, securityManager);
                return decimal.TryParse(decrypted, out decimal result) ? result : (decimal?)null;
            }
            catch
            {
                return null;
            }
        }

        public static decimal DecryptDecimal(string encryptedValue, string securityManager, decimal defaultValue = 0)
        {
            if (string.IsNullOrEmpty(encryptedValue)) return defaultValue;
            try
            {
                string decrypted = Decrypt(encryptedValue, securityManager);
                return decimal.TryParse(decrypted, out decimal result) ? result : defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }
    }



    public class SecurityUtilities
    {

        private const int SaltValueSize = 16;
        /// <summary>
        /// 
        /// </summary>
        private static readonly string[] HashAlgorithms = new string[] { "SHA256", "SHA1", "MD5", "SHA512" };


        /// <summary>
        /// Hashes the data.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="salt">The salt.</param>
        /// <param name="hashAlgorithm">The hash algorithm.</param>
        /// <returns></returns>
        public static string HashData(string plainText, string salt)
        {
            //if (hashAlgorithm == null)
            string hashAlgorithm = HashAlgorithms[0];
            Encoding encoding = Encoding.Unicode;
            //string salt = null;
            if (salt == null)
            {
                salt = Guid.NewGuid().ToString("N").Substring(0, SaltValueSize * 2);
            }
            int saltSize = string.IsNullOrEmpty(salt) ? 0 : salt.Length / 2;
            byte[] valueToHash = new byte[saltSize + encoding.GetByteCount(plainText)];
            for (int i = 0; i < saltSize; i++)
            {
                valueToHash[i] = byte.Parse(salt.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat);
            }
            encoding.GetBytes(plainText, 0, plainText.Length, valueToHash, saltSize);

            using (HashAlgorithm hash = HashAlgorithm.Create(hashAlgorithm))
            {
                byte[] hashValue = hash.ComputeHash(valueToHash);
                StringBuilder hashedText = new StringBuilder((hashValue.Length + saltSize) * 2);
                if (!string.IsNullOrEmpty(salt))
                    hashedText.Append(salt);

                foreach (byte hexdigit in hashValue)
                {
                    hashedText.AppendFormat(CultureInfo.InvariantCulture.NumberFormat, "{0:X2}", hexdigit);
                }
                return hashedText.ToString();
            }
        }




    }

}

