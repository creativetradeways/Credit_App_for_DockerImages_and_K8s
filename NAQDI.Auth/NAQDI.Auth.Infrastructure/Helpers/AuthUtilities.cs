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
using DeviceDetectorNET;
using Microsoft.AspNetCore.Http;
using CREDIT.Auth.Core.Entities.Logging;
using CREDIT.Auth.Core.Helpers;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Utilities.Net;
using UAParser;

namespace CREDIT.Auth.Infrastructure.Helpers
{
    public class AuthUtilities : IAuthUtilities
    {
        private readonly IHttpClient httpClient;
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

        public AuthUtilities(IHttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            this.httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;

            httpContext = _httpContextAccessor.HttpContext;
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
                var ip = httpClient?.GetCurrentContext()?.Connection?.RemoteIpAddress?.ToString();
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
            catch (Exception )
            {

                return "";
            }
        }

        private Dictionary<string, string> getHeaders()
        {
            return httpContext.Request.Headers.ToDictionary(a => a.Key, a => a.Value.ToArray().FirstOrDefault());
        }

        public (string OS, string OSBreif, string device, string brand, string model, string browser) GetDeviceData(string userAgeent)
        {
            var dd = new DeviceDetector(userAgeent);
            var clientHints = ClientHints.Factory(getHeaders());
            dd.Parse();

            DeviceDetectorNET.Results.OsMatchResult os = dd.GetOs().Match;
            return (os.ToString(), os.Name+" "+os.Version,  dd.GetDeviceName(), dd.GetBrandName(), dd.GetModel(), dd.GetClient().Match.Name);
        }
        public string GetDeviceName(string userAgeent)
        {
            var dd = new DeviceDetector(userAgeent);
            var clientHints = ClientHints.Factory(getHeaders());
            dd.Parse();

            DeviceDetectorNET.Results.OsMatchResult os = dd.GetOs().Match;

            _deviceName = dd.GetDeviceName();
            return _deviceName;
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

