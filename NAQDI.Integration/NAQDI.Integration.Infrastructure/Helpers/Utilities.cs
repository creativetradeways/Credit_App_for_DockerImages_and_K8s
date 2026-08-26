using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Http;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Helpers;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Utilities.Net;
using UAParser;

namespace CREDIT.Integration.Infrastructure.Helpers
{
    public class Utilities : IUtilities
    {
        //private readonly IHttpClient httpClient;
        private string InternationalPhoneCode = "00";
        private string InternationalPhoneSymbol = "+";
        private string Zero = "0";
        private string SaudiInternationalPhoneCode = "966";
        private const int SaltValueSize = 16;
        private static readonly string[] HashAlgorithms = new string[] { "SHA256", "SHA1", "MD5", "SHA512" };
        private readonly IHttpContextAccessor _httpContextAccessor;
        HttpContext httpContext;
        public string _deviceName { get; private set; }
        public string _deviceId { get; set; }

        public Utilities(
            //IHttpClient httpClient, 
            IHttpContextAccessor httpContextAccessor)
        {
            //this.httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;

            httpContext = _httpContextAccessor.HttpContext;
        }

        public HttpContext GetCurrentContext()
        {
            return _httpContextAccessor.HttpContext;
        }
        public string GetUser()
        {
            return _httpContextAccessor.HttpContext.User?.Claims?.FirstOrDefault(x => x.Type == "UserId")?.Value;
        }

        public string ValidatePhoneNumber(string phoneNumber)
        {
            if (phoneNumber.StartsWith(InternationalPhoneCode))
                phoneNumber = phoneNumber.Substring(InternationalPhoneCode.Length);
            else if (phoneNumber.StartsWith(InternationalPhoneSymbol))
                phoneNumber = phoneNumber.Substring(InternationalPhoneSymbol.Length);

            if (!phoneNumber.StartsWith(SaudiInternationalPhoneCode))
            {
                if (phoneNumber.StartsWith(Zero))
                    phoneNumber = phoneNumber.Substring(Zero.Length);

                phoneNumber = SaudiInternationalPhoneCode + phoneNumber;
            }

            return phoneNumber;
        }
        public string GetUserIP()
        {
            return getClientIpAddress()?.ToString();
        }

        public System.Net.IPAddress getClientIpAddress()
        {
            try
            {
                return httpContext?.Connection?.RemoteIpAddress;
            }
            catch (Exception)
            {

                return null;
            }
        }
        public string GetServerIP()
        {
            try
            {
                var ip = GetCurrentContext()?.Connection?.RemoteIpAddress?.ToString();
                return ip;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string GetUserAgent()
        {
            try
            {
                return httpContext?.Request?.Headers?["User-Agent"];
            }
            catch (Exception)
            {

                return "";
            }
        }

        private Dictionary<string, string> getHeaders()
        {
            return httpContext.Request.Headers.ToDictionary(a => a.Key, a => a.Value.ToArray().FirstOrDefault());
        }

        public string GetDeviceName()
        {
            try
            {
                return System.Net.Dns.GetHostEntry(getClientIpAddress()).HostName;
            }
            catch
            {
                return getClientIpAddress().ToString();
            }
            //var ip = GetUserIP();
            //try
            //{
            //    var hostEntry = Dns.GetHostEntry(ip);
            //    //File.WriteAllText("C:/serviceLog/hostEntry_" + Guid.NewGuid() + ".txt", JsonConvert.SerializeObject( hostEntry));

            //    return hostEntry.HostName;
            //}
            //catch (Exception ex)
            //{
            //    return ip;
            //}
        }
        public string GetMacAddress()
        {
            string mac = "";
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {

                if (nic.OperationalStatus == OperationalStatus.Up && (!nic.Description.Contains("Virtual") && !nic.Description.Contains("Pseudo")))
                {
                    if (nic.GetPhysicalAddress().ToString() != "")
                    {
                        mac = nic.GetPhysicalAddress().ToString();
                    }
                }
            }
            return mac;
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


       public int MapProductTypeForSimah(int productType) 
        {
            return productType switch
            {
                1 => 23, // Personal Finance
                2 => 48, // Auto Finance
                3 => 57, // Mortgage Finance
                4 => 13, // Credit Card Finance
                _ => 23, // Default to Personal Finance if not matched
            };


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
    }

    public class AESEncryption
    {
        //  private const string SHARED_KEY = "Passw0rd@1234567";
        //public static string Encrypt(string toEncrypt, string SHARED_KEY)
        //{
        //    var key = SHARED_KEY;
        //    var keyArray = Encoding.UTF8.GetBytes(key);

        //    var tdes = new TripleDESCryptoServiceProvider
        //    {
        //        Key = keyArray,
        //        Mode = CipherMode.ECB,
        //        Padding = PaddingMode.PKCS7
        //    };

        //    var cTransform = tdes.CreateEncryptor();
        //    var toEncryptArray = Encoding.UTF8.GetBytes(toEncrypt);
        //    var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //    tdes.Clear();
        //    return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        //}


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
        //public static string Decrypt(string cipherString, string SHARED_KEY)
        //{
        //    var key = SHARED_KEY;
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
            try
            {
                //if (hashAlgorithm == null)
                string hashAlgorithm = HashAlgorithms[0];
                Encoding encoding = Encoding.Unicode;
                //salt = null; 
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
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                throw ex;
            }

        }




    }

}

