using Newtonsoft.Json;
using System;

namespace CREDIT.Auth.Core.Dto.Captcha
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
