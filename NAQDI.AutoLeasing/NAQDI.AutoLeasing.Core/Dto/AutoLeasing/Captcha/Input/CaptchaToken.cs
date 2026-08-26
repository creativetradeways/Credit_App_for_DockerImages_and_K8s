using Newtonsoft.Json;
using System;

namespace NAQDI.AutoLeasing.Core.Dto.PersonalLoan.Captcha.Input
{
    public class CaptchaToken
    {
        /// <summary>
        /// Captcha value.
        /// </summary>
        [JsonProperty("captcha")]
        public string Captcha { get; set; }



        /// <summary>
                /// Captcha expiration date.
                /// </summary>
        [JsonProperty("expiryDate")]
        public DateTime ExpiryDate { get; set; }
    }
}
