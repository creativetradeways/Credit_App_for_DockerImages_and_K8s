using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.PersonalLoan.Captcha.Input
{


    public class CaptchaModel
    {
        /// <summary>
        /// The captcha image.
        /// </summary>
        [JsonProperty("image")]
        public string Image { get; set; }



        /// <summary>
                /// Captcha token.
                /// </summary>
        [JsonProperty("token")]
        public string Token { get; set; }



        /// <summary>
                /// Captcah expiration in seconds.
                /// </summary>
        [JsonProperty("expiredInSeconds")]
        public int ExpiredInSeconds { get; set; }
    }
}
